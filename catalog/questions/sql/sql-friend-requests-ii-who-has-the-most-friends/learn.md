## Pattern

Counting how often a name appears when it can sit in either of two columns, then keeping every name with the largest count: stack the columns into one list, group and count it, and compare each count with the largest.

## Key insight

A swap counts for both of its members, so neither column alone holds a member's whole count. Put the names from both columns into one list and keep every repeat, because each repeat is another swap. Then keep every member whose count equals the largest, so nobody in a tie is lost.

## Questions that lead there

1. Here are four swaps between Ida, Jon and Lea. How many is each of them in, and who should the answer hold? (picture: meet)
2. If you group by the sender column and count, what does Ida get? And what does Jon get? (picture: one-side)
3. Which member does that query return who should not be there, and why? (picture: one-side)
4. We want to count names, but they sit in two columns. What shape would make them easy to count, and how many rows would it have? (picture: stack)
5. How can you read the table twice and get one list, with nothing removed? (picture: stack)
6. In that list, what does one row stand for? How do you get from the list to one count for each member? (picture: count-names)
7. Ida and Jon swapped twice. If the list kept each different name only once, what would every count be? (picture: drop-repeats)
8. You sort the counts and take the first row. Who is lost, and why? (picture: one-row)
9. What one number could you compare every member's count with, and where does it come from? (picture: largest)
10. Suppose you gave each count a place instead. What place should two equal counts get? (picture: places)

## Traps

- **Counting one column only.** The query groups by the sender, so a member who only receives has no row, and others have too few swaps. Ask: "Where does Yui's name sit in each row, and does your count see it?" Let them run `receiver-only-top`.
- **Stacking the names so that repeats vanish.** The two columns are joined into one list that keeps each different name once, so every count is one. Ask: "How many swaps is Pim in, and does your list hold the name that many times?" Let them run `repeated-pair`.
- **Keeping only the top row.** The counts are sorted and one row is taken, so the other members in a tie are lost. Ask: "What if two members have the same count? Does your query return both?" Let them run `tie`.

## Prerequisites

- Grouping rows and counting each group with `GROUP BY` and `COUNT(*)`.
- Putting the rows of one `SELECT` under the rows of another.
- Naming a result with `WITH`, so that a later step can read it.
- Finding the largest value in a column, and comparing each row with it.
