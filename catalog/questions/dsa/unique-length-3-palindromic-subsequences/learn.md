## Pattern

Count distinct results by fixing the two ends and asking what can sit between them, with only 26 possible end letters to try.

## Key insight

A palindrome of length three is one end letter with one middle letter. For a given end letter, the widest stretch from its first copy to its last copy holds every possible middle. Only the distinct middle letters in that stretch count, so the work is 26 scans.

## Questions that lead there

1. Write the brute force out loud. How many triples of positions is that for 100,000 letters?
2. Which letters can be the two ends? How many of them are there?
3. For one end letter, which copies can you use? Which two copies give the widest choice of middles?
4. Between those two copies, which letters can be the middle? Does a repeated middle letter make a new palindrome?
5. What do you need to count for each end letter?

## Traps

- **Counting positions.** Ask: "How many different palindromes are there in aaaa?" Let them run `four-letter`.
- **Dropping a repeated end letter.** Ask whether the statement allows the middle to match the ends. Let them run `triple-letter`.
- **Scanning past the last copy.** Ask where the middle letter must sit, compared with the last copy of the end letter. Let them run `ends-after-gap`.

## Prerequisites

- Strings and reading them by position.
- Recording the first and last place each value appears.
- Counting distinct values in a range.
