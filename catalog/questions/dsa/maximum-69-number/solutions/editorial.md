## Try every single change

Write the number as its digits. For each position, flip that digit (a six becomes a nine, a nine becomes a six) and build the new number. Keep the largest of these candidates and the original number.

This checks at most four candidates, each built from its digits, so it runs in O(d^2) time for `d` digits and O(d) space. It is correct, and at these limits it is quick.

## Change the leftmost six

A digit's place decides how much a change is worth. Turning a six into a nine adds 3 times that place value, so a change at a higher place adds more. Turning a nine into a six always lowers the number, so a nine never gets changed.

So the best move is to change the leftmost six, if there is one. Find it with one scan from the left, change it, and stop. This takes O(d) time and O(d) space for the digit string.

Take `num = 9696`:

| Position (from left) | Digit | Candidate |
|---|---|---|
| 0 | 9 | 6696 (a nine became a six, so it loses) |
| 1 | 6 | 9996 |
| 2 | 9 | 9666 (a nine became a six, so it loses) |
| 3 | 6 | 9699 |

The best candidate is 9996, which is the leftmost six turned into a nine. Both methods agree.
