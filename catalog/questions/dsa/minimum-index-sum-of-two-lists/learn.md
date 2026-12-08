## Pattern

Remember where each item sits in one list, then look up each item of the other list.

## Key insight

Looking up a string's position is the slow part if you search for it each time. Store the positions once, and each lookup becomes a single step. The index sum is then known for every common string as you walk the second list, and only the strings that tie for the least sum need to be kept.

## Questions that lead there

1. How many comparisons does checking every pair take, if each list has 1,000 strings?
2. What do you need to know about a string in the second list to find its sum?
3. Could you answer "where is this string in the first list?" without searching the list again?
4. As you walk the second list, when do you keep a string, and when do you throw the current answer away?
5. What happens when two common strings give the same least sum?

## Traps

- **Keeping only the first of several ties.** Ask: "If two strings have the same least sum, should both be in the answer?" Let them run `three-way-tie`.
- **Matching across capital letters.** Ask whether "Tea" and "tea" are the same string here. Let them run `case-trap`.

## Prerequisites

- Lookup by key in a hash table or dictionary.
- Walking two lists with indexes.
