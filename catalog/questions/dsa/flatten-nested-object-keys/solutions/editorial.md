Below, `n` is the length of `text`, `L` the length of the answer, `m` the number of keys, and `d` the deepest nesting.

## Open one level per pass

Read the text into nested lists of key and value pairs, keeping a leaf as its text. Then make passes. Each pass replaces every object by its own entries, in the same place, with the object's key and a dot put in front of each child's key. An empty object is replaced by nothing. Stop when no object is left.

Opening an object where it stood keeps every entry in text order, so the result is right. But each pass copies every entry, and it takes one pass per level. Time is `O(d * (m + L))`, space `O(m + L)`. The limits let it pass, but deep inputs make it do far more copying than needed.

## One pass with a stack of prefixes

A leaf's path is the path of the object holding it, plus its own key. So keep one prefix per open object, on a stack. Scan the text once:

- An opening brace pushes the top prefix plus the waiting key and a dot. The top object pushes the empty prefix.
- A closing brace pops.
- A quoted string with no key waiting is a key. Otherwise it is a leaf.
- A number, `true`, `false` or `null` runs until a space, comma or closing brace.
- At a leaf, write the top prefix, the key, `=`, and the leaf's text.

Objects close in the reverse order they opened, so the top of the stack is always the object the current key belongs to. Reading left to right gives the entries in order, and an empty object pushes and pops without writing anything.

Time is `O(n + L + P)`, where `P` is the total length of the prefixes built, one per object. Space is `O(d^2 + L)`: at most `d` prefixes, each of length `O(d)`. Keeping a list of keys and joining it only at a leaf drops the `P` term. The same walk can be written as a recursive function, but objects nest up to `1000` deep, and with some call depth limits that is not safe; the stack has no such limit.

## Walkthrough

Example 1: `{"user": {"name": "Rin", "age": 31, "flags": {"admin": true, "banned": null}}, "id": 7}`.

| Read | Stack (top last) | Written |
|---|---|---|
| `{` | `""` | |
| `"user"`, `{` | `""`, `user.` | |
| `"name"`, `"Rin"` | same | `user.name="Rin"` |
| `"age"`, `31` | same | `user.age=31` |
| `"flags"`, `{` | `""`, `user.`, `user.flags.` | |
| `"admin"`, `true` | same | `user.flags.admin=true` |
| `"banned"`, `null` | same | `user.flags.banned=null` |
| `}`, `}` | `""` | |
| `"id"`, `7` | same | `id=7` |
| `}` | empty | |
