Some number of stacks of chocolates sit in a circle, numbered 0 to N-1 clockwise, where N is the number of stacks. Stack `i` starts with `stacks[i]` chocolates.

A pointer starts at stack 0. Alice moves first, and then the players alternate. On a turn, the player takes exactly one chocolate from the stack under the pointer. After that the pointer moves one stack clockwise, and from stack N-1 it wraps back to stack 0. A player whose turn begins with the pointer on an empty stack loses at once.

Nobody has any choices: the whole game follows from the starting counts. Return the winner's name, Alice or Bob.

## Constraints

- `1 <= stacks.length <= 10^5`
- `0 <= stacks[i] <= 10^4`
