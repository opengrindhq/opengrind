## Pattern

Running counts: keep a small summary of everything seen so far, and update it with each new item.

## Key insight

A new sheet adds at most one choice per question, so the counts can be kept up to date without reading old sheets. The option it picks is also the newest, so it wins any tie it is part of.

## Questions that lead there

1. Show `question`. What do we need to know to score the second sheet?
2. How would you score a sheet with no cleverness at all? How many answers does that read for 2,000 sheets?
3. When one sheet arrives, how much can change for a single question?
4. So what would you store for one question, to avoid reading old sheets again?
5. Show `one-question`, and step to the second sheet. Two options are level. Which one is correct, and what did we have to remember to know that?
6. Step to the end. What do the first choice, the lead, the loss and the last tie each do to the score?
7. The fourth sheet skips the question. What changes?
8. Now show `every-question`, then step through it. Why do we add the sheet before we score it?
9. Show `smaller-wins`. Which sheet does it get wrong, and why does it get the last one right?
10. Can an option that was not just picked ever become the correct answer?

## Traps

- **Giving a tie to the smaller option.** Ask: "Which of the two was chosen more recently?" Let them run `tie-chain`.
- **Scoring the sheet before adding it.** Ask what the very first sheet would score. Let them run `single-sheet`.
- **Counting a skip as a choice.** If two people skip and one picks 3, what is the correct answer? Let them run `lone-skip`.
- **Scoring every sheet against the final correct answers.** Ask whether a later sheet may change an earlier score. Let them run `recency-flip`.
- **Counting again from the first sheet each time.** The answers are right, but it reads about 200 million of them. Let them run `random-grid`: Python runs out of time. A faster language may pass, so also ask how often the first sheet is read.

## Prerequisites

- Counting with an array.
- Reading a grid row by row.
- Comparing by one value first, then by a second value to settle a tie.
