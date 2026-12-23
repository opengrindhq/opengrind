## Stack of terms

You can't always apply an operator when you read it. In `2+3*4`, the 3 looks ready to be added. Then the `*` arrives and claims it first.

The picture below shows what goes wrong without that care. It applies every operator from left to right, and returns 20 where the answer is 14.

<figure data-figure="left-to-right"></figure>

So split the string where the `+` and `-` signs are. Each part between them is a term, such as `9*2/4`. The answer is the sum of the terms, once each one keeps the sign in front of it.

A `*` or `/` only ever changes the term it stands in. So keep the terms on a stack, a list where you add and take only at the top:

- **`+` or `-`:** push the next number as a new term, with its sign.
- **`*` or `/`:** take the top term, multiply or divide it by the next number, and put it back.

An operator needs the whole number after it. So the code keeps the operator in hand, and applies it when the next operator arrives or the string ends. It skips spaces.

The picture below runs `14-9*2/4+3`. Watch the 14 at the bottom: once the `-9` is on top of it, nothing changes it again.

<figure data-figure="terms"></figure>

When the string ends, every term is finished. Add up the stack.

### Cost

Each character is read once and each operator does a fixed amount of work, so this is O(n) time. An expression of only `+` and `-` keeps one term for every number. So the stack takes O(n) space.

## One pass with a total and one open term

Look at the stack again. Only the top term can still change. All the terms below it are only waiting to be added up at the end.

So add them up early. Keep two values: `total`, the sum of the finished terms, and `term`, the one still open. A `*` or `/` changes `term`. A `+` or `-` adds `term` to `total`, then the next number starts a new `term` with its sign.

The picture below runs the same string. Watch the total: it changes only when a new term starts.

<figure data-figure="total-and-term"></figure>

### Why it is correct

A term is added only after the `+` or `-` that ends it. Every `*` and `/` that belongs to it has been applied by then, from left to right. No later operator can reach it, so adding it early gives the same sum as adding it at the end.

### Three traps

**The last term.** When the string ends, one term is still open. The answer is `total + term`, not `total`. The code also reads one extra `+` at the end, so that the last number gets applied.

**The fraction.** It is dropped at each `/`, not at the end. In `7/2*2`, the `/` gives 3, so the answer is 6 and not 7.

**A negative term.** In `14-9*2/4+3`, the open term is -18 when the `/` is applied. The exact quotient is -4.5, and rounding toward zero gives -4. Python's `//` rounds down and gives -5. So the Python code divides the size of the term and then puts the sign back. In C++ and Java, `/` on integers already rounds toward zero, and JavaScript uses `Math.trunc`.

### Cost

Each character is read once, so this is O(n) time. The code keeps the total, the open term, one number and one operator, however long the string is. Beyond the string itself, that is O(1) space. The Python, Java and JavaScript code copies the string to add the extra `+`; applying the last operator after the loop avoids that copy.
