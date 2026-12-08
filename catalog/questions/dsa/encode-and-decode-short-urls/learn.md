## Pattern

Hand out an opaque name for each item, and keep a table from name back to item.

## Key insight

The short string has no meaning of its own. It only has to be different for each URL and be found again later. A counter gives distinct names, and a map from name to URL gives the original back. Deriving the name from the URL is the trap, because two different URLs can produce the same name.

## Questions that lead there

1. Does the short string have to come from the URL? What does it have to do?
2. If you derive it from the URL, what happens when two URLs share the part you used?
3. Where do you keep the pairs, and how do you find a URL from its short string?
4. After a second URL is encoded, can the first still be decoded correctly?
5. How do you make sure no two URLs get the same short string?

## Traps

- **Deriving the name from the URL.** Ask what happens when two URLs end the same way. Let them run `shared-tail`.
- **Remembering only the last URL.** Ask which URL an older short string should give back. Let them run `two-urls-different-tails`.
- **Forgetting to store before returning.** Ask what a decode of a short string that was never stored should give. Let them run `single-url`.

## Prerequisites

- Hash maps: store a value under a key and look it up later.
- Designing a small class around its state, with methods that share that state.
