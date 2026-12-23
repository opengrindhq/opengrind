## Pattern

A buffer: a small store between a source that gives data in fixed pieces and a caller that asks for any amount. It is kept in the object, so it lasts from one call to the next.

## Key insight

read4 may give more than this call needs, and it never goes back. So the unused characters stay in the object, with the place of the next one, and the next call starts with them.

## Questions that lead there

1. Show `question`. How many characters does one read4 take from the file, and how many does the first call want?
2. What would you write if read were called only once? What happens to the characters it doesn't need?
3. Show `drop-rest`, then step through it. What should the second call have returned?
4. Can we ask read4 for the lost characters again? So who has to hold them?
5. A variable inside read is gone when the call ends. Where can something live between two calls?
6. Besides the characters, what else must the object know to continue at the right one?
7. Show `keep-rest`, then step through it. At the start of each call, where does the first character come from?
8. When exactly is read4 called? What would go wrong if it were called earlier?
9. How does a call know that the file has ended, and what do later calls return?

## Traps

- **Throwing away the end of a chunk.** Let them run `leftovers-survive`: the second call skips two characters.
- **One chunk for each call.** Let them run `larger-than-file`: a call for 20 characters returns only 4 of the 7.
- **Never checking for 0.** On `empty-file`, read4 gives nothing on the first call. A loop that waits for every character it was asked for never ends.
- **Not moving the place back to the front.** Ask where the next unused character is right after a new chunk arrives. `exact-chunk` doesn't catch this, but `example-4` does.

## Prerequisites

- Arrays and an index that moves along one.
- A class with fields that keep their values between method calls.
