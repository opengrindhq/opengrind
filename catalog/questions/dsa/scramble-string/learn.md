## Pattern

Recursion on pairs of pieces, one from each string, with each pair's answer stored.

## Key insight

One cut of the first string fixes where its two pieces must sit in the second: front and end if kept in order, the other way round if swapped. Each piece and its place are the same question on shorter strings. The same pair comes back through other cuts, so store its answer.

## Questions that lead there

1. Show `question`. What can one cut and one swap do to the first string?
2. If the two strings hold different letters, what is the answer? If they hold the same letters, are we done?
3. After the first cut, can a letter ever leave its piece? So what shape does each piece have in the second string?
4. Which places can the first piece fill, if the pieces keep their order? If they swap?
5. Show `every-way`, then step through it. What does each crossed-out cell rule out? Why are six failures enough to say false?
6. What if a piece and its place hold the same letters, but in another order?
7. Show `walk`, then step through it. Which pair needs cuts of its own? Which two cells are read without any new work?
8. Why is it safe to read a stored answer, however we got to that pair?
9. Which three numbers name a pair? How many pairs can there be for 30 letters?

## Traps

- **Comparing only the letters.** Ask: "Same letters. Can any first cut lead there?" Let them run `anagram-trap`.
- **Trying only the kept order.** Ask where the first half went. Let them run `rotate-two`.
- **Starting the swapped piece at the cut.** When the pieces swap, the first one starts after the other piece, so its start depends on the length of what is left. Let them run `reversed-three`.
- **Storing answers without the length.** Two pairs can start at the same places and have different answers. Let them run `example-4`.

## Prerequisites

- Recursion on pieces of a string.
- Storing answers so that each is worked out once.
