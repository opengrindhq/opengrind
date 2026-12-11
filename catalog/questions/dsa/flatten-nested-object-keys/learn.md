## Pattern

Walking a nested structure while carrying the path from the top down to where you are. Here the structure is still text, so the walk and the reading happen in one pass.

## Key insight

A leaf's path is the path of the object it sits in, plus its own key. So each open object needs to remember only its own prefix. Objects close in the reverse order they opened, so the prefixes fit on a stack: push on an opening brace, pop on a closing brace, and write the top prefix plus the key at every leaf. Reading the text from left to right gives the entries in the right order for free.

## Questions that lead there

1. Take the first example. Which keys make up the path of `banned`, and where in the text did you read them?
2. When you read a leaf, what do you need besides its key and its value?
3. When an object closes, what should the path go back to? How far back?
4. If several objects are open at once, which one closes first?
5. A recursive walk does this with its calls. How deep can the objects go, and is that safe in every language?
6. What could hold one prefix per open object so the right one is always on top?

## Traps

- **Cutting the text at punctuation.** They split on commas, colons and braces before looking at quotes. Ask: "What may a string value hold?" Let them run `punctuation-in-strings`.
- **An empty object as a leaf.** They write an empty object with a marker, or keep its path. Ask: "Does an empty object have any leaf under it?" Let them run `empty-mix`.
- **A number that runs to the comma.** They read a number or a word up to the next comma or brace and keep the spaces before it. Ask: "Where can spaces appear, and where does a number really end?" Let them run `whitespace-layout`.
- **Forgetting to step back out.** They never drop the inner prefix when an object closes, so a later sibling gets the wrong path. Ask what the path of the leaf after a closing brace is. Let them run `step-back-out`.
- **Recursing a thousand deep.** A recursive walk can hit the call depth limit in some languages. Ask how deep the input may go. Let them run `deep-chain`.

## Prerequisites

- Reading text one character at a time, with an index and a small amount of state.
- Stacks: push, pop and look at the top.
- Recursion on trees, and why its depth can matter.
