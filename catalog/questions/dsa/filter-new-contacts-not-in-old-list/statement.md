Two lists of contacts are given as parallel lists. Contact `i` of the old list has name `old_names[i]` and phone number `old_phones[i]`. The new list works the same way with `new_names` and `new_phones`.

Return the positions, starting from 0 and in increasing order, of the new contacts that match no old contact. A new contact matches an old contact when their names are equal, or their phone numbers are equal, or both. Every new contact that matches is left out.

Names and phone numbers are compared as exact text: case matters, and `0123` is not the same as `123`.

## Constraints

- `0 <= old_names.length <= 10^5`, and `old_phones` has the same length.
- `0 <= new_names.length <= 10^5`, and `new_phones` has the same length.
- Each name is 1 to 20 letters or digits. Each phone number is 1 to 20 digits.
