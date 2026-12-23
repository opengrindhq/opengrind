You get `letters`, a list of lowercase letters sorted from smallest to largest. Letters can repeat, but the list holds at least two different ones. You also get a lowercase letter `target`, which may or may not be in the list.

<figure data-figure="question"></figure>

Return the smallest letter in `letters` that comes after `target` in the alphabet. A letter equal to `target` does not come after it. If no letter comes after `target`, wrap around and return the first letter in `letters`.

## Constraints

- `2 <= letters.length <= 10^4`
- `letters[i]` is a lowercase English letter.
- `letters` is sorted in non-decreasing order.
- `letters` contains at least two different letters.
- `target` is a lowercase English letter.
