## Pattern

Reading nested objects with a stack. Each open object keeps its own path prefix, and a leaf is written as soon as it is read.

## Key insight

A leaf's path is the path of the object it sits in, plus its own key. So each open object needs only its prefix, and the object that opened last closes first.

## Questions that lead there

1. Show `question`. Which keys make up the path of the 1, and where in the text did you read them?
2. How would you flatten it with no cleverness at all, one level at a time? Show `open-levels`, then step through it.
3. In that run, d was finished from the start. How many times was it copied? What if the objects went a thousand deep?
4. Now read the text once, left to right. When you reach a value, what do you need besides the value and its key?
5. When could you have written that path down? What does an opening brace add to it?
6. Several objects can be open at once. Which one closes first?
7. So what keeps the right prefix at hand? Show `one-scan`, then step through it.
8. After b's empty object closes, which prefix is on top, and what does c get?
9. You read a quoted text. How do you know if it is a key or a value?
10. Where does a number end in the text?

## Traps

- **Not taking the prefix off.** Ask: "The object has closed. What is the path of the next key?" Let them run `step-back-out`.
- **An empty object as a leaf.** Ask: "Does an empty object hold any value that is not an object?" Let them run `empty-mix`.
- **Cutting the text at punctuation.** Ask: "Which characters may a string value hold?" Let them run `punctuation-in-strings`.
- **Reading a number up to the comma.** Ask: "What may sit between a number and the comma after it?" Let them run `whitespace-layout`.
- **Dropping a string's quotes.** Ask: "How do you tell the string 42 from the number 42 in the answer?" Let them run `lookalike-strings`.
- **Recursing a thousand deep.** A recursive walk gives the right answer here, because the tests allow deep calls. Ask: "How many calls are open at the deepest leaf, and what is Python's default limit?"

## Prerequisites

- Stacks: push, pop and look at the top.
- Reading a string one character at a time, with an index.
- What a JSON object looks like: keys, values and objects inside objects.
