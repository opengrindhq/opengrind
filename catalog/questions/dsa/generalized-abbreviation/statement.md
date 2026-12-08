A word can be shortened by replacing some of its letters with numbers. You may pick any number of runs in the word. A run is one or more letters in a row. Each picked run is replaced, as a whole, by its length written in digits. Letters that are not picked stay as they are.

Two picked runs must never touch. A letter must stay between them, or their digits would run together into one number.

Return every shortened form of `word`, including `word` itself with nothing replaced. The forms may be returned in any order.

## Constraints

- `1 <= word.length <= 15`
- `word` consists of only lowercase English letters
