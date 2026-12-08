## Pattern

Keep the positions that must not change, and refill only the positions of one kind, in a fixed order.

## Key insight

Only ten letters count as vowels, so the order you need is known in advance. Count each vowel, then write them back in code order into the vowel positions. The consonants never need to be touched.

## Questions that lead there

1. Which positions can change in the output?
2. What order must the vowels end up in?
3. Is 'A' or 'a' first in character codes? What about 'E' and 'a'?
4. How many distinct vowels are there? Does that help you avoid a general sort?
5. After you know how many of each vowel there are, how do you write them into the right positions?

## Traps

- **Ignoring case.** Ask which code comes first: 'A' or 'a'. Let them run `case-trap`.
- **Only lowercase vowels.** Ask whether an uppercase vowel is still a vowel. Let them run `uppercase-trap`.
- **Mixed case in one run.** Ask what the result should be when both cases appear in the same run of vowels. Let them run `mixed-case-run`.

## Prerequisites

- Strings and their character codes.
- Counting occurrences with an array or a map.
- Writing into a string one position at a time.
