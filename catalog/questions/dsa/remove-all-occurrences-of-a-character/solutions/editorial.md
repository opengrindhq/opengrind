## One pass, keep what you want

Go through `s` from left to right. Each character either equals `x`, so it is skipped, or it doesn't, so it is kept. Collect the kept characters in order and return them. Every copy of `x` is handled the same way, so none is missed, and the input is never changed.

On the first example, `s = hello world` with `x = o`:

| Index | Character | Decision | Result so far |
|---|---|---|---|
| 0 | h | keep | h |
| 1 | e | keep | he |
| 2 | l | keep | hel |
| 3 | l | keep | hell |
| 4 | o | skip | hell |
| 5 | space | keep | hell (with a trailing space) |
| 6 | w | keep | hell w |
| 7 | o | skip | hell w |
| 8 | r | keep | hell wr |
| 9 | l | keep | hell wrl |
| 10 | d | keep | hell wrld |

The result is `hell wrld`. Note the space is kept, because only `x` is removed.

The loop reads each character once, so the time is O(n). The output can be as long as the input, so the extra space is O(n). Most languages can't change a string in place, so building a new one is the normal way.

## Why the wrong ideas fail

Stopping at the first copy only removes one `o`. Stopping one character early drops the last letter even when it isn't `x`. Both look right on many small inputs, which is why they are worth checking against the tests.
