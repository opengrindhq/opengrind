## Pattern

Find the longest prefix that is a palindrome, then mirror the rest of the string onto the front.

## Key insight

A prefix is a palindrome exactly when it matches its own reverse. So the question becomes: which prefix of the string also appears as a suffix of the reversed string? A single pass that matches a string against itself, one letter at a time, answers that for every length at once.

## Questions that lead there

1. Which letters must you add, and which letters can you keep as they are?
2. What is the longest stretch from the front that is already a palindrome?
3. Can a palindrome have its centre between two letters? Give an example.
4. Could you compare the string with its reverse, and which prefix of the string agrees with a suffix of the reverse?
5. If a match fails, where can you safely resume checking, without starting over?

## Traps

- **Looking only at odd-length palindromes.** Ask whether the whole string could be a palindrome with an even length. Let them run `even-palindrome-trap`.

## Prerequisites

- Palindromes, and how to check one with two indices.
- Prefix tables or failure functions for pattern matching, or a willingness to derive the matching from first principles.
