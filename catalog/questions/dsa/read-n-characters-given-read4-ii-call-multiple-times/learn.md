## Pattern

A stream that hands out data in fixed chunks, read by a caller that asks for any number of characters. The object sits between the two and makes the chunks look like one continuous stream.

## Key insight

The chunk is bigger than what one call may need. What is left over is still owed to the caller, so it has to be kept, with a note of how far through it the caller has got.

## Questions that lead there

- What does read4 give you on one call, and what does the caller ask for?
- If the caller asks for less than the chunk holds, where does the rest of the chunk go?
- What does a second call to the same object need to know about the first?
- How do you tell that the file has ended, and what should later calls return?

## Traps

- `leftovers-survive`: a version that throws away the unused part of a chunk skips characters on the next call.
- `larger-than-file`: a version that returns one chunk per call returns too few characters when the caller asks for more than four.
- `empty-file`: a version that reads the file again after the end can return characters it should not.

## Prerequisites

Buffers and queues, reading from a stream in fixed-size blocks, and keeping state between method calls.
