## Pattern

Stretches of consecutive numbers: give each stretch a label of its own, then keep the ones that are long enough. Here a stretch must also hold one value all the way through.

## Key insight

Number the rows of each number of passengers in `head_id` order, and subtract that place from `head_id`. Inside a stretch both go up by one, so the difference stays the same. At a missing `head_id`, or a headcount with another number of passengers, `head_id` goes up by more and the difference changes. So the number of passengers and the difference together name one stretch.

## Questions that lead there

1. Look at the headcounts. Which `head_id` has no row? What are the two things that break the 55s? (picture: headcounts)
2. Write down each stretch and its length. Which number of passengers has three or more in a row? (picture: headcounts)
3. Suppose you group by `passengers` and count the rows. What does 55 get, and why is that wrong? (picture: rows-only)
4. Give each row its place among the rows with the same passengers. From `head_id` 5 to 8, how far does the place go up, and how far does `head_id`? (picture: stretch-number)
5. Subtract the place from `head_id`. When does the result stay the same, and what is it counting? (picture: stretch-number)
6. What if you number the whole table once instead? Which break do you miss? (picture: one-line)
7. How do you get one row for each stretch, with its length? Why is the stretch number alone not enough to group by? (picture: groups)
8. Which stretches do you keep, and how many times does 40 come out? How do you return it once? (picture: answer)
9. Could you find three in a row without a stretch number? What would you put beside each row, and what does a missing `head_id` leave there? (picture: blocks)

## Traps

- **Counting rows for each number of passengers.** They count how many rows carry each number and stop there. Ask: "Does a number that appears three times really make three in a row?" Run `three-with-id-gap`.
- **Looking at the last three rows of the same number.** A window finds three rows but never looks at `head_id`. Ask: "Which `head_id` values are in those three rows?" Run `three-with-id-gap`.
- **Numbering the whole table once.** The rows in between take places too, so the difference doesn't change across them. Ask: "Across the 72s, how far does your place go up, and how far does `head_id`?" Run `two-breaks`.
- **Grouping by the stretch number alone.** Two numbers of passengers can share a stretch number. Ask: "Which rows have stretch number 5, and do they all hold the same passengers?" Run `two-breaks`.
- **Leaving out DISTINCT.** A join on blocks of three matches a longer stretch more than once. Ask: "How many blocks of three does a stretch of four hold?" Run `four-in-a-row`.

## Prerequisites

- Grouping rows with GROUP BY and filtering groups with HAVING.
- Window functions, and what PARTITION BY and ORDER BY do inside OVER.
- Naming a step of a query with WITH.
- Removing repeated rows with DISTINCT.
