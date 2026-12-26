## Pattern

Simulate long multiplication on two lists of digits. Add every product into the column of its place, then carry once from the right.

## Key insight

A digit's place is the number of nodes after it. A product goes in the place you get by adding the places of its two digits. So the products can be added in any order, and the carrying can wait until every one is in.

## Questions that lead there

1. Show `question`. What number does each list stand for?
2. If your language had whole numbers of any size, what would you do? Show `read-number`, then step through it.
3. Why is the number so far multiplied by ten when one more node is read?
4. A list can hold 100 digits. What happens in a 64-bit integer? What is the biggest product of two single digits?
5. In 123, how many nodes come after the 1? What does that say the 1 counts?
6. The 1 is in place 2 and the 4 of 45 is in place 1. Which place does their product go in, and why?
7. Show `pairs` and step through it. Why is it fine to add two products that meet in place 2?
8. The columns hold 4, 13, 22 and 15. Is the value right? What stops you from making nodes now?
9. Which column do you carry from first, and why? Show `carry`, then step through it.
10. The digits come out last one first. How do you build the list without reversing it? Show `build`.
11. How many columns are always enough? Show `too-short`, and ask what was lost.
12. Which zero must stay? Show `no-digit-left`, and ask where `top` should stop.

## Traps

- **Too few columns.** Ask how many digits 999 times 999 has. Let them run `all-nines-square`.
- **Leaving out every zero.** Ask what is left when the product is 0. Let them run `zero-product-long`.
- **Keeping the leading zeros.** Ask which columns 0042 times 010 fills, and which should get a node. Let them run `leading-zeros-input`.

## Prerequisites

- Walking a linked list, and putting a new node in front of its head.
- Place value: ones, tens, hundreds.
- Long multiplication on paper.
