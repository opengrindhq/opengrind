Given an array of integers `arr`, find the length of the longest turbulent run.

A run is one or more neighbouring elements. It is turbulent when its steps take turns: every rise is followed by a fall, and every fall by a rise.

- A run may start with a rise or with a fall.
- Two equal neighbours are neither a rise nor a fall, so no turbulent run holds both.
- A single element is a turbulent run of length 1.

<figure data-figure="question"></figure>

Return the length of the longest turbulent run.

## Constraints

- `1 <= arr.length <= 4 * 10^4`
- `0 <= arr[i] <= 10^9`
