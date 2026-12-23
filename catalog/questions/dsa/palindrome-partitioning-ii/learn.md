## Pattern

Dynamic programming over prefixes: each prefix's answer comes from a shorter one, by choosing its last piece. The palindromes come from growing outward from each middle.

## Key insight

The last piece of a prefix is a palindrome. If it runs from `l` to `r`, it costs one cut more than the fewest cuts up to `l - 1`, or no cut when it starts the string. Keep the smallest cost for each `r`.

## Questions that lead there

1. Show `question`. Where would you cut `aabbc`, and why can't one cut do it?
2. What if you always take the longest palindrome off the front? Try it on `aaba`.
3. How would you find the best plan without guessing the first piece? Show `first-pieces`, then step through it.
4. Which boxes in the tree were solved twice? What would that cost for 2,000 letters?
5. Look at the end instead. If you knew the last piece of a string, what would you need to know about the part before it?
6. What if that last piece starts at the very first letter?
7. How could you find every palindrome without checking each piece from its ends? Show `middles`, then step through it.
8. When a pair differs, why is it safe to stop growing?
9. You have just found the palindrome from `l` to `r`. Which stored number does it read, and which can it lower? Show `last-piece`, then step through it.
10. Why is the number it reads already final?

## Traps

- **Taking the longest piece first.** Ask what the rest of the string needs after that piece. Let them run `greedy-trap`.
- **Adding a cut for a piece that starts the string.** Ask what comes before it. Let them run `two-same`.
- **Counting pieces instead of cuts.** Ask how many cuts one whole piece takes. Let them run `example-1`.
- **Growing only from letters.** Ask where the middle of a two-letter palindrome is. Let them run `two-same`.

## Prerequisites

- Palindromes, and checking one from its two ends.
- Recursion, and why solving the same part twice is waste.
- A list where each value is built from earlier ones.
