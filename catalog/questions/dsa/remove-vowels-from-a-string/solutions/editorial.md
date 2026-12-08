## One pass, keep the rest

Walk the string from left to right. For each character, check whether it is one of the ten letters a, e, i, o, u in either case. If it is not a vowel, add it to the answer. If it is, skip it. Spaces and consonants always pass the check, so they keep their place and their order.

Every character is looked at once, so the time is O(n) for a string of n characters. The answer needs O(n) space. Checking a character against a fixed set of ten letters is constant work.

A slower idea is to delete the vowels one at a time, rescanning the string each time. That is also correct, but each deletion copies the rest of the string, which makes it O(n²) in the worst case.

## Walkthrough

On `Banana Bread`, the characters go like this:

| Character | Vowel? | Action | Answer so far |
|---|---|---|---|
| B | no | keep | B |
| a | yes | skip | B |
| n | no | keep | Bn |
| a | yes | skip | Bn |
| n | no | keep | Bnn |
| a | yes | skip | Bnn |
| space | no | keep | Bnn plus a space |
| B | no | keep | Bnn B |
| r | no | keep | Bnn Br |
| e | yes | skip | Bnn Br |
| a | yes | skip | Bnn Br |
| d | no | keep | Bnn Brd |

The answer is `Bnn Brd`. The walk takes O(n) time and O(n) space.
