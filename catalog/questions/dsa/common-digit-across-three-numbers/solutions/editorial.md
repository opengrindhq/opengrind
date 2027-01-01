## Look for each digit of the first number

The shared digit can sit anywhere. It may be the first digit of one number and the last digit of another.

So comparing the numbers place by place goes wrong. The picture below tries it on 273, 531 and 835. Watch each column fail, even though 3 is in all three numbers.

<figure data-figure="same-place"></figure>

We have to look for a digit anywhere in a number. But which digits should we look for? The answer is in all three numbers, so it is one of the digits of `a`. That leaves at most three to check.

Take the digits of `a` one at a time. Look for each one anywhere in `b` and anywhere in `c`. If both have it, return it. If either lacks it, move on to the next digit.

The picture below runs this on the first example. Watch the 2: `c` has one, but `b` doesn't, and that is enough to rule it out.

<figure data-figure="look-up"></figure>

### Cost

There are at most three digits to look for, and two numbers of three digits to search. That is at most 18 comparisons, so O(1) time and O(1) space. The weak point is the repeated search: `b` and `c` are read again for every digit of `a`. With `n` digits in each number, that grows to O(n²).

## Intersect the digit sets

A digit that one number lacks can never be the answer. So reading a number once is enough: it tells us every digit to drop.

Start with all ten digits as candidates, in a set called `shared`. A set holds each value once and can quickly say whether a value is in it. Collect each number's digits into a set too, and keep in `shared` only the digits that number has. Keeping what two sets have in common is called set intersection.

The picture below runs this on the first example. Each digit has its own column, so where it sat in the number no longer matters. Watch the `shared` row shrink until one digit is left.

<figure data-figure="keep-shared"></figure>

At the end, either one digit is left or none is. The next picture shows the second case, on 123, 456 and 789.

<figure data-figure="none-left"></figure>

If `shared` is empty, return -1. Test for an empty set, not for a digit of 0. On 100, 200 and 300 the answer is 0, a real digit.

### Why it's correct

After each number, `shared` holds exactly the digits that every number so far has. A digit leaves only when a number lacks it, and nothing is ever added back. So after the third number, whatever is left is in all three. The question promises there is at most one.

Sets also settle repeated digits. In 611, 151 and 191, the digit 1 appears six times. Counting copies and waiting for a total of exactly 3 would miss it. A set records only that each number has a 1.

### Cost

Each number is read once, and `shared` never holds more than ten digits. Three numbers of three digits make this O(1) time and O(1) space. With `n` digits in each number it would be O(n) time, still with at most ten digits in each set.
