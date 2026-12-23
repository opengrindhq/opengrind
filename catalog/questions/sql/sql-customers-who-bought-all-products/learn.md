## Pattern

Finding the groups that hold every member of a set. Here the set is the catalogue, and each group is one patron's purchases.

## Key insight

A count can stand for "has everything" only when it counts different catalogue items. Join the purchases to the catalogue, so outside items go, and count distinct codes, so repeats add nothing. That count can never pass the catalogue's size, so when it equals the size, nothing is missing.

## Questions that lead there

1. Check the four patrons by hand. Who has bought both items, and why does `X9` not help Pia? (picture: meet)
2. Suppose we count each patron's purchases and keep a count equal to the catalogue's size. Who gets in, and who is lost? (picture: count-rows)
3. Omar has two purchases and one item. What should we count instead of rows? (picture: count-kinds)
4. Now Omar is out, but Pia is still in and Nia is still lost. Which code causes both mistakes? (picture: count-kinds)
5. How can the query tell that `X9` is not sold any more? Which table knows? (picture: catalogue-join)
6. After that join, how many rows does Nia have, and how many different items? (picture: count-items)
7. Can a patron's count now be higher than the catalogue's size? So what does an equal count prove? (picture: count-items)
8. Two patrons are called Lou, and each bought a different half of the catalogue. What happens if we group by name? (picture: same-name)
9. The catalogue is empty. What does the join leave, and how many groups are there?

## Traps

- **Counting every purchase.** The query compares the number of purchase rows with the catalogue's size, so a repeat stands in for a missing item. Ask: "If a patron buys one item three times, how many items has that patron bought?" Let them run `repeated-purchase`.
- **Counting items outside the catalogue.** The query counts every different code, sold now or not. Ask: "Does an item the cafe no longer sells help a patron finish the catalogue?" Let them run `off-catalogue-item`.
- **Grouping by name.** Patrons who share a name fall into one group. Ask: "Whose purchases are in the group for the name Lou?" Let them run `shared-name`.
- **Keeping everyone when the catalogue is empty.** A query that looks for a missing item finds none, so it keeps every patron. Ask: "With no items to miss, who does your query return, and what does the statement say?" Let them run `empty-catalogue`.

## Prerequisites

- Matching rows of two tables on a shared column, and what a join does with a row that has no match.
- Grouping rows and counting within each group.
- The difference between counting rows and counting different values.
- Filtering groups with HAVING, after they are counted.
