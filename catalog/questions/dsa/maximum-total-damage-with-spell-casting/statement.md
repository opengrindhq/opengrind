A magician owns a list of spells, and `power[i]` is the damage of spell `i`. Each spell can be cast at most once.

Casting a spell with damage `d` rules out every spell with damage `d - 2`, `d - 1`, `d + 1` or `d + 2`. Spells with equal damage don't rule each other out.

<figure data-figure="question"></figure>

Return the largest total damage the magician can cast.

## Constraints

- `1 <= power.length <= 10^5`
- `1 <= power[i] <= 10^9`
- Damages may repeat, and the list is in no particular order.
