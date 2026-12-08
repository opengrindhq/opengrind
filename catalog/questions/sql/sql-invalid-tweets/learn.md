## Pattern

Filtering rows by a size measured from one text column, then listing the matching ids in order.

## Key insight

Measure each message in characters, compare that count with 15 strictly, and let a missing message fall out of the comparison by itself. A line of exactly 15 characters stays out.

## Questions that lead there

1. Take line 3 in the example, 'see you soon'. How many characters does it have, and is it too long?
2. Line 2 holds 'good morning everyone'. What single step gives its size, and does your count match it?
3. How does your measure treat an accented letter or an emoji? Would a line of six emoji be long or short?
4. A line has exactly 15 characters. Is that over the limit, or at it?
5. What happens to a line whose message is missing? Can a missing value be compared with 15 and give a true answer?
6. Once every line has a size, how do you keep only the long ones and list them in id order?

## Traps

- **Counting bytes.** They measure stored bytes, so accents and emoji look longer than they are. Ask: "How many characters is one emoji, and how many bytes does it take?" Run `multibyte-counts`.
- **Off-by-one boundary.** They flag lines of exactly 15 characters. Ask: "Is a line of exactly fifteen characters over fifteen?" Run `exact-limit`.
- **Treating missing as long.** They add a test that flags missing messages. Ask: "A missing message has no length. Should it appear in the list?" Run `null-and-empty`.
- **Spaces dropped.** They trim the message before measuring. Ask: "Does a message made only of spaces have characters?" Run `padded-spaces`.

## Prerequisites

- Filtering rows with a WHERE condition.
- Comparing a computed value with a number.
- Sorting a result with ORDER BY.
- Knowing that a missing value is different from an empty text.
