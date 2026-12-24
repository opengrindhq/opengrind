## Pattern

Write down who sits next to whom in a hash map, then walk the chain from one end.

## Key insight

An end of the row has one neighbour and every other value has two. Start at an end and each move is forced: go to the neighbour you didn't just come from.

## Questions that lead there

1. Show `question`. What does one pair tell you, and what does it leave out?
2. How many pairs does a value in the middle of the row appear in? And a value at an end?
3. So how do you find the two ends? Which one does the answer start with?
4. You stand on that end. How do you find the next value using only the pairs? Show `scan`, then step through it.
5. How many pairs might you read in all for 100,000 values?
6. Every search asks the same question. What could you write down once, so you never search again?
7. Why does each pair have to be written in both directions? Show `lists`, then step through it.
8. In the finished table, how do you spot an end?
9. At a value with two neighbours, which one is next? Show `walk`, then step through it.
10. What must the walk remember to make that choice? Show `turn-back`, then step through it.
11. What does the walk do when there are only two values?

## Traps

- **Turning back.** Always taking the first neighbour listed can lead back to the value just left. Ask: "Which of these two did you just come from?" Let them run `mixed-order`.
- **Starting from the wrong end.** Both ends give a row that fits the pairs. Ask: "Which end does the statement want first?" Let them run `listed-reversed`.
- **Starting in the middle.** Starting from the first value of the first pair can miss part of the row. Ask: "Which side of the row does this walk never see?" Let them run `mixed-order`.

## Prerequisites

- Hash maps: storing a list under each key and reading it back.
- Loops that carry two variables along, the current value and the one before it.
