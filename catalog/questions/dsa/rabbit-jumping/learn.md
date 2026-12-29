## Pattern

A sieve: keep one flag for each carrot, let each factor set the flags of its multiples, then count the flags never set.

## Key insight

Two rabbits can land on the same carrot, so remember which carrots are eaten, not how many each rabbit eats. Setting a flag twice changes nothing.

## Questions that lead there

1. Show `question`. Where does the rabbit with factor 2 land? And the one with factor 3?
2. How would you find out whether one carrot is left, with no cleverness at all? How many questions is that for 3,000 carrots and 3,000 rabbits?
3. How many carrots does one rabbit eat? Do you need to visit any to know?
4. Can you add up those counts for all the rabbits? Show `add-up`, then step through it. Which carrots went wrong?
5. What would you have to remember about a carrot so that a second landing does no harm?
6. Show `landings`, then step to the second rabbit's landing on 6. What happens to the flag?
7. Step to the end. Which carrots did a rabbit jump over, and did they cost any work?
8. Two rabbits have the same factor. What does the second one add? Show `same-factor`, then step through it.
9. Every factor from 1 to `n` is in the list. Roughly how many landings is that in all?

## Traps

- **Adding up the counts.** Ask which carrots both rabbits eat. Let them run `overlap-trap`.
- **Adding back the carrots of each pair.** Taking off `n / (a × b)` for two factors only works when they share no divisor bigger than 1, and three rabbits can share a carrot. Let them run `unsorted-factors`.
- **Stopping before the last carrot.** Ask whether a rabbit can land on carrot n itself. Let them run `factor-equals-n`.
- **Counting flag 0.** Ask which carrot the first flag stands for. Let them run `example-3`.
- **Letting every repeated factor jump again.** The answer is still right. Ask how many landings 3,000 rabbits with factor 1 would make.

## Prerequisites

- Multiples of a number, and rounding a division down.
- A list of flags, one for each position.
- A set, to keep each factor once.
