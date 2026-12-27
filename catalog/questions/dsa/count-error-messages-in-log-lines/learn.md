## Pattern

Cut each line into its parts, count by one of them, then sort the keys of the counts.

## Key insight

Only the level word decides whether a line counts. It ends at the first colon and space after the timestamp, and everything later is message, even another `ERROR: `.

## Questions that lead there

1. Show `question`. Which of these six lines should count, and how do you know?
2. What if we just search each line for "ERROR: "? Show `error-anywhere`, then step through it. Which line fooled the search?
3. Which part of a line can never hold a space? So where does the level start?
4. Where does the level end? If a line has several colons, which one matters?
5. You have the message of an ERROR line. How do you keep a count for each different message without reading the log again?
6. Show `count`, then step through it. Why is the second line crossed out, when its message mentions an error? Why the fifth?
7. The third line's message has a colon of its own. Why does it stay whole?
8. The counts are right. Are they in the order we must return? Show `order`, then step through it.
9. Why does "Disk full" come before "db: down"?

## Traps

- **Searching the whole line.** Ask: "Which word on this line says what its level is?" Let them run `error-text-in-message`.
- **Cutting at the wrong colon.** A cut at the last colon loses real errors, and keeping only the second piece shortens messages. Ask: "What if the message has a colon too?" Let them run `colon-in-message`.
- **Returning the counts in the order they were first seen.** Ask: "Which message did your code meet first?" Let them run `example-1`.
- **Sorting the finished strings.** The count in front then decides the order. Ask: "What is the first character you compare?" Let them run `example-4`.
- **Tidying the text.** Trimming spaces merges messages that must stay apart. Let them run `exact-spaces`.
- **Accepting any letter case for the level.** Let them run `lowercase-level`.

## Prerequisites

- Finding the first space in a string, and taking the part after it.
- Reading and updating a dictionary or map by key.
- Sorting strings.
