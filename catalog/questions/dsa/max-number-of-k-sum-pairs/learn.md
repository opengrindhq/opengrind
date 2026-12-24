## Pattern

Count the copies of each value, then pair each count with its partner's count.

## Key insight

A value `x` can only go with `k - x`. So the pairs between the two depend only on how many copies each has, never on where they stand: the smaller count runs out first.

## Questions that lead there

1. Show `question`. Pick one number. Which value does it need?
2. How would you do it by hand, one pair at a time? Show `search-again`, then step through it.
3. Which number was searched for more than once? What did the later searches learn?
4. Does it matter which 3 goes with the 7?
5. Suppose the list is sorted, and you add its two ends. The sum is too small. What do you know about the smaller number? Show `close-in`, then step through it.
6. Does the walk care where a number stood in the first list? What is the least you need to know about each value?
7. With two 3s and one 7, how many pairs? Which side decides?
8. With three 5s and `k = 10`, how many pairs? How many copies does each one take?
9. Both 3 and 7 get a turn. How do you count their pairs only once? Show `partner-counts`, then step through it.

## Traps

- **Keeping only which values are waiting.** Ask: "If three 1s come before any 5, what does a set remember?" Let them run `repeats-trap`.
- **Counting every copy of half of k as a pair.** Ask how many copies one operation uses. Let them run `equal-halves-trap`.
- **Counting a pair at both of its values.** Ask whose turn already counted it. Let them run `increasing`.
- **After a match, moving only one end of the sorted list.** Ask whether a used number can be used again. Let them run `equal-halves-trap`.

## Prerequisites

- Counting how often each value appears, with a hash map.
- Integer division, which rounds down.
