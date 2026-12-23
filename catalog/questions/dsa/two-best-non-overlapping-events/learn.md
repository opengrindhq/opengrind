## Pattern

Sort, store a suffix maximum, then use binary search to find each item's best partner. It fits when the partners allowed for any item form one tail of the sorted list.

## Key insight

Once the events are sorted by start, the events that can follow a given one are always a tail of the list. Store the best value of each tail once. Then each event needs only the place where its tail begins.

## Questions that lead there

1. Show `question`. Which two events can you attend together, and why not the first two?
2. How would you find the best total with no cleverness? Show `every-pair`, then step through it.
3. How many ordered pairs is that for 100,000 events? What does each row look for?
4. Show `tail` up to the time after the first event ends. Which events can go second? Does it matter where they end?
5. Now show the starts. Where do the ones that fit sit? What changes if another event goes first?
6. So if the list is sorted by start, what is the one number you want to know about each tail?
7. How can you get that number for every tail without reading the list again? Show `best-from-here`, then step through it.
8. How do you find where an event's tail begins, when the starts are sorted?
9. Show `walk`, then step through it. At the event from 4 to 6, why does the tail not begin at the event that starts at 6?
10. What does the 0 after the last event do for an event that nothing can follow?

## Traps

- **Events that touch.** Ask: "At the moment they meet, is the first event still running?" Let them run `two-touching`.
- **Most valuable event first.** Ask whether the best pair must include the most valuable event. Let them run `greedy-trap`, then step through the picture of taking the top event first.
- **One event alone.** Ask what the answer is when every pair clashes. Let them run `all-overlap`.
- **Only pairing in input order.** Ask whether the event listed first must also happen first. Let them run `unsorted-input`.

## Prerequisites

- Sorting a list by one field of its items.
- Binary search for the first value greater than a given one.
- Keeping a running maximum while walking a list from its end.
