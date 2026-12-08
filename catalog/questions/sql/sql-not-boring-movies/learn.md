## Pattern

Filtering rows with several plain tests, where one test can be unknown, and then ordering what is left.

## Key insight

Each test must be read exactly as written. Text tests are case-sensitive here, and a test on a missing value is unknown, not yes or no. A filter drops unknown rows, so a missing value must be kept by a test of its own.

## Questions that lead there

1. Look at film 3 in the example. Which of your three rules does it break, and where?
2. Film 7 says 'Not boring at all'. Is that blurb exactly the word boring, and does the film stay?
3. Imagine a blurb that says Boring with a capital B. Should that film stay? Does your test agree?
4. Film 2 has the blurb boring, but its id is even. Which test stops it, and does that test act alone?
5. What does your blurb test say for a film with no blurb at all? Is the answer yes, no, or unknown?
6. Films 1 and 7 both have a rating of 7.0. Which one comes first, and what decides it?
7. Put the three rules together and sort. How many films come back, and in what order?

## Traps

- **Forgetting the odd-id rule.** Even films pass the other tests and slip in. Ask: 'Is film 2 in your result, and should it be?' Let them run `even-ids-only`.
- **Ignoring capitals.** A pattern test that ignores case drops Boring as well as boring. Ask: 'Does Boring count as the same word as boring here?' Let them run `case-variant`.
- **Dropping films with no blurb.** A test on a missing blurb is unknown, so the film disappears. Ask: 'What does your blurb test say when there is nothing in the blurb?' Let them run `null-blurb`.
- **Ordering ties the wrong way round.** A second key that runs high id first breaks the tie rule. Ask: 'When two films share a rating, which one should be first?' Let them run `tied-ratings`.

## Prerequisites

- Filtering rows with WHERE and comparisons.
- Knowing that a test on a missing value is unknown.
- Sorting with more than one key.
- Reading a column that is sometimes empty.
