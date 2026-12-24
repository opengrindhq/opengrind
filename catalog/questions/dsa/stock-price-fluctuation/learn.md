## Pattern

Two heaps with lazy deletion: keep the highest and the lowest at the front, leave outdated entries where they are, and drop one only when it reaches the front.

## Key insight

A correction makes an old price wrong, and finding that price inside a heap would take a search. So don't look for it. An outdated price can do harm only from the front, so check the front against the records before trusting it.

## Questions that lead there

1. Show `question`. The last update names time 7 again. What should happen to the old price?
2. What is the least we must store to answer every query correctly? Show `scan`, then step through it.
3. What does each query cost, and what would 100,000 calls cost?
4. Which timestamp decides the current price? Can that timestamp ever move back? So what do we keep for it?
5. Could we also keep just the highest and the lowest price? Show `kept-highest`, and stop at the correction. What will `maximum` return?
6. When the highest price is corrected, which price should take its place? What gives us that one quickly?
7. A max-heap keeps the highest in front. When a price is corrected, where is the old one in the heap, and what would it cost to find it?
8. Does it have to leave right away? When could it give a wrong answer?
9. How can we tell that the price at the front is out of date? Show `two-heaps`, then step through it.
10. One query can drop many prices. How many can be dropped over the whole test?

## Traps

- **Keeping only the highest and lowest.** Ask what the highest is once it has been corrected down. Let them run `correct-to-lower-max`, then `correct-to-higher-min` for the other side.
- **Reporting the last price as the current one.** Ask: "Does current depend on the time, or on the order of the calls?" Let them run `older-timestamp-last-call`.
- **Trusting the front without a check.** Ask what the records say for that timestamp. Let them run `correct-to-lower-max`.
- **Dropping only one outdated price.** Ask what is in front after the first drop. Let them run `two-outdated-at-front`.
- **Storing the latest price and changing it only for a later timestamp.** Ask what happens when the latest record itself is corrected. Let them run `correct-latest-then-current`.

## Prerequisites

- A dictionary that finds a price by its timestamp.
- A heap: reading the front in O(1), and adding or removing in O(log n).
- Storing pairs in a heap, compared by their first part.
