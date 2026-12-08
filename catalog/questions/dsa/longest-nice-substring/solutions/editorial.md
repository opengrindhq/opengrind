## Check every substring

Try every substring. For each one, check that every letter in it has its other-case partner inside the same substring. Keep the longest substring that passes. Replace the answer only when a new one is strictly longer, so a tie keeps the earlier run.

Checking one substring takes time proportional to its length, and there are about n squared substrings, so the total is O(n³) time. The extra space is for the substring being tested, O(n).

## Split at a letter with no partner

Look for a letter whose other-case form is missing from the whole string. Call it x. Any nice substring that contains x would need the partner of x, and that partner is not in the string at all. So no nice run can cross x. Cut the string at x's position, drop x, and answer each side the same way. Keep the longer answer, and keep the left one on a tie, since it starts earlier.

If every letter has a partner, the whole string is nice, so it is the answer.

Take `dDxyzZDd` from the first example. The letter x has no X, so split at position 2. The left side, `dD`, is nice. The right side, `yzZDd`, has a letter y with no Y, so it splits again. Its right part, `zZDd`, is nice and longer than `dD`, so the answer is `zZDd`.

Each call builds a set of its letters and scans its string, so one call costs time proportional to its length. Each split removes one character, so the calls form a tree of total size at most n squared. The time is O(n²). The recursion can go n levels deep, and if every call copies its piece of the string, the space is O(n²) in the worst case; passing start and end positions instead keeps it at O(n).
