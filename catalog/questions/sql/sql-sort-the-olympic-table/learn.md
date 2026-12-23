## Pattern

Sort by several keys, where each key breaks the ties left by the one before, and the last key can't tie.

## Key insight

The database compares two rows on the first key, and looks at the next key only when they are equal. So the keys go in order of importance: golds, silvers, bronzes, then the name. Each key has its own direction. The name is unique, so ending on it leaves exactly one possible order.

## Questions that lead there

1. Look at the stored rows (picture: medals). Which nations can golds alone not put in order?
2. Sort by golds, most first. Brennick has more silvers than anyone. Why does Brennick still drop down the table? (picture: first-key)
3. Four nations are tied on golds. Which count do we read next, and which nation does it settle? (picture: tie-shrinks)
4. Three nations are still tied. What does the bronze count settle, and who is left? (picture: tie-shrinks)
5. Suppose we go from silvers straight to the name. Which nation ends up in the wrong place? (picture: skipped-bronzes)
6. Arden and Kestra match on every count. With only the counts as keys, in how many orders could they come back? What fixes it? (picture: skipped-name)
7. If we write DESC only once, after bronzes, who comes out on top, and why? (picture: direction)
8. Read down the finished table. For each row, which key put it below the one above? (picture: placed)

## Traps

- **Sorting on golds alone.** The candidate sorts by the first count and stops. Ask: "Solva and Kestra have the same golds. What puts Solva first?" Let them run `every-tie`.
- **Writing DESC once.** The candidate lists the three counts and puts DESC after the last one only. Ask: "Which key does that DESC belong to? Which way do golds run?" Let them run `every-tie`.
- **Leaving out the bronzes.** The candidate goes from silvers to the name. Ask: "Zed and Abe have the same golds and silvers. What should decide before their names do?" Let them run `equal-gold-and-silver`.
- **Leaving out the name.** The candidate sorts by the three counts and stops. Ask: "Two nations have identical counts. Would the query always give them in the same order?" Let them run `all-three-equal`.

## Prerequisites

- Picking columns from one table.
- Sorting a table by one column.
- Comparing names as plain text.
- What a primary key is: a column whose values never repeat.
