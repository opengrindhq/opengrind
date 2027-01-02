You have `n` chocolates in a row, numbered from 0 to `n - 1`. Buying the chocolate at position `i` costs `nums[i]`.

There are `n` kinds of chocolate, numbered from 0 to `n - 1`. At the start, the chocolate at position `i` is of kind `i`. A shift costs `x`, and one shift moves every chocolate up by one kind: a chocolate of kind `t` becomes a chocolate of kind `(t + 1) mod n`.

You need at least one chocolate of every kind. You may shift as often as you like, and you may buy from the row whenever you like. Buying the chocolate at position `i` always costs `nums[i]`, whatever kind it has at that moment. The same position can therefore be bought more than once, at different times when it holds different kinds.

Return the least total cost of purchases and shifts that gets you one chocolate of every kind.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^9`
- `1 <= x <= 10^9`
