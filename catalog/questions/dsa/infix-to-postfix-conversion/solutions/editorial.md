## Hold operators until they can leave

Read the expression one character at a time. An operand goes straight to the output, because its place is already known. An operator cannot be written yet, since the operator after it may bind more tightly. So it waits in a holding area.

When a new operator arrives, release the waiting operators that bind at least as tightly as it: write them out, most recent first. Then hold the new operator. The power sign is the one exception. It releases only operators that bind more tightly than it, so a chain of powers waits for its last sign and groups from the right.

An opening bracket waits like a barrier. Operators never release past it. A closing bracket releases everything down to its opening bracket, then both disappear. At the end of the input, release whatever is still waiting.

Walk through `(a+b)*c`:

- `(` waits.
- `a` goes to the output: `a`.
- `+` waits behind the bracket: the holding area is `(+`.
- `b` goes to the output: `ab`.
- `)` releases `+` and drops the bracket: output `ab+`.
- `*` waits: the holding area is `*`.
- `c` goes to the output: `ab+c`.
- The input ends, so `*` is released: `ab+c*`.

Each character is handled once, and each operator is released at most once. That is O(n) time and O(n) space, where n is the length of the expression. The lengths here are at most 10, so a plain scan is fast enough for any input.
