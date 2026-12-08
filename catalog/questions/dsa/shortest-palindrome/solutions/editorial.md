## Try every prefix

The added letters can only go in front, so the job is to find the longest prefix of `s` that already reads the same both ways. Start with the whole string and check it from both ends. If it fails, drop the last letter and check again, until a palindrome turns up. The letters after that prefix are mirrored onto the front. Checking each prefix can take a full pass over it, so this is O(n^2) time, with O(1) extra space.

## Prefix table over the string and its reverse

A prefix of `s` is a palindrome exactly when it equals its own reverse. The reverse of `s` ends with the reverse of each prefix, so a prefix of `s` that is also a suffix of `rev(s)` is a palindrome. Build the string `s`, a separator that is not a letter, then `rev(s)`. A prefix table over that string gives, at its last position, the length of the longest prefix of `s` that is also a suffix of `rev(s)`. The separator stops a match from running across the join.

Mirror the leftover tail `s[k:]` onto the front to finish. The table takes O(n) time and O(n) space.

Take the first example, `s = "abacd"`. The longest palindromic prefix is `"aba"`, so k = 3. The leftover tail `"cd"` reversed is `"dc"`, and the answer is `"dcabacd"`. Its reverse is the same string, so it is a palindrome, and no shorter one exists.
