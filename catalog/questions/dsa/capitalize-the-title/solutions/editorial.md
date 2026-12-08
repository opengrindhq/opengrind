## Decide each word's case

Split the title into words on the spaces. Each word can be fixed on its own, because the rule looks only at its length. A word of one or two letters becomes all lower case. Any longer word gets an upper-case first letter and lower-case letters after it. Then join the fixed words with single spaces.

Take `mAKE eVERY lETTER cOUNT`. Its four words have 4, 5, 6 and 5 letters. Each one is longer than two letters, so they become `Make`, `Every`, `Letter` and `Count`. Joined with spaces, the title is `Make Every Letter Count`.

Now a title with short words. In `to BE or NOT`, the words `to`, `BE` and `or` have two letters or fewer, so they become `to`, `be` and `or`. `NOT` has three letters, so it becomes `Not`.

The work is one pass over the characters. Every letter is read once and written once, so the time is O(n) and the new title takes O(n) space, where n is the length of the title.
