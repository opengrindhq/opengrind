## Pattern

A sliding window of fixed size. It carries a running sum and a count of the copies of each value inside.

## Key insight

Neighboring windows share all but two values. So one move changes the sum by one addition and one subtraction, and changes at most two entries in the counts. The number of entries is the number of different values, as long as an entry goes when its last copy leaves.

## Questions that lead there

1. Show `question`. What does the first window sum to, and how many different values does it hold?
2. Which window has the largest sum? Does it qualify?
3. So which two facts do you need about each window?
4. How would you find both with no cleverness at all? Show `every-window`, then step through it.
5. What do the orange cells say about the work?
6. Go from one window to the next. Which value joins, and which one leaves? What happens to the sum?
7. One 7 leaves, but another 7 is still inside. Is there one different value fewer?
8. So what would you write down for each value, and when should a value stop counting? Show `next-windows`, then step through it.
9. What goes wrong if an entry stays when its count reaches 0? Show `stale-entry`, then step through it.
10. How many times does each value join, and how many times can it leave? What does that make the cost?

## Traps

- **Keeping an entry at 0.** Ask what the number of entries means once a value's last copy has left. Let them run `stale-count-trap`.
- **Dropping the entry when one copy leaves, or keeping only a set.** Ask whether another copy is still inside. Let them run `example-4`.
- **Asking for exactly m different values.** Ask whether three different values are enough when the window needs two. Let them run `more-than-m-trap`.
- **Taking the largest sum without checking m.** Let them run `example-4`, where the window 7, 7, 7 has the largest sum.
- **A 32-bit sum in C++ or Java.** Ask how large a window of 20,000 values can get. Let them run `near-limit-sums`.

## Prerequisites

- Arrays, and positions that start from 0.
- Counting with a hash map, and removing an entry when its count reaches 0.
