## Pattern

Work out one number for every item with hash set lookups, then sort by that number and a tie rule.

## Key insight

Each word is worth its points on its own, so a report is a sum of lookups. The ranking is one sort on two keys: score from high to low, then id from low to high.

## Questions that lead there

1. Show `question`. What is the score of the first report, and which of its words mattered?
2. Do you need any other report to score this one?
3. For one word, what are the three things that can happen to the total?
4. The lists can hold 20,000 words between them. How do you find out quickly whether a word is in one?
5. Show `score-words`, then step through it. Why does smartly earn nothing? What happens when smart comes up twice?
6. What if you searched the whole report for each listed word, without cutting it first? Show `anywhere-in-text`, then step through it.
7. All the scores are known. Is that enough to put the students in order?
8. Scores go from high to low and ids from low to high. How can one sort do both?
9. Show `rank`, then step through it. Why is student 25 in the answer and student 31 not?

## Traps

- **Finding a word inside a longer word.** Ask: "Is smart a whole word of this report?" Let them run `substring-trap`.
- **Counting a repeated word once.** Ask: "The same good word appears twice. How many points is that?" Let them run `tie-at-cut`.
- **Sorting everything in reverse.** The scores come out right, but the higher id wins each tie. Let them run `equal-scores-by-id`.
- **Leaving ties in the order the reports came.** Ask: "Who goes first when two students are level?" Let them run `example-3`.

## Prerequisites

- Splitting a line of text into words.
- Hash sets for "is it in here?", and a map from an id to a number.
- Sorting with a rule of your own.
