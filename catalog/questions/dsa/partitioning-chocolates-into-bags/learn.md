## Pattern

Count by cases on the last item, then fill a table of counts from smaller ones.

## Key insight

The last chocolate is alone in its bag, or it shares one. If it is alone, taking it out leaves one chocolate and one bag fewer. If it shares, taking it out leaves the same number of bags, and it could have been in any of them. So the count for i chocolates and j bags is j times the count straight above it, plus the count above and to the left.

## Questions that lead there

1. Show `question`. Why are the first two rows the same packing? What makes the third one different?
2. If we gave the bags names and tried them all for each chocolate, what would go wrong?
3. Chocolates arrive one at a time. What can the next one do?
4. Show `every-packing`, then step through it. When can a chocolate not join a bag? When can it not open one?
5. How long would that list be for a thousand chocolates? Do we need the packings, or only how many there are?
6. Show `last-chocolate` with the last one alone. What is left when 4 and its bag are gone? Does any row repeat?
7. Now show the packings where 4 shares a bag. Why are all the rows without it the same? How many times does it come up?
8. So what is the sum for i chocolates in j bags?
9. Show `counts`, then step through it. Which box is multiplied, and by what? Why isn't the other one?
10. Why can a crossed-out row go? How many rows does the code need?

## Traps

- **Forgetting the choice of bag.** Adding the two counts as they are gives 3 for four chocolates in two bags. Ask: "How many bags could the last chocolate join?" Let them run `four-two`.
- **Multiplying both cases.** A chocolate that opens a bag has no choice, because empty bags look the same. Multiplying that case by j too gives 2 for two chocolates in two bags, not 1. Let them run `two-chocolates-two-bags`.
- **Starting with no way to pack nothing.** Then every box is zero. No chocolates in no bags is one way. Let them run `example-3`.
- **Updating one row from left to right.** The box on the left has already changed when it is read, so four chocolates in three bags gives 16, not 6. Let them run `example-4`.
- **Never taking the remainder.** Small answers are still right. Let them run `max-two-bags`.

## Prerequisites

- Counting by cases without missing or repeating any.
- Filling a table where each row reads the row above.
- Taking a remainder while adding and multiplying.
