You are given a list of passwords and a list of common words. Label each password `weak` or `strong`.

A password is weak when at least one of these is true:

- it has fewer than 6 characters
- all of its characters are digits
- all of its characters are lowercase letters
- all of its characters are uppercase letters
- a common word appears anywhere inside it, or is the whole password

Case matters when a common word is matched: `admin` does not appear in `ADMIN42xY`.

A password with none of these is strong. Return the labels in the order of the passwords.

<figure data-figure="question"></figure>

A password can be empty, and the list of common words can be empty. Passwords may repeat.

## Constraints

- `1 <= passwords.length <= 10^4`
- `0 <= passwords[i].length <= 30`
- `0 <= common_words.length <= 100`
- `1 <= common_words[i].length <= 10`
- Passwords and common words contain only letters and digits.
