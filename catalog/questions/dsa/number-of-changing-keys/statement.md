You get a 0-indexed string `s` that a user typed. The user switches keys when a letter is typed on a different key from the letter typed just before it. Typing a capital letter and then the small letter of the same letter uses the same key, so that is not a switch. Only a change from one letter to a different letter counts.

Return the number of times the user switched keys.

## Constraints

- `1 <= s.length <= 100`
- `s` consists only of upper case and lower case English letters
