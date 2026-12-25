## Pattern

A simulation in arrival order with two min-heaps: seated friends by leaving time, and empty chairs by number.

## Key insight

An arriving friend never needs to look at a taken chair. Keep the seated friends with the next to leave in front, and the empty chairs with the smallest number in front. Move the chairs that have been left from one to the other, then take the front.

## Questions that lead there

1. Show `question`. Who is in the room when the marked friend arrives, and on which chairs?
2. In what order should we seat the friends? Is that the order of the list?
3. How would you find each friend's chair with no cleverness? Show `walk`, then step through it.
4. With 10,000 friends in the room at once, how many chairs does the last one look at?
5. Could you count the seated friends and use that as the chair number? Show `count-seated`, then step through it. What does the count miss?
6. When a friend arrives, which seated friends could have left? If the next one to leave is still here, what about the others?
7. Several chairs are empty. Which one do we want, and what would keep it within reach?
8. Show `piles`, then step through it. At friend 2, two chairs move across. Why is the first one left not the one taken?
9. At friend 6, nobody has just left. Where does the chair come from?
10. Why is a new chair opened only when no used chair is empty?

## Traps

- **Taken at the leaving time.** Ask: "One friend leaves at 2 and another arrives at 2. Is the chair empty?" Let them run `two-friends-tie`.
- **Counting the seated friends.** Ask: "One friend is seated. Must they be on chair 0?" Let them run `seated-count-trap`.
- **Moving only one chair.** Ask: "Two friends left before this arrival. How many chairs are empty?" Let them run `two-freed-at-once`.
- **Taking the chair left first.** Ask: "Chair 1 was left before chair 0. Which one does the rule want?" Let them run `gap-reuse`.
- **Seating friends in list order.** Ask: "Is friend 0 always the first to arrive?" Let them run `decreasing-arrivals`.

## Prerequisites

- Sorting a list by one field while keeping each item's original number.
- A min-heap: adding an item, and removing the smallest.
