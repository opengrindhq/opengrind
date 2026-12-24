## Pattern

Wrap a source that can only be read once, and hold one value that has been read but not returned.

## Key insight

Seeing a value takes it out of the iterator, so the wrapper must keep it. Peek only ever shows the very next value, so keeping one is enough. From then on, a value is left exactly when one is kept.

## Questions that lead there

1. Show `question`. Two calls to peek come first. What does next return after them, and why?
2. The iterator we are given has only has_next and next. How could peek see a value at all?
3. What if peek just calls the iterator's next? Show `value-lost`, then step through it. Where did the first value go?
4. So a value we read must be kept. What is the simplest thing to keep? Show `copy-all`, then step through it.
5. What does that cost for a million values? What if the iterator never ends?
6. Of all the values in the list, which ones can peek show right now?
7. So how many values must be kept? Show `keep-one`, and step through both peeks.
8. What must next do after it hands out the kept value? Step on through both calls to next.
9. The last value is kept and the iterator is empty. What should has_next say? Step to that call.
10. What if has_next asks the iterator? Show `asks-iterator`, then step through it.
11. How will the class say that nothing is kept? Could a real value look the same?

## Traps

- **Reading a value to peek at it.** Ask: "After a peek, what does next return?" Let them run `peek-then-next`, then step through the picture of peeking by calling next.
- **Asking the iterator in has_next.** Ask: "Where is the last value while the iterator is empty?" Let them run `single-peek-twice`.
- **Not reading the first value in the constructor.** Ask: "On a brand-new object, what does has_next look at?" Let them run `single-value`.
- **Leaving the old value in place at the end.** Ask: "When next has nothing left to read, what should it do with the value it kept?" Let them run `plain-pair`.

## Prerequisites

- Iterators: has_next and next, and that each value can be read only once.
- Writing a small class whose calls share state.
