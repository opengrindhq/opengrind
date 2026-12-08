## Pattern

Give each key a place where its value can be found in one step, so every call does a small, fixed amount of work.

## Key insight

Scanning stored pairs costs more as the map grows. But when a key can point straight to its place, a call reads or writes that one place. Here every key is a whole number up to a known limit, so the key itself can name the place.

## Questions that lead there

1. What does one call cost if it scans a list of pairs? What does that cost after 10,000 calls?
2. What do you know about the keys? Is there a smallest one and a largest one?
3. If a key can point to its place, what has to be sitting at each place before any call?
4. How do you tell a missing key from a key holding 0, when 0 is a valid value?
5. What should remove leave behind so that get reports the key as missing?

## Traps

- **Zero as a value.** A stored 0 is still a value, not a missing key. Let them run `overwrite-with-zero`.
- **The largest key.** Ask whether the largest allowed key has a place to be stored. Let them run `limits-both-ends`.
- **Removing what was never stored.** Ask what remove should do when the key is not there. Let them run `remove-missing-key`.
- **Replacing a value.** A second put on the same key changes the value; it does not add a second pair. Let them run `overwrite-repeatedly`.

## Prerequisites

- Arrays and indexing.
- Linear search through a list of pairs.
- Classes with a constructor and methods.
