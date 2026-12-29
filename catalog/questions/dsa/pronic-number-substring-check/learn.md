## Pattern

Read every substring of up to nine digits, growing it one digit at a time. Test each value with one square root.

## Key insight

There are only two ideas. The cap of nine digits leaves at most nine substrings for each start. And four equal pronic rectangles with one extra cell make a full square, so `v` is pronic exactly when `4v + 1` is a perfect square, an integer times itself.

## Questions that lead there

1. Show `question`. Which other runs of digits could you read here? Is any of them pronic?
2. How many substrings begin at one position, if none may have more than nine digits? How many is that for 100,000 digits?
3. You have read 50 and the next digit is 1. How do you get 501 without reading the first two digits again?
4. How would you check that 5012 is pronic with no cleverness at all? How many tries could a nine-digit value take?
5. Show `four-rectangles` with one rectangle. If a value is pronic, what shape can its cells fill?
6. Put four of them in a ring. How long is each side of the big square? How large is the hole, and why is it always that size?
7. So what is always true of `4v + 1` when `v` is pronic? Now go the other way: if `4v + 1` is a full square, why must its side be odd, and what does that say about `v`?
8. Show `windows`, then step through it. At each red cell, ask which square came closest from below.
9. What would the test say about 0? What must happen before the test?
10. At the last step, three cells are blank. Why is it safe to stop?
11. Show `tenth-digit`, then step through it. Where should the loop have stopped?

## Traps

- **Counting 0.** Ask: "What does the test say about 0, and does 0 count here?" Let them run `zero-digit`.
- **Reading ten digits.** Ask: "How many digits does your longest substring have?" Let them run `only-ten-digits`.
- **A 32-bit integer for the test.** Ask: "How large can four times a nine-digit value be?" In C++ or Java, let them run `only-nine-digits`.
- **Reading only from the front.** Ask: "Can the pronic number begin in the middle?" Code that grows one number from the first digit misses 30 in 4030. Let them run `gap-thirty`.
- **Trying every N for every substring.** It is correct but slow. Ask: "How many tries does one value take, and how many values are there?" Let them run `all-sevens`.

## Prerequisites

- Two nested loops over the start and end of a substring.
- Building a number from its digits, one at a time.
- What a square root is, and how to round it to an integer.
