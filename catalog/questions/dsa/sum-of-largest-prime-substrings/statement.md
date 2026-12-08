You are given a string `s` made only of the digits 0 to 9.

Look at every substring of `s`. A substring is a run of neighbouring characters, and a single digit counts too. Read each substring as a whole number, so leading zeros don't change its value. Keep the substrings whose value is prime, counting each distinct value only once.

Add up the three biggest different prime values you kept. If there are fewer than three, add up all of them. If there are none, the answer is 0.

## Constraints

- `1 <= len(s) <= 10`
- `s` contains only the characters `0` to `9`
