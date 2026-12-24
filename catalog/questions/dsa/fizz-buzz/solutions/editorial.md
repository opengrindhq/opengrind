## Build each label from parts

Each rule is easy on its own. The hard numbers are multiples of both 3 and 5, such as 15, because both words want them at once.

One way out is to stop choosing between the rules. The two words don't compete: a multiple of 3 earns `Fizz`, a multiple of 5 earns `Buzz`, and a number can earn both. So ask the two questions separately and join whatever words come back.

To ask whether `i` is a multiple of 3, divide and look at what is left over. That is the remainder, written `i % 3`. It is 0 exactly when `i` is a multiple of 3.

For each number, start with an empty label. Add `Fizz` if `i % 3` is 0, then add `Buzz` if `i % 5` is 0. If the label is still empty, the entry is the number itself, as text.

The picture below runs this up to 15, the first number that earns both words. Watch the tinted zeros: every third box in one column, every fifth in the other. They first meet in the row of 15.

<figure data-figure="join-words"></figure>

It is correct because each word depends on one check only, and neither check can hide the other. `Fizz` is always added first, so the joined word is always `FizzBuzz`.

The second check must be a separate `if`, not an `else if`. With `else if`, 15 stops after `Fizz` and never earns `Buzz`. The test `fifteen-trap` catches it.

Each number takes two divisions and at most two short joins, so the time is O(n). The list of `n` entries takes O(n) space. Beyond it, only one short label is kept at a time.

## Check the cases in order

The rules can also be written as one chain: ask a question, and stop at the first yes. Then each number gets exactly one of four entries, and the code reads like the statement.

Now the order matters. A multiple of both 3 and 5 is a multiple of 15, and it would also say yes to "a multiple of 3?". The first yes wins, so ask about 15 before the other two.

After that, nothing is ambiguous. A number that reaches the question about 3 is not a multiple of 15. If it says yes there, it can't be a multiple of 5 as well, so `Fizz` alone is right. The same holds for `Buzz`. A number that says no three times keeps its own digits.

The picture below runs the chain on the same numbers. Each number meets the questions from left to right until one says yes. Notice which question stops 15.

<figure data-figure="first-yes"></figure>

Asking about 3 first is the classic slip. Everything up to 14 still comes out right, so a small example won't show it. Run `fifteen-trap`: its last entry comes out as `Fizz`, and it should be `FizzBuzz`.

Two smaller slips are worth a look. Counting from 0 gives an extra first entry, or shifts every entry by one. And a plain number must go in as text, `"7"` and not `7`.

There are at most three checks per number, so the time is O(n). The answer takes O(n) space, and nothing else grows with `n`.

Both approaches cost the same. The chain is the easiest to read with two words. If a third word were added, for multiples of 7, the chain would need a question for every combination. Joining the words would need only one more `if`.
