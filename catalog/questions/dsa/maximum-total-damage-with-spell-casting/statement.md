A magician owns a list of spells. `power[i]` is the damage of spell `i`. Several spells can have the same damage, and each spell can be cast once.

If the magician casts a spell with damage `d`, no spell with damage `d - 2`, `d - 1`, `d + 1` or `d + 2` can be cast as well. Spells that share the same damage `d` do not rule each other out.

Return the largest total damage the magician can cast.

## Constraints

- `1 <= power.length <= 10^5`
- `1 <= power[i] <= 10^9`
