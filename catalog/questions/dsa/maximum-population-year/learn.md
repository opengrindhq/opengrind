## Pattern

A difference array: record each change in the year it happens, then add the changes up in order.

## Key insight

The population changes only in a birth year or a death year. Write down those changes once, and a running total gives the population of every year.

## Questions that lead there

1. Show `question`. How many people are counted in 1977? Who is counted in 1980, and who is not?
2. How would you find the answer with no cleverness at all? Show `count-each`, then step through it.
3. In that run, what did we learn in 1978 that we didn't know in 1977? How many people did we ask to learn it?
4. In which years can the population change?
5. What two numbers would you write down for one person, and in which years? Show `record`, then step through it.
6. Now you have only the changes. How do you get the population of each year? Work it out by hand up to 1981, then show `total` to check.
7. After someone has died, why does the total no longer count them?
8. 1977 and 1981 have the same population. Which one do we keep, and which comparison does that?
9. One person dies in 1990 and another is born in 1990. What is the change for 1990? Show `death-year` to see what goes wrong if the first person is counted there.

## Traps

- **Counting the death year.** Ask: "Is a person counted in the year they die?" Let them run `death-year-trap`.
- **Keeping the latest tie.** Ask which year to keep when the population ties. Let them run `tie-across-decades`.
- **Setting a change where it should be added.** A birth and a death can share a year, so add to its number and never overwrite it. Let them run `death-year-trap`.
- **An array that is too short.** A death in 2050 needs a place as well. Let them run `last-year-of-range`.

## Prerequisites

- Arrays and a single pass over them.
- A running total.
