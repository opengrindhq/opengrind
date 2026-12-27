## Pattern

Turn each object into a table by key, then walk one table and look each key up in the other.

## Key insight

A key in both objects must be in the first one. So one pass over the first object, with one direct lookup in the second for each key, settles everything.

## Questions that lead there

1. Show `question`. Which keys are in both strings? Which of those have different values?
2. You find `qty` at the front of one string and at the end of the other. What does that say about comparing the strings from left to right?
3. For one key of `a`, how would you find it in `b` with no cleverness at all? How many comparisons is that for 20,000 entries on each side?
4. What would you rather have than a string, so that you can ask for a key directly?
5. Where does one entry end, and where does its key end? Show `read-entries`, then step through the first string.
6. What comes out of `{}` when you cut it at its commas?
7. Now take one key of `a` and ask `b` for it. What are the three things that can happen? Show `line-up`, then step through it.
8. At key `tax`, `b` has nothing to compare with. Why is that key left out?
9. You only walked the keys of `a`. Why is it safe never to ask about `box`?
10. The keys were kept in the order they were found. What is left to do?

## Traps

- **Counting a missing key as different.** Ask: "Is this key in both objects?" Let them run `one-sided-keys`.
- **Treating 0 as missing.** Writing `if other` in Python or JavaScript skips a key whose value in the second object is 0. Let them run `unsorted-output`, where the key zz is lost.
- **Forgetting to sort.** The keys come out in the order the first object lists them. Let them run `unsorted-output`, which then gives zz before m.
- **Losing the minus sign.** Reading only the digits makes -4 and 4 equal. Let them run `example-2`.
- **Splitting an empty object.** `{}` still leaves one empty piece, and in Python reading a number from it crashes. Let them run `example-3`.

## Prerequisites

- Splitting a string and turning text into a number.
- Reading a dictionary or map by key, and what a lookup costs.
- Sorting a list of strings.
