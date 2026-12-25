## Pattern

Lift out the items that may move, put them in order, and refill only their positions. When there are few possible values, count them and skip the sort. That is counting sort.

## Key insight

There are only ten vowels, and their code order is known before you read the string. The only thing missing is how many there are of each. So one pass of counting replaces the sort, and a second pass fills the vowel positions.

## Questions that lead there

1. Show `question`. Which positions can change, and which can't?
2. Why does O come before e here, when the alphabet says otherwise?
3. If you took the vowels out and sorted them, where would each one go? Show `refill`, then step through it.
4. Compare the two rows at the top. What changed when the vowels were sorted, and what stayed?
5. How many different vowels are there? What do you know about their order before you read the string?
6. So what is the one thing you still have to find out from the string? Show `count`, then step through it.
7. How do you get the vowels in code order from the counts? Show `write` at its start.
8. What gets written at a consonant, and what at a vowel position? Step through `write`.
9. Why does the line of vowels run out exactly at the last vowel position?
10. What are the time and space costs of each way?

## Traps

- **Sorting without regard to case.** Ask which has the smaller code, a or A. Let them run `case-trap`.
- **Counting only lowercase vowels.** Ask whether an uppercase vowel is still a vowel. Let them run `uppercase-trap`.
- **Listing the vowels as in the alphabet.** Ask whether E or a comes first by character code. Let them run `mixed-vowels`.
- **Writing each vowel once.** Ask how many vowel positions there are when one vowel appears twice. Let them run `vowels-at-ends`.

## Prerequisites

- Strings, and the character code of a letter.
- Counting letters with a hash map or an array.
- Building a new string one letter at a time.
