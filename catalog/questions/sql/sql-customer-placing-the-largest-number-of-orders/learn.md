## Pattern

The groups with the largest count, where every group that ties for it must come back: count each group, find the largest count as one number, and keep every group equal to it.

## Key insight

The largest count is a number, not a row. Count each buyer's pickups first, take the largest of those counts, then compare every buyer with it. Taking the first line of a sorted list keeps one buyer and drops the others who tie.

## Questions that lead there

1. Five pickups, three buyers: who picked up most often, and how many names belong in the answer? (picture: meet)
2. Each row is a pickup, but we want a row for each buyer. What do you do with Ana's rows, and what do you keep from them? (picture: count-each)
3. Suppose you sort the counts and keep only the first line. Who is lost, and did they have fewer pickups? (picture: first-line)
4. Could you fix that by keeping two lines? What if three buyers tie? (picture: first-line)
5. What single number would tell you whether a buyer belongs in the answer, and where does it come from? (picture: compare)
6. Test each buyer against that number. Who stays, and who goes? (picture: compare)
7. Eli came three times on one day, and Fay came on two days. Who should win, and what must the count count? (picture: rows-or-days)
8. The table holds one pickup. What is the largest count, and who has it? (picture: one-pickup)
9. Another way is to give each count a place. Which numbering lets two equal counts share first place? (picture: places)

## Traps

- **Keeping only the first line.** They sort the counts and keep one row. Ask: "What if two buyers share the largest count?" Let them run `tie-for-first`. If they then keep two lines, ask how many buyers can tie, and let them run `three-way-tie`.
- **Asking for more than one pickup.** They add a rule the question never gave. Ask: "Who is on top when there is only one pickup?" Let them run `single-pickup`.
- **Counting days, not pickups.** They count distinct dates. Ask: "Do three pickups on one day count as one or three?" Let them run `same-day-pickups`.

## Prerequisites

- Grouping rows and counting the rows in each group.
- Taking the largest value of a column as one number.
- Using the result of one query inside another.
- The difference between counting rows and counting distinct values.
