## Pattern

Dynamic programming over subsets. A state is the set of words placed so far and the word placed last. The set is stored as a bitmask.

## Key insight

Two strings that used the same words and end in the same word can be finished in exactly the same ways. A next word shares letters only with the last word. So only the shorter string needs to be kept.

## Questions that lead there

1. Show `question`. Why is the answer shorter than the three words written one after another?
2. How would you find how many letters two words share? Show `shared-letters`, then step through it.
3. Is that number the same when the two words change places?
4. Once the order of the words is fixed, is there anything left to choose?
5. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
6. How many orders do twelve words have?
7. Would it be safe to always glue the two pieces that share the most? Show `greedy-merge`, then step through it.
8. Go back to `every-order`, at a step with a pink row. Both strings end in the same word. What would a fourth word share with each of them?
9. So what is the least you must remember about a string, to know how it can go on?
10. Show `placed-sets`, then step through it. Why are some boxes dots?
11. Stop where two strings land in one box. Which one do we keep, and why is dropping the other safe?
12. Why is a row final by the time we take it?
13. We have the shortest length. How do we get the string? Show `walk-back`, then step through it.
14. How could one number stand for a set of words, so it can index the table?

## Traps

- **Gluing the pair that shares the most.** Ask: "Whose start or end did that glue use up?" Let them run `greedy-trap`.
- **Keeping one string for each set of words.** Ask: "Could a longer string with another last word win later?" Let them run `second-trap`.
- **Starting only from the first word.** Ask which words may begin the answer. Let them run `second-trap`.
- **Reading the shared letters the wrong way round.** Ask which of the two words comes first. Let them run `example-2`.
- **Returning the length, or losing the order.** Ask what each box must remember to give the string back. Let them run `example-1`.

## Prerequisites

- Comparing the end of one string with the start of another.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
