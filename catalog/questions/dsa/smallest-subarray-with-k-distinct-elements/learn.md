## Pattern

A moving pair of edges over the list, where the right edge grows the part and the left edge trims it while a count of distinct values is kept up to date.

## Key insight

A part that holds exactly k different values can only get shorter by losing its left end. So for each right edge, you only need the shortest valid part that ends there, and every position enters and leaves the counts at most once. That keeps the whole pass linear.

## Questions that lead there

1. Write the brute force out loud. For each start, how far must you scan?
2. Once a part holds exactly k different values, what happens if you remove its first element?
3. When you remove a value, how do you know whether it still counts as distinct?
4. If the part holds too many distinct values, which end should move?
5. Could a shorter valid part end at the same right edge? How would you find it?
6. Why does the whole list get scanned only once?

## Traps

- **The first part that fits.** Ask whether that part can be trimmed from its left end and still hold k values. Let them run `first-window-trap`.
- **Taking the last of equally short parts.** The task asks for the smallest start among ties. Let them run `tie-break-trap`.
- **Forgetting to drop a value whose count reaches zero.** Ask what the distinct count reports after that value leaves. Let them run `negatives`.

## Prerequisites

- Arrays and indexing from both ends.
- Hash maps for counting occurrences.
- Reasoning about why a shrinking step never misses a valid answer.
