## Pattern

Check that a supply covers a demand, where each item in the supply can be used once. Keep how many of each item are left.

## Key insight

Each letter of the note needs a magazine letter of its own. Which copy it takes doesn't matter, only how many are left. So count the magazine's letters, take one off for each note letter, and stop when a letter is needed and its count is zero.

## Questions that lead there

1. Show `question`. How would you check one letter of the note against the magazine?
2. Once a magazine letter is used, what has to happen to it?
3. Show `remove`, then step through it. What does the second l of the note find, and why?
4. In that picture, how much of the pile can one letter make you look at? What does that cost for two long strings?
5. Does it matter which l you take? So what do you really need to know about each letter?
6. Show `counts`, then step through it. What does a count say while the note is being read? What does zero mean?
7. When a count is zero, why is it safe to stop without reading the rest of the note?
8. Show `covered`, then step through it. When can you say true? Do the letters left over matter?
9. Would it be enough to ask whether each letter appears in the magazine? Show `only-exists`, then step through it. What did the check forget?
10. How many different letters can there be? What does that mean for the space you need?

## Traps

- **Checking only that a letter exists.** Ask: "How many times may one magazine letter be used?" Let them run `repeat-needs-count`.
- **Comparing lengths.** Ask: "Does the magazine have the right letters, or only enough of them?" Let them run `length-trap`.
- **Answering true before the whole note is checked.** Ask: "What if only the last letter of the note is missing?" Let them run `note-longer`.
- **Rejecting the last copy.** Taking one off and then failing at zero refuses a letter that was there to take. Ask what a count of one allows. Let them run `one-letter-yes`.

## Prerequisites

- Strings, and reading them letter by letter.
- A map or a list used as a count for each letter.
