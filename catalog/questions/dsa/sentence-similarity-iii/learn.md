## Pattern

Two pointers: match two lists inward from both ends, and check that the matches cover the whole shorter list.

## Key insight

An added run splits the shorter sentence into a start and an end, and changes neither. Let the start match as many words as it can. Then the end has the fewest words left to match, so that one place settles the answer.

## Questions that lead there

1. Show `question`. Which of the two sentences can hold the extra words?
2. If you may only take words out of the longer sentence, what are you looking for?
3. How would you find that cut with no cleverness? Show `every-cut`, then step through it.
4. Look at the cut that worked. Which parts of the shorter sentence did it keep?
5. Show `both-ends` at its start. Each row cuts at another place. The first words are the same: which rows does that help?
6. Step to the first word that differs. Why does every row that cuts further right fail?
7. Why can we forget the rows that cut further left? What would the end have to match there?
8. One row is left. Which words do you still need to compare, and from which side? Step to the end.
9. When is the answer no? Show `two-places`, then step through it.
10. What if the start already matches every word of the shorter sentence?

## Traps

- **Expecting the extra words at the end.** Ask: "Where can the added words sit?" Let them run `insert-in-middle`.
- **Comparing letters instead of words.** Ask: "Can an added run start in the middle of a word?" Let them run `glued-insert`.
- **Counting one word from both ends.** Ask: "How many words did the start leave for the end?" Let them run `example-2`.
- **Only checking that the shorter words appear in order.** Ask: "How many separate places did you add words at?" Let them run `added-at-two-places`.

## Prerequisites

- Splitting a string on spaces.
- Comparing two lists from either end.
