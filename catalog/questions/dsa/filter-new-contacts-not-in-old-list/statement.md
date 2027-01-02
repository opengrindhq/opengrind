You have an old list and a new list of contacts, each given as two parallel lists. Contact `i` of the old list has name `old_names[i]` and phone number `old_phones[i]`. The new list works the same way with `new_names` and `new_phones`.

A new contact matches an old contact when their names are equal, or their phone numbers are equal, or both. Return the positions of the new contacts that match no old contact, in increasing order. Positions start from 0. If every new contact matches, return an empty list.

- Names are compared only with names, and phone numbers only with phone numbers.
- Both are compared as exact text: case matters, and `0123` is not the same as `123`.
- A name or phone number can appear more than once in a list. New contacts are never compared with each other.

<figure data-figure="question"></figure>

## Constraints

- `0 <= old_names.length <= 10^5`, and `old_phones` has the same length.
- `0 <= new_names.length <= 10^5`, and `new_phones` has the same length.
- Each name is 1 to 20 letters or digits. Each phone number is 1 to 20 digits.
