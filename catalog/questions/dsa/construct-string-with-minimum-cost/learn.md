## Pattern

Dynamic programming over how much of the target is built, with an Aho-Corasick automaton to find the words that end at each letter.

## Key insight

The lowest total for the first few letters is all the rest needs to know. And every word that ends at a letter is an ending of the one node we stand on, so its links name them all without reading a letter twice.

## Questions that lead there

1. Show `question`. Which words can come first? Does the cheaper first step always lead to the lower total?
2. Two different sets of words both build the first three letters. Which one do we need to remember, and why?
3. How would you fill a box for each number of letters with no cleverness at all? Show `every-word`, then step through it.
4. Why is nothing tried from box 2? Why does box 3 change after it was filled?
5. How many comparisons is that for 50,000 words and 50,000 letters?
6. Several words may begin with the same letters. How could they share the work? Show `build`, then step through it. What does ∞ on a node mean?
7. Show `walk`, then step through it. What ends a walk?
8. The target is 50,000 letters `a`, and the words are `a` and 25,000 of them. What does each walk read again?
9. We have just read `abc`. Which shorter endings could also begin or be a word? Show `links`, then step through it. Why must the parent's link be ready first?
10. Show `sweep`, then step through it. After `abc`, the next letter is `b`. Where do we go, and what did we not read again?
11. At one letter, how many different words can end if all the words together have 50,000 letters?

## Traps

- **Taking the longest word that fits.** Ask: "Which letters are left, and can any word cover them?" Let them run `longest-first-trap`.
- **Trying only the word on the node we stand on.** Ask: "Does a shorter word end at this letter too?" Let them run `example-1`.
- **Keeping the last price of a repeated word.** Ask: "The list has this word twice. Which price would you pay?" Let them run `many-words`.
- **Returning the "not found" mark, or 0, when the target can't be built.** Ask: "What does the last box say if no word covers the last letter?" Let them run `stranded-tail`.

## Prerequisites

- Filling a row of answers, each from smaller ones.
- Tries: one letter on each node, and a mark where a word ends.
