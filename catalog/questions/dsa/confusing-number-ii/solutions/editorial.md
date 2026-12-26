## Check every number up to n

Whether a number is confusing depends on all of its digits. The simplest way is to take every number in turn, look at its digits, turn it and compare.

The picture runs this for `n` = 10. Struck out numbers can't be turned. Watch 10: it turns into 01, which is 1, so it counts.

<figure data-figure="every-number"></figure>

It is correct, but `n` can be a billion. That means a billion checks, and most of them only find a digit such as 2 or 7. Each check reads every digit, so the time is O(n log n). The space is O(1).

## Build only the numbers made of turnable digits

A confusing number holds only 0, 1, 6, 8 and 9. We call a number made of those digits **turnable**. So build the turnable numbers and never touch the others.

Start with 1, 6, 8 and 9. Check a number, then put each turnable digit after it. Keep a longer number only if it is at most `n`.

<figure data-figure="build"></figure>

Nothing is missed: remove the last digit of a longer turnable number, and a smaller turnable number is left. So each longer one is built from exactly one other.

Up to a billion, V = 1,953,125 numbers are turnable. That is far fewer than a billion, but we still visit each one. The time is O(V log n). At most four or five numbers wait for each digit of length, so the space is O(log n).

## Count by place value

We don't need to see the turnable numbers to count them. Compare one with `n` from the left. At the first place where they differ, a smaller digit puts it below `n`, whatever comes after. Each later place is then free, with five choices.

So walk the digits of `n`. At each place, count the smaller turnable digits and multiply by the ways to fill the rest. The picture does this for `n` = 69.

<figure data-figure="walk"></figure>

A digit of `n` that can't be turned ends the walk. For `n` = 1234, no turnable number starts with 12. Count the smaller digits at that place, then stop, and don't add `n` itself.

This count is too high. It includes numbers such as 1 and 69, which turn into themselves. How many are there?

Turning sends the first digit to the last place. So the first digit forces the last one, and the middle must turn into itself too. The picture makes all of them with two digits, then with three. Some start with zero, so we call them texts of digits.

<figure data-figure="wrap"></figure>

Only about half of the digits are a free choice, so these numbers are few. Up to a billion there are 2,498. We can list the texts and take each one off the count, if it doesn't start with zero and is at most `n`.

<figure data-figure="take-away"></figure>

### Why it is correct

A turnable number either turns into itself or into a different number. The first count holds both kinds, each number once. The list holds every number of the first kind, so the confusing ones are left.

Taking off only 1 and 8 is a common slip. On `sixty-nine` it gives 12 where the answer is 10, because 11 and 69 are still counted.

Counting up to a limit one digit at a time is called **digit DP**. Numbers that turn into themselves are called **strobogrammatic**.

### Cost

Let `d` be the number of digits in `n`. The walk takes `d` short steps. The list does most of the work: about 5^(d/2) texts of up to `d` digits. That is O(d · 5^(d/2)) time and space. For a billion, it means testing 6,248 texts.
