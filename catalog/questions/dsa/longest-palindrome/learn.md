## Pattern

Count the items, then build from the counts: use every whole pair, and at most one spare.

## Key insight

A palindrome is pairs of equal letters, plus at most one single letter in the middle. So every letter gives all its pairs, and one spare can be used, whichever letter it comes from.

## Questions that lead there

1. Show `question`. Does the order of these letters limit what you can build?
2. Show `partners`, the letters only. In a palindrome, which letter must equal the first one?
3. Show the pairs. Which place has no partner? Now show the middle.
4. How many letters without a partner can a palindrome hold?
5. You have three copies of a letter. How many can stand in pairs, and what is left?
6. Show `groups`, then step through it. Before each step, ask how many letters of the run are used.
7. Two different letters each have a spare. Can both be used?
8. The sort only gave us the size of each run. What gives the sizes in one pass? Show `tally`, then step through it.
9. Show `pairs-and-spares`, then step through it. What does the code have to remember about the spares?

## Traps

- **Never filling the middle.** Ask: "Which of the letters you left out could still go in?" Let them run `odd-centre`.
- **Leaving out a letter with an odd count.** Ask what two of its three copies can do. Let them run `odd-centre`.
- **Adding 1 for every odd count.** Ask how many middle places there are. Let them run `one-capital`.
- **Mixing upper and lower case.** A capital letter and its small form can't be partners. Let them run `mixed-case`.

## Prerequisites

- Counting items with a hash map or an array.
- What a palindrome is, and the remainder `count % 2`.
