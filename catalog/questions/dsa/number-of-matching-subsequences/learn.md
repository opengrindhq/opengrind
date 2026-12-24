## Pattern

Many short words checked against one long string. Read the string once and let every word move along with it.

## Key insight

An unfinished word waits for exactly one letter. Keep the words in buckets by that letter. Each letter of the string then touches only the words that can use it.

## Questions that lead there

1. Show `question`. How would you check just one of these words by hand?
2. When the letter you need turns up, should you take it or wait for a later one? Why is the first one safe?
3. Show `every-letter`, then step through it. How many reads are there for three words and four letters?
4. How many is that for 5,000 words and 50,000 letters? Which of those reads did nothing?
5. If you knew where each letter stands in the string, what would you skip? Show `jump`, then step through it.
6. In that picture, why is the first place of a crossed out for the second letter of aa?
7. Now read the string only once, for all the words. What does each unfinished word wait for?
8. A letter arrives. Which words can move, and which need no look at all?
9. How would you store the words so you find the ones that move at once? Show `waiting`, then step through it.
10. The word aa goes back into the bucket it came from. Why must it not move again on the same letter?
11. How many times can one letter of one word be taken? So what is the total work?

## Traps

- **Checking letters without order.** Ask: "The string has a t, an a and a p. Is that enough to make tap?" Let them run `letters-in-wrong-order-trap`.
- **Carrying on from where the last word stopped.** Ask: "Which letters of the string may the second word use?" Let them run `shared-pointer-trap`.
- **Using one letter twice.** It happens when the search allows the index just used, or when a bucket is walked while words go back into it. Ask: "Can one a in the string make both letters of aa?" Let them run `repeat-letter-trap`.

## Prerequisites

- Walking a string with an index.
- A dictionary whose values are lists.
- Binary search in a sorted list, for the middle approach only.
