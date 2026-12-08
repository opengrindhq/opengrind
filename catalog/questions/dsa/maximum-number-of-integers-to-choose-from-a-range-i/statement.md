You have a list `banned` of whole numbers, and two whole numbers `n` and `max_sum`. Pick whole numbers that follow these rules:

- Each number you pick is between 1 and `n`, inclusive.
- Each number is picked at most once.
- No number you pick appears in `banned`.
- The numbers you pick add up to no more than `max_sum`.

Return the largest count of numbers you can pick.

## Constraints

- `1 <= banned.length <= 10^4`
- `1 <= banned[i], n <= 10^4`
- `1 <= max_sum <= 10^9`
