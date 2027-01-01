## Pattern

Parsing by a fixed shape: check that the whole text fits, then read the one word that can change.

## Key insight

A valid entry is the same five parts in the same order, with only whitespace around them. So an entry is settled by whether all of it fits that shape, not by which words it holds.

## Questions that lead there

1. Show `question`. Which entries are successful, which failed, and why is the last one invalid?
2. What is the quickest check you can think of? Show `word-anywhere`, then step through it.
3. What did that check never look at?
4. Write down a valid entry with no whitespace. What are its parts, and which of them can change?
5. Where may whitespace go?
6. How would you check those parts by hand? Show `read-parts`, then step through the first entry.
7. We had already read a good status word there. Why couldn't we count it yet?
8. Step through the second entry. What has to be true after the closing brace?
9. The shape never changes. How could you write it once and let a library check it? Show `whole-entry`, then step through it.
10. Why must the pattern cover the whole entry, and not just a piece of it?

## Traps

- **Looking for the word anywhere.** Ask what else the entry could say. Let them run `failed-word-in-note`.
- **Comparing with one exact text.** Ask where JSON allows whitespace. Let them run `json-whitespace`.
- **Reading the status and ignoring other members.** Ask what "only member" means. Let them run `example-2`.
- **Ignoring upper and lower case.** Let them run `case-differs`.

## Prerequisites

- Looping over a list and keeping counts.
- What a JSON object looks like: braces, a quoted key, a colon and a value.
- Basic text patterns help, but the lesson can build the pattern part by part.
