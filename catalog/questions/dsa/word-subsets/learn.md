## Pattern

Many checks replaced by one. Each word becomes a count for each letter, and the counts of the second list are folded into a single row before the first list is read.

## Key insight

For each letter, only the largest count that any one word of `words2` asks for matters. A word that reaches the largest reaches all the others too. So one row of 26 numbers can stand in for the whole second list.

## Questions that lead there

1. Show `question`. What do you count to tell whether `oo` is a part of `month`?
2. How would you find the answer with no cleverness at all? Show `every-pair`, then step through it.
3. Which rows cost the most checks? How many checks could that be for 10,000 words in each list?
4. Look only at the letter `o`. `on` asks for one, `oo` for two and `mo` for one. How many must a word have to pass all three?
5. Does `mo` need an `o` that `oo` didn't already use?
6. So what is worth keeping from the second list, for each letter? Show `fold`, then step through it.
7. Why does the `o` column stay as it is when `mo` arrives?
8. How would you check `moon` now? Show `one-check`, then step through it.
9. When a word falls short of `need`, how do you know that some word of `words2` really fails? Which one?
10. What if we had added the counts instead? Show `added-up`, then step through it.

## Traps

- **Checking only that a letter is there.** Ask: "Does a word with one c pass a word that needs two?" Let them run `one-c-is-not-two`.
- **Adding the counts.** Ask: "If two words of the second list both have a b, how many b's must a word have?" Let them run `shared-letters-of-words2`.
- **Not clearing the counts between words of the second list.** The counts then grow into a sum. Ask what the row should hold when a new word starts. Let them run `duplicates-in-words2`.
- **Asking for equal counts.** Extra copies are fine. Ask whether a longer word can still pass. Let them run `z-only`.

## Prerequisites

- Counting letters with an array of 26 numbers, or with a hash map from letter to count.
- Comparing two arrays position by position.
- Nested loops, and how their cost grows with the lengths of the lists.
