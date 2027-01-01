## Remove one bracket at a time

The same letter can sit behind several minus signs. Each one in front of a bracket flips everything inside, so a letter's own sign doesn't tell you whether it is added or subtracted.

By hand, you would remove the brackets. Find one with no bracket inside it. If a minus sign stands in front, flip every sign inside. Otherwise keep the signs. Then write the terms back into the string, and repeat.

One detail is easy to miss. The first term in a bracket often has no written sign, and then its sign is plus. So `(b)` holds `+b`, and `-(b)` becomes `-b`.

The picture below does this to `s1` of the fourth example, `-(a-(b)-a)`.

<figure data-figure="remove"></figure>

With no brackets left, go through the terms. For each letter, add 1 for a plus and subtract 1 for a minus. Do this for both strings, and compare the totals.

It is correct, because removing a bracket this way never changes the value. But every bracket copies the whole string. With `n` characters and up to about `n / 2` brackets, that is O(n²) time. The string itself takes O(n) space.

## Count each letter's net sign

We don't need the rewritten string. We only need the sign that each letter ends up with.

That sign depends on the brackets open around the letter. Each bracket has one sign: 1 if its letters keep their signs, and -1 if they flip. When a bracket opens, multiply the sign around it by the sign in front of it. Two flips cancel, just as -1 × -1 = 1.

When a bracket closes, we need the sign of the bracket around it again. The bracket that opened last closes first, so we keep the signs on a stack. The top is always the bracket we are in.

So a letter's sign is the top of the stack times the sign in front of the letter. Add it to that letter's total. The picture below reads the fourth example. Watch the top of the stack when `(b)` opens and when it closes.

<figure data-figure="signs"></figure>

### Why equal totals are enough

There is no multiplication, so each expression is only a sum of letters, each taken some number of times. If all the totals match, the two sums are the same sum.

If one letter's total differs, the expressions are not equivalent. Set that letter to 1 and every other letter to 0. Each result is then that letter's total, and the two results differ.

A letter with total 0 never changes the result. It must count the same as a letter that isn't there. So drop the zeros before comparing. Without that, `a-a` and `b-b` look different, though both are always 0.

### The slip to avoid

Forgetting the minus in front of a bracket is the common one. Then `a-(b+c)` counts as `a+b+c`, and the code returns `true` for that pair. The answer is `false`.

### Cost

Each character is read once, with constant work. That is O(n) time, where `n` is the length of both strings together. The stack holds one sign for each open bracket, so deep nesting takes O(n) space. The totals hold at most 26 letters.
