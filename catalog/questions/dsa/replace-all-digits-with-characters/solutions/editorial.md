## Walk once, shifting from the letter before

Every digit sits right after a letter. Letters are never changed, so each digit can be replaced using the letter just before it, and that replacement never affects any other digit.

Walk the string from left to right. At each odd index, take the letter at the index before it, move forward in the alphabet by the digit's value, and write that letter in place of the digit. Letters at even indices are left alone.

Take `q5r0`. The digit at index 1 is `5`, and five places after `q` is `v`. The digit at index 3 is `0`, and zero places after `r` is still `r`. The result is `qvrr`.

The walk looks at each character once and does a constant amount of work for it, so the time is O(n). The output is a new string of the same length, so the space is O(n). Strings are short here (at most 100 characters).

Working on a list of characters keeps each step simple: read the letter, read the digit, write the result. The only detail to remember is that the digit's value is a number, so it must be converted before the shift.
