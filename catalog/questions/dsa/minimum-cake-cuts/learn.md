## Pattern

Count what comes for free. Start from one cut for each person, then find how many people need none. That count is a greatest common divisor.

## Key insight

Hand the cakes out in order. A share that ends exactly at a cake's edge needs no cut, and it closes a group that used up whole cakes. So the answer is the people minus the groups, and the most groups is the largest number that divides both counts.

## Questions that lead there

1. Show `question`. How much cake does each person get?
2. Measure each cake as 6 slices. How many slices are there in all, and how many for each person?
3. Hand the slices out in order. Show `hand-out`, then step through it. When does a share need a cut?
4. Why does the third person need no cut? What does the fourth person start with?
5. How many people need no cut, and what does each of them close?
6. How long would this take for a billion people?
7. Could a different plan use fewer cuts? Show `linked`, one group at a time. How many lines does it take to join five things?
8. The two cakes were two pieces before we cut. So how many cuts does that group need?
9. Do more groups mean more cuts or fewer? Why can't a group here have only two people?
10. What must the number of groups divide?
11. Show `shrink`, then step through it. What does the first step do, and which cells become the next b?
12. Why does the smaller pair have the same answer?

## Traps

- **One cut for each person after the first.** Ask whether anyone could take a whole cake. Let them run `two-each`: it returns 1, not 0.
- **Subtracting from the cakes.** Ask who needs the cuts, the cakes or the people. Taking the cakes minus the groups on `example-1` returns 2, not 4.
- **Cutting every cake into equal slices.** Ask whether two slices next to each other can stay together. Cutting each of the 4 cakes into thirds on `example-1` takes 8 cuts, not 4.
- **Answering 0 when there are more cakes than people.** Ask what happens to the cakes left after everyone has a whole one. On `example-2` the answer is 1, not 0.

## Prerequisites

- The remainder of a division.
- What it means for one number to divide another.
