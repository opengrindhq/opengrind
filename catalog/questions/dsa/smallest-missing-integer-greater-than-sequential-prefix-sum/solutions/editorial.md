## Sum the stretch, then count up past the list

The question hides two small jobs in one sentence: find a sum at the front of the list, then find the first number from there up that the list lacks.

Call the sum of the stretch `T`. The direct way for the second job tries `T`, then `T + 1`, then `T + 2`. For each one, it searches the whole list. With `n` numbers in the list, each search can read all `n`, and up to `n` tries can fail. That is O(n²) time. At 50 numbers it is still fast, but most of the reading is repeated.

A search only answers "is this number in the list?" It never uses where the number sits. A set answers that in one lookup, on average. So we put the values in a set once, and each try costs one lookup.

### Add up the stretch

Start the sum at the first number. Read to the right while each number is one more than the number on its left, and add it. Stop at the first number that breaks this.

The picture below runs it on the test `skip-present-run`, `nums = [3, 4, 5, 12, 13, 14]`. Watch what happens at the 12.

<figure data-figure="stretch"></figure>

The stop matters. A longer run of numbers can come later, but only the stretch at the front counts. The next picture shows a wrong idea that keeps the longest run anywhere, on the test `later-longer-run`.

<figure data-figure="longest-run"></figure>

### Count up from the sum

Now `T` is 12, and `x` starts there. While the set holds `x`, go up by one. The picture below looks up one `x` at each step.

<figure data-figure="count-up"></figure>

### Why it is correct

The answer can't be below `T`, so the count starts at the lowest number allowed. It goes up one at a time and passes a number only when the list holds it. So the first number it doesn't find is the smallest one missing.

- **One step up is not enough.** Going from 12 to 13 and returning 13 is wrong, because 13 is in the list too. The test `skip-present-run` catches this.
- **A stretch of one number.** Then `T` is the first number itself, which is always in the list. So `[5]` gives 6.
- **Repeats end the stretch.** In `[1, 1, 1, 2]`, the second 1 is not one more than the first. `T` is 1, and the answer is 3.
- **`T` may not be in the list.** In the second example, `T` is 34 and the largest number is 10. The count stops at once and returns 34.

### Cost

Adding up the stretch and building the set each read the list at most once. Every step up passes a different value of the set, so there are at most `n` steps. The total is O(n) time on average, and the set takes O(n) space.
