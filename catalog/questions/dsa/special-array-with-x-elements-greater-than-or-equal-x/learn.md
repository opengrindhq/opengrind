## Pattern

Count how many values there are of each size, then add up the counts from the largest size down. Values too large to matter share the last bucket.

## Key insight

With `n` values, `x` can't be more than `n`, so a value above `n` can count as `n`. When `x` drops by one, the only new values are those in bucket `x`. The total never falls while `x` does, so they can be equal at most once.

## Questions that lead there

1. Show `question`. If someone claims that x is 4 here, how would you check it?
2. What is the largest x that six values could ever give? Why?
3. Show `try-each`, then step through it. What does each try read again?
4. The answer is 3. Is 3 in the list? Does it need to be?
5. When x drops by one, which values still count? Which ones are new?
6. The list has a 9 and only six values. Would anything change if the 9 were a 6? Show `fill`, then step through it.
7. How do we get the count for the next x without reading the list again? Show `walk-down`, then step through it.
8. As x falls, what can the total do? Show `no-match`, then step through it.
9. So how many values of x can work for one list?
10. How many buckets are there, and what does that make the total cost?

## Traps

- **Counting only values greater than x.** Ask what "at least" says about a value equal to x. Let them run `strict-trap`.
- **Trying only values that are in the list.** Ask whether x has to be one of them. Let them run `answer-not-element`.
- **Stopping when the total is x or more.** Ask what "exactly" allows. Let them run `example-1`.
- **Making the last bucket one too small.** Ask what the largest possible x is for four large values. Let them run `all-four`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total.
