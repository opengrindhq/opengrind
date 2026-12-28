## Pattern

Two totals and two unknown counts: solve two linear equations, then check that the counts are whole and not negative.

## Key insight

The cheese fixes the number of burgers. A jumbo burger is a small one with 2 more tomato slices, so after giving every burger 2, each pair left over makes one jumbo.

## Questions that lead there

1. Show `question`. What do the two recipes have in common, and where do they differ?
2. Now say there are 16 tomato slices and 5 cheese slices. How many burgers will there be? Could there be fewer?
3. So what is still unknown? How would you find it with no cleverness at all?
4. Show `every-split`, then step through it. By how much does the total change each time, and why?
5. How many tries could that take with 10 million cheese slices?
6. The total starts at 10 and has to reach 16. Can you say how many steps that is, without taking them?
7. Show `share-out`, one stage at a time. After every burger has 2 tomato slices, where can the others go?
8. How would you write that as two lines of code?
9. Which numbers of tomato slices can never work for 3 burgers? Take guesses, then show `no-answer`.
10. What does your code return when there are no slices of either kind?

## Traps

- **Making jumbo burgers first.** Ask: "What does the last cheese slice still need?" Show the jumbo-first picture, then let them run `all-small`.
- **Forgetting that the tomato count must be even.** Rounding down hides one wasted slice. Ask them to count the slices their burgers use. Let them run `odd-tomatoes`.
- **No upper limit on the tomatoes.** The small count comes out below zero. Let them run `too-many-tomatoes`.
- **No lower limit on the tomatoes.** The jumbo count comes out below zero. Let them run `too-few-tomatoes`.
- **Returning the counts the wrong way round.** Jumbo comes first. Let them run `all-jumbo`.
- **Treating zero burgers as no answer.** Let them run `nothing-to-use`.

## Prerequisites

- Whole-number division and testing whether a number is even.
- Writing a total as a sum of unknown counts.
