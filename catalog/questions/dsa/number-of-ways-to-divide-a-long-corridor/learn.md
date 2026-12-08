## Pattern

Count the choices at each separate gap, then combine them.

## Key insight

The dividers only matter between two sections. Each such gap is a separate choice of where the divider goes, and the choices don't interact. So the total number of ways is the product of the choices in those gaps. A gap inside a section, or outside the seats, is not a choice.

## Questions that lead there

1. How many divider sets does a brute force try for a corridor of 100,000 cells?
2. When can a split work at all? What does the number of seats tell you?
3. Which two seats sit on either side of a gap where a divider can go?
4. If that gap holds three plants, how many places can a divider take?
5. If two sections touch, with no plant between them, does the count vanish?
6. How do the choices in two different gaps combine?

## Traps

- **Touching sections.** Ask: "How many places does a divider have when the gap holds no plants?" Let them run `touching-sections`.
- **Gaps inside a section.** Ask: "Can a divider sit between the two seats of one section?" Let them run `gap-in-middle-trap`.

## Prerequisites

- Counting with products and sums over independent choices.
- Reducing big numbers modulo a prime as you multiply.
