## Pattern

Graph search, with a value carried along the way. Names are points, and each equation is an arrow in both directions.

## Key insight

`a / b × b / d = a / d`, because `b` cancels. So a chain of equations between two names gives their ratio, and every equation can be used both ways. Walk from the first name, multiplying as you go: at each name you hold the first name divided by that one.

## Questions that lead there

1. Show `question`. Which equation gives `a / d`? If none does, which ones could help?
2. You know `a / b` and `b / c`. How do you get `a / c`, and what happens to `b`?
3. Draw each equation as an arrow that carries its value. Show `one-way`, then step through it. Where does the second query get stuck?
4. `d / b` is 5. What is `b / d`? So what else does each equation tell you?
5. Show `both-ways`, then step through it. Which new arrow fixes the stuck walk?
6. You stand at the first name. What value do you start with, and why?
7. Show `carry`, then step through it. When `c` leads back to `b`, what value does it bring? Why can you skip it?
8. What does it mean when no name is left waiting and you never met the goal?
9. How do you know that a name is in no equation, and when do you check?

## Traps

- **Using each equation one way only.** Ask: "If `p / q` is 0.5, what is `q / p`?" Let them run `reverse-query-trap`.
- **Answering 1.0 for any name over itself.** Ask: "Does any equation mention this name?" Let them run `unknown-self-trap`.
- **Looking only for one equation that names both.** Ask what to do when no equation has both names. Let them run `two-hop-chain`.
- **Sharing the seen names between queries.** Ask: "What does the second query find already seen?" Let them run `example-1`.

## Prerequisites

- A graph stored as lists of links, and a search that visits each name once.
- Multiplying fractions, and turning one over.
