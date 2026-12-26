## Pattern

Substring search for a string that grows by one copy of the word at a time.

## Key insight

`k` copies joined always begin with `k - 1` copies joined. So the first count that is missing rules out every larger one, and the count before it is the answer.

## Questions that lead there

1. Show `question`. Where does the word stand in the sequence? How many copies are in a row?
2. Pick a count, say 2. What string would you search for, and what would finding it tell you?
3. What is the largest count worth trying, given the two lengths?
4. If 3 copies joined are in the sequence, what does that say about 2 copies?
5. Turn it round: if 2 copies are missing, can 3 be there? Show `one-more`, then step through it. What do the blue letters say?
6. So when can we stop, and which count do we return?
7. Show `three-positions` and take one step. The word stands at three positions. Why isn't the answer 3?
8. Take the next step. The first copy stands alone. How did the search still find two in a row?
9. Take the last step. Why are only two positions worth trying for three copies?
10. How many searches can there be, and what does each one cost?

## Traps

- **Counting every position where the word stands.** Ask: "What if another letter stands between two copies?" Let them run `separated-occurrences`, where this gives 2 and the answer is 1.
- **Counting only the copies in a row from the first one.** Ask: "Could more copies stand in a row later?" Let them run `best-run-later`, where this gives 1 and the answer is 2.
- **Counting copies that share letters.** Ask: "How many copies of 'aa' fit end to end in 'aaaaa'?" Let them run `all-same-char-k2`, where counting all four positions is wrong and the answer is 2.
- **Starting the count at 1.** Ask what to return when the word is missing. Let them run `single-char-no-match`, where the answer is 0.

## Prerequisites

- Substring search: finding one string inside another.
- Joining strings.
