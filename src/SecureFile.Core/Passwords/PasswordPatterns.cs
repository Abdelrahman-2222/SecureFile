namespace SecureFile.Core.Passwords;

/// <summary>Detects the three most common ways a long-looking password is still easy to guess: repeats, runs and well-known words.</summary>
/// <remarks>
/// <para>
/// Length and variety alone call <c>Password1234</c>, <c>aaaaaaaaaaaaaaaa</c> and <c>abcdefghijklmnop</c> "strong". An
/// attacker's first guesses are exactly these, so the evaluator caps them at "weak". This is a small built-in list and
/// three cheap rules, not a full dictionary or a guess-count estimator (a real one, such as zxcvbn, would be a bigger
/// dependency). It only ever lowers a rating and is advice, never a blocker.
/// </para>
/// <para>Complexity: O(n) time and space in the password length n.</para>
/// </remarks>
internal static class PasswordPatterns
{
    /// <summary>At most this many different characters (ignoring case) is "a repeat": <c>aaaaaaaa</c>, <c>abababab</c>, <c>11223344</c>.</summary>
    private const int MaxDistinctForRepeat = 4;

    /// <summary>A rising or falling run (<c>abcdefgh</c>, <c>87654321</c>) covering at least half of the password is "a sequence".</summary>
    private const double SequenceShare = 0.5;

    /// <summary>Very common passwords and password bases, compared ignoring case, with everything but letters removed.</summary>
    internal static readonly HashSet<string> CommonWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "password", "passw", "pass", "qwerty", "qwertyuiop", "azerty", "azertyuiop", "asdfghjkl", "zxcvbnm", "letmein",
        "welcome", "admin", "administrator", "iloveyou", "monkey", "dragon", "football", "baseball", "basketball",
        "sunshine", "princess", "trustno", "secret", "hello", "freedom", "whatever", "shadow", "superman", "batman",
        "master", "login", "starwars", "computer", "internet", "michael", "jordan", "hunter", "soccer", "ranger",
        "harley", "hockey", "buster", "thomas", "robert", "charlie", "summer", "winter", "spring", "autumn",
        "changeme", "default", "test", "testing", "guest", "user", "root", "security", "matrix", "cheese",
        "pepper", "flower", "mustang", "killer", "jessica", "ashley", "jennifer", "hannah", "daniel", "andrew",
        "mypassword", "secretpassword", "abcdef", "abcdefgh", "abc",
    };

    /// <summary>Tells whether the password is a repeat, a run, or a well-known word (with digits or symbols added).</summary>
    /// <param name="password">The password as typed.</param>
    /// <returns><see langword="true"/> when it is easy to guess for one of these reasons.</returns>
    internal static bool IsPredictable(string password)
    {
        return HasFewDistinctCharacters(password) || IsMostlyASequence(password) || IsCommonWord(password);
    }

    /// <summary>Checks for very few different characters, ignoring case.</summary>
    /// <param name="password">The password.</param>
    /// <returns><see langword="true"/> for repeats such as <c>aaaaaaaa</c>.</returns>
    private static bool HasFewDistinctCharacters(string password)
    {
        return password.Select(char.ToUpperInvariant).Distinct().Count() <= MaxDistinctForRepeat;
    }

    /// <summary>Checks whether one rising or falling run of neighbouring characters makes up most of the password.</summary>
    /// <param name="password">The password.</param>
    /// <returns><see langword="true"/> for <c>abcdefgh</c>, <c>12345678</c>, <c>Abcdefghijkl1!</c>.</returns>
    private static bool IsMostlyASequence(string password)
    {
        return LongestRun(password.ToUpperInvariant()) >= password.Length * SequenceShare;
    }

    /// <summary>Finds the longest stretch where each character is the next (+1) or previous (-1) one of the character before it.</summary>
    /// <param name="text">The text, already in one case.</param>
    /// <returns>The length of the longest rising or falling run; at least 1 for a non-empty text.</returns>
    private static int LongestRun(string text)
    {
        int longest = 1;
        int run = 1;
        int direction = 0;
        for (int i = 1; i < text.Length; i++)
        {
            int step = text[i] - text[i - 1];
            run = NextRunLength(run, direction, step);
            direction = Math.Abs(step) == 1 ? step : 0;
            longest = Math.Max(longest, run);
        }

        return longest;
    }

    /// <summary>Works out how long the current run is after one more character.</summary>
    /// <param name="run">The run length up to the previous character.</param>
    /// <param name="direction">The direction of that run: +1, -1, or 0 when there is none.</param>
    /// <param name="step">The difference between the new character and the previous one.</param>
    /// <returns>The run length including the new character.</returns>
    /// <remarks>
    /// Any new step, including one that turns round ("456" then "54"), starts a run of two, not one: "654" is three in
    /// a row. Counting it as one let <c>kq!Z45654321</c> (a six-character falling run) be rated Strong.
    /// </remarks>
    private static int NextRunLength(int run, int direction, int step)
    {
        if (Math.Abs(step) != 1)
        {
            return 1;
        }

        return step == direction ? run + 1 : 2;
    }

    /// <summary>Checks the letters of the password against the common list, as typed and with look-alike characters read as letters.</summary>
    /// <param name="password">The password.</param>
    /// <returns>
    /// <see langword="true"/> for <c>Password1234</c>, <c>PASSWORD!!</c> and <c>P@ssw0rd</c> (the "@" and "0" read as "a"
    /// and "o"); not for a word with other letters added, such as <c>Passw0rd-Tx9q</c>.
    /// </returns>
    /// <remarks>
    /// Both readings are checked because a digit can be a real digit: <c>pass1234</c> must still match as "pass", which
    /// only the plain reading gives. Backlog C3: the look-alike reading closes the best-known gap. A third reading drops
    /// the digits and symbols at the end first: otherwise the suffix of <c>P@ssw0rd2024</c> is read as letters too
    /// ("passwordoa") and one of the most common passwords was rated Strong (review CORE-2).
    /// </remarks>
    private static bool IsCommonWord(string password)
    {
        return CommonWords.Contains(LettersOf(password))
            || CommonWords.Contains(LettersOf(ReadLookAlikes(password)))
            || CommonWords.Contains(LettersOf(ReadLookAlikes(password.TrimEnd(TrailingSuffixCharacters))));
    }

    /// <summary>Gets the characters dropped from the end of a password before the third reading: digits and symbols.</summary>
    /// <remarks>Built once: every ASCII character that is not a letter. Non-ASCII letters are never in it.</remarks>
    private static char[] TrailingSuffixCharacters { get; } =
        Enumerable.Range(0x21, 0x7E - 0x21 + 1).Select(code => (char)code).Where(character => !char.IsAsciiLetter(character)).ToArray();

    /// <summary>Keeps only the letters of a text.</summary>
    /// <param name="text">Any text.</param>
    /// <returns>The letters, in order.</returns>
    private static string LettersOf(string text)
    {
        return new string(text.Where(char.IsLetter).ToArray());
    }

    /// <summary>Replaces the look-alike digits and symbols people use instead of letters (<c>@</c> for a, <c>0</c> for o ...).</summary>
    /// <param name="password">The password as typed.</param>
    /// <returns>The password with those characters turned into the letters they imitate.</returns>
    private static string ReadLookAlikes(string password)
    {
        return new string(password.Select(character => character switch
        {
            '@' or '4' => 'a',
            '3' => 'e',
            '1' => 'i',
            '0' => 'o',
            '$' or '5' => 's',
            '7' => 't',
            _ => character,
        }).ToArray());
    }
}
