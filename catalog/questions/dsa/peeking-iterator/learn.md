## Pattern

Wrap a stream you can only read once, and keep just enough of it to answer one step early.

## Key insight

Peeking needs one value that has been read but not yet handed out. Keep exactly that value. Everything else stays in the wrapped iterator, and has_next has to count the held value as well.

## Questions that lead there

1. What must peek leave unchanged, and what do next and has_next depend on?
2. If peek reads a value, where does that value go?
3. Could you keep the whole sequence instead? What does that cost in space?
4. How many values do you need to hold back, at most, to answer peek?
5. When the last value is held and the wrapped iterator is empty, which answer does has_next give?
6. What does a sentinel for nothing held have to avoid?

## Traps

- **Reading the value to peek at it.** Ask what the next call returns afterwards. Let them run `peek-then-next`.
- **Asking the wrapped iterator in has_next.** Ask what happens while the last value is held. Let them run `single-peek-twice`.
- **Not reading the first value in the constructor.** Ask what peek returns on a brand-new object. Let them run `single-value`.

## Prerequisites

- Iterators: has_next and next, and that each value can only be read once.
- Designing a small class around its state, and which methods read or change that state.
