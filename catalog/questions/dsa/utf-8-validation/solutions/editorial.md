## Count the bytes still owed

A byte can't be judged alone. `169` is `10101001`: right in the middle of a character, wrong at the start of one. So we have to remember something as we read.

One number is enough: how many bytes the current character still needs. Call it `owed`. The first byte of a character sets it, because its leading bits give the length. Then every byte has one test to pass, and `owed` says which:

- **Nothing is owed.** The byte must start a character: `0`, `110`, `1110` or `11110`. That sets `owed` to 0, 1, 2 or 3.
- **Something is owed.** The byte must start with `10`, which makes it a continuation byte. It lowers `owed` by one.

The picture below reads the fourth example, with a slot for each byte still owed. Watch the slots: they fill at a first byte and empty as the continuation bytes arrive.

<figure data-figure="pay-off"></figure>

To read the leading bits, shift the rest away. `b >> 5` drops the last five bits and leaves the first three, so `b >> 5 == 0b110` asks whether `b` starts with `110`. A bit mask, which sets the other bits to zero, works as well.

### Where a list goes wrong

A byte can fail its test on the spot. In the third example, `65` arrives while a byte is owed, and it doesn't start with `10`.

<figure data-figure="too-soon"></figure>

The opposite slip fails too. In `[65, 128, 66]`, `128` starts with `10`, but nothing is owed, so it has no character to belong to.

The next two failures are the ones people miss. First, a list can end too soon. On `[226, 130]` every byte fits, but one is still owed after the last. The picture below runs code that forgets to check.

<figure data-figure="cut-off"></figure>

So the last line returns `owed == 0`, not `true`.

Second, a first byte can have five leading ones or more. It is tempting to count the ones and use that as the length. The picture below does so on `[248, 136, 128, 128, 128]`.

<figure data-figure="five-ones"></figure>

Testing for the four allowed starts, and refusing anything else, avoids this.

### Why it is right

There is never a choice to make. A first byte fixes where its character ends, so the list can be split in only one way, and the loop follows that split. If a byte fails its test, no other split could save it. If every byte passes and nothing is owed, every character is whole.

### Cost

Each byte takes a few shifts and comparisons, so the time is O(n). Only `owed` is kept, so the space is O(1).
