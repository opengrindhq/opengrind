## Pattern

A pair check decided by the nearest value on each side, in one ordered array.

## Key insight

The condition "every value of `arr2` is more than `d` away" is decided by the single nearest value of `arr2`. After sorting `arr2`, the nearest value to `x` is either the first entry not below `x` or the entry just before it, so only two gaps matter.

## Questions that lead there

1. For one value of `arr1`, which value of `arr2` decides whether it counts?
2. If `arr2` were in order, where would you look for that value?
3. How many entries sit either side of the place where `x` belongs?
4. What happens when you forget the entry below that place?

## Traps

- **Treating a gap of exactly d as far enough.** The condition is strict. `distance-exactly-d` fails a version that accepts equality.
- **Looking only at the entry above x.** The nearest value can lie below. `nearest-below` catches it.
- **Stopping at the first far value.** A later entry of arr2 can be closer; `typical-mid` catches a scan that gives up too early.
- **Treating arr1 as a set of distinct values.** Equal values count once each; `duplicates-both-count` needs both 7s counted.

## Prerequisites

- Absolute difference and strict versus non-strict comparison.
- Searching a sorted array by position.
