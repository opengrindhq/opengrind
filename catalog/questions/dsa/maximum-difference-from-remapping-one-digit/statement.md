You are given a positive integer `num`. In one change, you pick a digit from 0 to 9 and replace every copy of it in `num` with another digit from 0 to 9. You may also replace a digit with itself, which changes nothing.

Make one change to `num` to get the largest result you can. Then, starting again from the original `num`, make one change to get the smallest. The two changes don't have to use the same digit.

Return the largest result minus the smallest. A result may start with zeros: read `0080` as `80`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num <= 10^8`
