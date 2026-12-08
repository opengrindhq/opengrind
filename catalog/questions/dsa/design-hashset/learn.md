## Pattern

Sort each key into a small group that can be found from the key alone, then search only that group.

## Key insight

A key always lands in the same group. A call therefore looks at the few keys in one group, not at every key stored, and a repeated key is caught by checking that group first.

## Questions that lead there

1. How many keys does a call search through when you keep one list and the set holds ten thousand keys?
2. Could you tell which part of the storage a key belongs in just from the key itself?
3. If two different keys share a part, what must `add` check before it adds a key?
4. When `remove` takes a key out, why must it look at every key in that part, not just the first one?
5. Can a key ever need to be in two parts at once?

## Traps

- **Storing a repeat.** Add the same key twice, then remove it once: it must be gone. Let them run `dup-add-remove`.
- **Missing the last key in a part.** A remove loop that stops one short leaves the last key behind. Let them run `remove-last-in-group`.
- **Treating zero as nothing.** Zero is a real key, not a sign that a slot is empty. Let them run `zero-key`.
- **Mistaking a part for a key.** Two keys in the same part are still different keys. Let them run `same-group-keys`.

## Prerequisites

- Lists and loops.
- Remainders from division (the modulo operation).
