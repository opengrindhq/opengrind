## Pattern

Counting matching pairs from how many copies each value has, instead of comparing every pair.

## Key insight

Two values make a pair only when they are exactly `k` apart. So every copy of `v` pairs with every copy of `v + k`, and one product counts them all. Looking only above `v` counts each pair once, from its smaller value.

## Questions that lead there

1. Show `question`. Which pairs of positions hold values exactly 3 apart?
2. Show `every-pair`, then step through it. How many cells does one comparison settle?
3. How many comparisons is that for 200 values? And for a million?
4. Take a 5, with `k = 3`. Which larger value could it pair with?
5. Does it matter whether the 8 comes before or after the 5?
6. Two 5s and one 8: how many pairs? What if there were two 8s?
7. So what do you need to know about each value before you start pairing?
8. Show `by-value`, then step through it. Which cells does one product settle?
9. Show `each-from-smaller`, then step through it. The 4 is in two pairs. Why does it look only at the 6?
10. What would the total be if every value also looked `k` below?

## Traps

- **Looking at neighbours only.** Ask: "Do the two values have to sit side by side?" Let them run `neighbours-trap`.
- **Requiring the larger value first.** Ask: "What if the smaller value comes first in the list?" Let them run `smaller-first-trap`.
- **Keeping each value once.** Ask: "If 5 is in the list three times, how many pairs does the 4 make?" Show the picture "Copies thrown away", then let them run `repeated-values-trap`.

## Prerequisites

- Lists and a single pass over them.
- Reading "absolute difference" as the gap between two values, whichever is larger.
- Reading a table (a hash map) by key, and what a lookup costs.
- Basic counting: `a` things of one kind and `b` of another make `a × b` pairs.
