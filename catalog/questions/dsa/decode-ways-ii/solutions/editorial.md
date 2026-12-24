## Walk every decoding one piece at a time

A star is nine digits at once. So we choose two things together: a digit for each star, and where to cut the string.

The plain way is to try every choice. Start at the first character and take a piece. One character works unless it is 0, and a star alone can be any digit from 1 to 9. Two characters work when they can make a number from 10 to 26. Then go on from the character after the piece. When the string is used up, that is one decoding.

The picture below runs this on `*6`. Watch the blue row. Every box there made the same cut, and walked the same 6 again.

<figure data-figure="every-walk"></figure>

It is correct, because every choice is tried and two different walks never give the same pieces. But a star multiplies the walks by nine or more. For `n` stars there are more than 10^n walks but fewer than 11^n, so the time is O(11^n). The walks still waiting, each with its pieces so far, take O(n²) space.

## Two running counts

The nine blue walks differ only in the star's digit. We don't need to walk them one by one. We can multiply.

Look at the last piece of a decoding. It is the last character alone, or the last two characters together. So for each character we need two small numbers:

- how many letters it can be alone: 9 for a star, none for a 0, and 1 for any other digit;
- how many codes it can make with the character before it.

The second number is where most mistakes happen. The picture below finds it for each pair of neighbours in `2*0**8`. Watch which row and which column each pair may use.

<figure data-figure="pair-codes"></figure>

A 1 in front works like the 2 there, but its whole row fits: `1*` makes 9 codes, from 11 to 19.

Now fill one box for each character, holding the ways to decode the string up to it. Any letter for the last character alone can follow every way in the box before, so multiply those two. Any code for the pair can follow every way in the box two back, so multiply those too. Then add the two products.

Step through the picture below. Each arrow carries the number it multiplies by.

<figure data-figure="two-counts"></figure>

A new box reads only the two boxes before it. So the code keeps just those: `prev1` for the box before, and `prev2` for the box two back. Building each count from smaller counts already worked out is called dynamic programming.

### Why it's correct

Every decoding ends in one character or in two, never both, so adding counts each one once. Different digits for a star give different letters, so multiplying counts no decoding twice either. The first box is 1, because there is one way to decode nothing.

The traps are all in the pair:

- A star is never 0, so `1*` has 9 codes, not 10. On `11*`, counting 10 gives 28, but the answer is 27.
- Codes stop at 26, so `2*` has 6 codes, not 9. On `2*3`, counting 9 gives 20, but the answer is 17.
- A star in front can be 1 or 2. On `*5`, counting only 15 and forgetting 25 gives 10, but the answer is 11.

### Cost

Each character takes a fixed amount of work, so the time is O(n). Only two counts are kept, so the space is O(1). The counts grow very fast, so take them modulo 10^9 + 7 at every step.
