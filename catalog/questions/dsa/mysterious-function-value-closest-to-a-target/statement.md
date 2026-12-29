You get an array `arr` of positive integers and an integer `target`. A **range** is one or more positions next to each other in `arr`. Its result is the bitwise AND of all the values in it. The result of a single position is just its value.

Find the range whose result is closest to `target`. Return the absolute difference between that result and `target`.

The picture shows the fourth example in binary. The 14 and the 12 give 12, which is 5 away from the target of 7. The 12 and the 11 give 8, which is only 1 away. No range comes closer, so the answer is 1.

<figure data-figure="question"></figure>

The result may be above or below `target`, and values in `arr` may repeat.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^6`
- `0 <= target <= 10^7`
