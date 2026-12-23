## Pattern

Totals from two sides of one table, put back beside every item, including items with nothing on one side or on both. The running example is four wallets and three transfers: Amir sends twice and receives once, Bea only receives, Cleo only sends, and Drew has no transfers.

## Key insight

One transfer belongs to two wallets. Total what each wallet sent and what it received as two separate results, so each has at most one row for a wallet. Then start from the wallets and keep them all. A side with no transfers has no total, and it must count as zero before the sum.

## Questions that lead there

1. Which transfers touch Amir, and which touch Drew? How many rows should the answer have? (picture: scheme)
2. Amir has two sent rows and one received row. If both are joined to the wallet, how many rows come out, and what do they add up to? (picture: counted-twice)
3. How could you add up each side so that no amount can repeat? Which column would you group by for the sent side, and which for the received side? (picture: two-totals)
4. Why is Drew in neither total? (picture: two-totals)
5. Put both totals beside the wallets with a plain join. Who is left, and why is Bea gone although Bea received money? (picture: which-join)
6. Which table should decide who appears, and what stands where a wallet has no total? (picture: which-join)
7. What do you get when you take NULL away from Bea's money? What should Bea's missing total count as? (picture: missing-side)
8. Amir ends at exactly zero. Is that below zero? (picture: below-zero)
9. Why should the balance be rounded before it is compared with zero? (picture: below-zero)

## Traps

- **Joining both sides at once.** They join each wallet to its sent rows and to its received rows, and add up in one go. Ask: "Amir sent twice and received once. In how many joined rows does the received amount stand?" Let them run `four-wallets`.
- **Dropping idle wallets.** They join the plain way and lose any wallet with no transfers. Ask: "Dee has no transfers. How many rows does Dee get after that join?" Let them run `idle-wallets`.
- **A missing total left as NULL.** They add a total that does not exist for a one-sided wallet, and the balance goes blank. Ask: "Bo only receives. What is Bo's sent total, and what does taking it away give?" Let them run `one-sided-user`.
- **Flagging exact zero.** They test for zero or less. Ask: "Eli ends at exactly zero. Is that below zero?" Let them run `exact-zero`.
- **Grouping by name.** They group by `holder_name`, so two wallets become one. Ask: "Are the two Sams one wallet or two?" Let them run `repeated-name`.

## Prerequisites

- Adding up amounts for each group with `GROUP BY`.
- Joining tables on a shared id, and what each kind of join does with a row that has no match.
- NULL: adding or subtracting a NULL gives NULL, while `SUM` skips the NULLs in its column.
- Naming a query's result with `WITH`, so a later part can use it.
- Rounding a number to two decimal places.
