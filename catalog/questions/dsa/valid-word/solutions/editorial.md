## One pass with a vowel flag and a consonant flag

The four rules can all be checked in one walk through the word. Start with the length check, since a short word is invalid no matter what it contains.

Then look at each character in turn:

- A digit is allowed. It sets neither flag, because it is not a letter.
- Any other character that is not an English letter makes the word invalid straight away.
- A letter in the set `a`, `e`, `i`, `o`, `u`, in either case, sets the vowel flag.
- Any other letter sets the consonant flag.

When the walk ends, the word is valid only when both flags are set.

Take the word `Seed7`. It is five characters long, so the length check passes. `S` sets the consonant flag. `e` sets the vowel flag. The next `e` and the `d` change nothing new, and `7` is a digit, so it sets neither. Both flags are set, so the word is valid.

The walk looks at each character once, so this is O(n) time, and it needs only two flags, so O(1) space.

Counting a digit as a consonant fails on `1a2`, which has no consonant letter. Checking only lower-case vowels fails on `Eb9`, where the `E` is a vowel.
