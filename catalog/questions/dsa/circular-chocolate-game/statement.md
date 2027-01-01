N stacks of chocolates stand in a circle, numbered 0 to N-1 clockwise. Stack `i` starts with `stacks[i]` chocolates, which may be 0.

A pointer starts at stack 0. Alice moves first, and then the players alternate. On a turn:

- If the stack under the pointer is empty, the player whose turn it is loses at once.
- Otherwise the player takes exactly one chocolate from it, and the pointer moves one stack clockwise. From stack N-1 it goes back to stack 0.

<figure data-figure="question"></figure>

Nobody has any choices, so the starting counts decide the whole game. Return the winner's name, `"Alice"` or `"Bob"`.

## Constraints

- `1 <= stacks.length <= 10^5`
- `0 <= stacks[i] <= 10^4`
