## Try every placement

The parentheses decide two things at once: what is added inside, and what is left outside to multiply. A placement that looks good for one can be terrible for the other.

A tempting shortcut is to make the sum inside as small as possible. The picture below tries it on `134+82`. The grid has a row for each place of the left parenthesis and a column for each place of the right one. Watch which sum the shortcut keeps, and what that placement is really worth.

<figure data-figure="smallest-inside"></figure>

The smallest sum inside is 12, but it leaves 13 and 2 outside, and they multiply it to 312. Leaving nothing outside isn't always best either. Wrapping the whole sum gives 216, and there is a better answer.

So don't guess. The string has at most 10 characters, which leaves at most 9 digits. Split 4 and 5, they give 4 × 5 = 20 placements, and no other split gives more. We can work out the value of each one.

For one placement, cut the string into three parts:

- the digits before the left parenthesis, read as a number
- the sum inside
- the digits after the right parenthesis, read as a number

The value is the product of the three. When a side has no digits, use 1, because multiplying by 1 changes nothing.

The picture below fills the same grid with real values. The green cell is the smallest so far.

<figure data-figure="every-placement"></figure>

The winner is `1(34+8)2`, worth 84. The 1 outside takes 100 away from the first number, and multiplying by 1 costs nothing. The 2 outside doubles the sum, but turns 82 into 8. This is called brute force, or trying every case, and here it is the right tool.

### Why it's correct

Every legal answer has its left parenthesis before one digit of the first number. Its right parenthesis comes after one digit of the second. The two loops visit each such pair once, so each placement is measured. The smallest value we see is the smallest there is.

On a tie, any placement is accepted. The code keeps the first, because it replaces the best only when a value is strictly smaller.

Two slips break it:

- **Using 0 for an empty side.** Then every placement with an empty side seems to be worth 0, and one of those wins. On `91+4` that returns `(91+4)`, worth 95, when `9(1+4)` is worth 45.
- **Never trying the two ends.** If the left parenthesis must leave a digit outside, `8+15` has no placement at all. Its answer is `(8+15)`.

### Cost

Say the string has `n` characters. There are O(n²) placements. Each one cuts and reads O(n) characters, so the time is O(n³). With `n` at most 10, that is a few hundred steps. The pieces and the best string take O(n) space.
