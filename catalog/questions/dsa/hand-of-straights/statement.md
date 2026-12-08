A hand of cards is given as a list of whole numbers, one number per card. Several cards can show the same number.

Split the whole hand into groups. Each group must hold exactly `group_size` cards, and its numbers must be consecutive whole numbers, such as 4, 5 and 6 for a group size of 3. Every card goes into exactly one group.

Return `True` if the hand can be split this way, otherwise `False`.

## Constraints

- `1 <= len(hand) <= 10^4`
- `0 <= hand[i] <= 10^9`
- `1 <= group_size <= len(hand)`
