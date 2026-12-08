You are given a batch of login strings and a short blacklist of words that people often pick. Mark each string as weak or strong by the rules below.

A string is weak when any of these holds:

- it has fewer than 6 characters
- all of its characters are digits
- all of its characters are lowercase letters
- all of its characters are uppercase letters
- a blacklisted word occurs somewhere inside it, matched exactly so case matters

A string that meets none of these is strong. Give the labels in input order, using the words `weak` and `strong`.

## Constraints

- `1 <= passwords.length <= 10^4`
- `0 <= passwords[i].length <= 30`
- `0 <= common_words.length <= 100`
- `1 <= common_words[i].length <= 10`
- Passwords and common words contain only letters and digits.
