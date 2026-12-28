## Pattern

Counting the ways to cut a string into pieces from a list, where the count for each prefix is built from the counts for shorter prefixes.

## Key insight

Every way ends with exactly one last piece. Take it off, and a way to build a shorter prefix is left. So the count for a prefix is the sum of the counts before each symbol that ends it. Start with one way to build nothing.

## Questions that lead there

1. Show `question`. How many ways can you find by hand? May a symbol be used twice?
2. Would you always take the longest symbol that fits? What does that do to ABC with the symbols A, AB and BC?
3. If you try every symbol that fits at the front, what question is left about the other letters?
4. Write that as a function that calls itself. What should it answer when nothing is left, and why not 0?
5. Show `calls`, then step through it. Which letters are asked about twice? What happens to that work in a long word?
6. Now look at the last piece instead of the first. Show `last-piece` up to the first covered piece. What is left when you cover it?
7. Show the rest of `last-piece`. In what two ways can NO end? Why is it safe to add the two counts?
8. What would you keep for each prefix, and in what order would you fill it in?
9. Show `boxes`, then step through it. Which earlier box does each arrow come from? Why is that box already final?
10. What happens when a symbol fits, but the box before it holds 0?
11. How far back does each box need to look? What does the whole loop cost?

## Traps

- **Taking the longest symbol first.** Ask: "After AB, what can cover the C?" Let them run `greedy-trap`.
- **Stopping at the first symbol that fits.** Ask: "Can the same prefix end in another way?" Let them run `example-2`.
- **Leaving the box for no letters at 0.** Ask: "Where does the first 1 come from?" Let them run `example-1`.
- **Looping over the symbols on the outside.** This counts A then AA, but misses AA then A. Ask: "Are those the same way?" Let them run `example-4`.
- **Using each symbol once.** Ask: "Does the statement limit how often a symbol is used?" Let them run `repeated-letter`.
- **Ignoring upper and lower case.** Ask: "Is Co the same symbol as CO?" Let them run `case-matters`.
- **Forgetting the remainder, or searching with nothing kept.** Ask: "How big is the count for 5,000 letters A?" Let them run `all-a-long`.

## Prerequisites

- Substrings and positions in a string.
- A function that calls itself on a smaller part of its input.
- A set, for checking quickly whether a piece is a symbol.
- The remainder of a sum, taken after each addition.
