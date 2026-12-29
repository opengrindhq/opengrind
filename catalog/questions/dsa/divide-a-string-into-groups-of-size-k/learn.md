## Pattern

Splitting a string into chunks: pad it once to a multiple of k, then cut at every k-th position.

## Key insight

Once the length is a multiple of k, every cut is full and the last group needs no rule of its own. The number of fill letters is `(k - n % k) % k`, where n is the length of the string.

## Questions that lead there

1. Show `question`. Which groups are easy to make, and which one needs care?
2. With no cleverness at all, how would you get the first group, and then the next one? Show `cut-front`, then step through it.
3. Which letters does that write out again after each cut? How bad is it when k is 1?
4. Do we have to shorten the string to find where the next group starts?
5. Show `count-fill` at its start. How many letters sit in the last line, and how do you get that number from the length and k?
6. So how many places are empty? Step on and check.
7. If those letters are added first, what does every cut look like? Show `cut`, then step through it.
8. Now take a string that fits exactly. What does k minus the remainder give? Show `extra-group`, then step through it.
9. What small change makes that number 0 and leaves the others alone?

## Traps

- **Padding a string that already fits.** With no letter left over, k minus 0 adds a whole group of fill letters. Let them run `exact-fit-trap`.
- **Adding the leftover instead of what is missing.** The remainder counts the letters present, not the empty places. The two can be equal, so `example-1` passes. Let them run `example-4`.
- **Dropping the short group.** A loop that only cuts while k letters remain never reaches it. Let them run `example-3`, where the short group is the only one.
- **Leaving the last group short.** Cutting past the end gives fewer letters in some languages, with no error. Let them run `example-1`.

## Prerequisites

- Taking a part of a string by its start and end position.
- The remainder of a division.
