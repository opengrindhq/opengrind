## Running count

Read the expression once, left to right, with a counter that starts at zero. Each opening parenthesis adds one, because a new pair now encloses everything after it. Each closing parenthesis takes one away, because that pair no longer encloses what comes next. Digits and operators change nothing.

At every point the counter equals the number of pairs that are open there. Keep the largest value the counter reaches. That is the answer, because the deepest position is always just after an opening parenthesis.

On the first example, `((4+5)*(6-(7/2)))`, the counter goes 1, 2, then back to 1 after the `)` that closes `4+5`. It rises to 2 at the `(` before `6`, then to 3 at the `(` before `7/2`. That is the largest value, so the answer is 3. The closing parentheses then bring it back down to 0.

Time is O(n), one step per character, and space is O(1), just one counter and the best value so far. At 100 characters even a slower scan of each position would be fast enough, but this one is just as short to write.
