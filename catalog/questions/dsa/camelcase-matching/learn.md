## Pattern

Two pointers moving the same way: one position in the query and one in the pattern, and the one in the pattern moves only on a match.

## Key insight

Every letter of a query came from the pattern or was inserted, and only lowercase letters can be inserted. So take each pattern letter at its first chance, pass over other lowercase letters, and fail at any other capital.

## Questions that lead there

1. Show `question`. Which of these queries can you make from the pattern, and what would you insert?
2. Look at one letter of a query. What are the two places it could have come from?
3. Which of those is possible for a capital letter?
4. Show `which-o`, only the query. The pattern needs one o. Which o would you take?
5. Now show both choices. What does taking the later o cost you? Can waiting ever help?
6. So you read a query letter by letter. What is the least you must remember about the pattern?
7. The letter you read isn't the one needed. When is that fine, and when is the query lost? Show `walk`, then step through it.
8. The query has ended. What must be true for the answer to be yes?
9. The whole pattern is found, but the query has letters left. Can you stop? Show `never-asks`, then step through it.

## Traps

- **Passing over extra capitals.** Ask: "Where did that capital come from?" Let them run `extra-capital`.
- **Failing on every letter that doesn't match.** Ask what an inserted letter looks like in the query. Let them run `single-query`.
- **Forgetting to check the end of the pattern.** Ask what is missing when the query runs out first. Let them run `pattern-too-long`.
- **Comparing only the capitals.** Ask whether the pattern can hold a lowercase letter. Let them run `lowercase-pattern`.
- **Reading past the end of the pattern.** Ask which letter is needed once the whole pattern is found. Let them run `single-query` in Python or Java, which stop with an error there.

## Prerequisites

- Strings and reading a letter by its position.
- Telling a capital letter from a lowercase one in your language.
