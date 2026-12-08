## Compare each window

Try every starting position. At each one, compare the pattern with the text one character at a time, and stop at the first mismatch. If every character agrees, record the position. This is simple and always right. The cost is the trouble: a text like `aaaa...ab` with a pattern of many `a`s makes almost every start compare nearly the whole pattern. That is about n times m character comparisons, O(n * m) time, with O(1) extra space.

## Rolling hash with a check

Give each window a number. Pick a base, here 256, and a modulus, and compute the number as the window's characters read as digits in that base. When the window slides one place, the number changes in constant time. Remove the leaving character's digit, shift the rest one place with a multiply, and add the arriving character.

Equal strings always get equal numbers, so no match is missed. Different strings can share a number, so each time two numbers agree, compare the characters in the window before reporting it. That check is what keeps the answer exact.

Take `abracadabra` with the pattern `abra`. The pattern's number is computed once. The windows of length 4 are `abra`, `brac`, `raca`, `acad`, `cada`, `adab`, `dabr`, `abra`. Each one's number follows from the one before it. The numbers agree at the first and the last window, the characters match there, and the answer is positions 0 and 7.

The numbers take O(n + m) time in total, and each window costs constant work. The space is O(1) beyond the output.
