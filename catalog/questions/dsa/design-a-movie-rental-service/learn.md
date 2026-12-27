## Pattern

A heap for each group, with lazy deletion: leave an out-of-date entry where it is, and throw it away when it reaches the front.

## Key insight

An out-of-date entry can only do harm at the front of its heap. So a rent or a drop never searches for the old entry. A search checks each front entry against the set of rented copies. It throws away the ones that are out of date, and stops when it has five.

## Questions that lead there

1. Show `question`. After shop 1's copy of movie 4 is rented, which two answers change?
2. What is the simplest way to answer correctly after any call? Show `scan`, then step through it.
3. How many copies does one search read there? How many does it return?
4. What could each movie keep, so that its cheapest free copy is always in front? What breaks a tie?
5. A copy is rented. Where is its entry in that heap, and what would it cost to find?
6. Suppose we leave the entry there. When does it do harm, and how could you tell that it is out of date? Show `looks`, then step through it.
7. Why does nobody look at shop 6's entry?
8. The search took five good entries out. What must it do before it returns?
9. A copy comes back. Does its movie's heap need a new entry? Show `twice` and step to the wrong answer.
10. What would you keep, to know whether the old entry is still there? Show `session`, then step through it. Compare the two drops.
11. One search can throw away many entries. Why is the total still small?

## Traps

- **Adding an entry on every drop.** The old one may still be waiting, and the shop is then listed twice. Let them run `back-before-search`.
- **Adding an entry on every rent.** The same slip in the rented heap: a copy rented, dropped and rented again is reported twice. Let them run `example-4`.
- **Never adding an entry on a drop.** Once a search has thrown the old entry away, the copy is lost. Let them run `drop-then-search`.
- **Not putting the kept entries back.** The next search for the movie finds too few shops. Let them run `equal-prices-ties`.
- **Comparing prices only.** Equal prices go to the smaller shop, not to the one given first. Let them run `tie-input-order`.

## Prerequisites

- Looking up a value by its key in a hash map or a hash set.
- What a heap offers: the smallest item in front, and O(log n) to add an item or remove the front one.
- Comparing two items by one field, and by the next field on a tie.
