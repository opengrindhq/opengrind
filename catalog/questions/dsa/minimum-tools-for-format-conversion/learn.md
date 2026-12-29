## Pattern

Breadth-first search with a queue. Formats are the places, and each tool joins all the formats it lists.

## Key insight

Formats are found in order of tools used, so the first route to a format is the shortest. A tool gives everything it can the first time it is met, so each tool is used once. A note of where each format came from is enough to list the tools.

## Questions that lead there

1. Show `question`. Can one tool convert the source to the target here? How do you know?
2. What would you try first, with no cleverness? Show `first-tool`, then step through it.
3. Where did that walk go wrong? What did it never look at?
4. Which formats can you reach with exactly one tool? From those, which need two?
5. If you find every format one tool away before any format two away, what do you know the first time a format turns up?
6. How do you keep the formats in that order while you work?
7. Show `search`, then step through it. Why is it safe to skip a crossed-out tool?
8. At tool 3, why does `pdf` keep its first note?
9. You know the target was reached. What do you need to have written down to name the tools?
10. Show `trace`, then step through it. Why does the list have to be turned round?

## Traps

- **Taking the first tool that fits.** Ask what other tools list the same format. Let them run `far-trap`, where one tool does what the walk does with three.
- **No way back from a dead end.** Ask what happens when the first tool leads nowhere. Let them run `dead-end-trap`.
- **Going deep first.** Following one route to its end finds a way, not the shortest one. Let them run `cycle-back`.
- **Forgetting to reverse.** The notes give the last tool first. Let them run `long-chain`, and ask whether the first tool in their list takes the source.
- **Sorting the indices.** The answer is in the order the tools are used. Let them run `unsorted-chain`, where tool 1 comes before tool 0.
- **Searching all tools for every format.** The answer stays right, but each format reads the whole list again. Ask what could be worked out once, before the search.

## Prerequisites

- A queue, where the first in is the first out.
- A hash map from a key to a list of values.
- Breadth-first search on a graph.
