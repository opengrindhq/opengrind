## Pattern

Finding the values that sit on more than one row, when one value can be spelled in several ways and some values are missing.

## Key insight

First decide what makes two rows the same. Here two addresses are the same when they match in lower case, and a missing address is not the same as any other. Drop the missing ones, group the rest by the address in lower case, and keep each group with more than one row. A group gives one row, so each address is listed once.

## Questions that lead there

1. Look at the table (picture: members). Which rows hold the same address, and how many are there?
2. Two members have no address on file. Are their addresses the same, and should they be counted? (picture: with-address)
3. Suppose we group the rows by the address as it is spelled. How many rows are in each group, and what would come back? (picture: as-spelled)
4. What could you do to the text so that the three spellings become equal? How many rows does each group have then? (picture: lower-case)
5. Which group should stay, and why can that test not run before the groups are made? (picture: big-enough)
6. The address is on three rows. How many times will it be in the result, and why? (picture: big-enough)
7. Now leave out the step that dropped the missing addresses. What happens to those rows when we group, and what comes back? (picture: null-group)
8. Another way pairs each member with the others who share the address. How many rows does that give for an address on three rows, and how does it end up listed once? (picture: pairs)

## Traps

- **Matching the raw spelling.** The candidate groups by the address exactly as typed, so spellings that differ in capitals stay apart. Ask: "Are those two spellings the same address for this table?" Let them run `case-variants`.
- **Listing the missing addresses.** The candidate groups every row, so the missing addresses form a group of their own and it is listed. Ask: "Are two missing addresses the same address?" Let them run `two-nulls`.
- **Listing an address once per pair.** The candidate joins the table to itself and lists every match. Ask: "How many times does your join list an address that is on three rows?" Let them run `triple-copy`.
- **Trusting the example alone.** The example has no change of capitals, no address on three rows and only one missing address. Ask: "Which kinds of row does the example leave out?" Let them run `three-spellings`.

## Prerequisites

- Filtering rows with WHERE.
- Grouping rows and counting each group.
- Changing text to lower case.
- NULL: a comparison with it is never true.
