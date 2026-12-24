## Pattern

Hand out a new name for each item, and keep a hash map from the name back to the item.

## Key insight

The short string is only a name. It doesn't have to come from the URL. It has to be new each time, and the object has to remember which URL it stands for. The next number is always new, and a map finds the URL again.

## Questions that lead there

1. Show `question`. What must come back from the third call? Does it matter what the short string looks like?
2. Could decode work out a long URL from a short string alone? So what must the object keep?
3. What would you store on encode, and what would you look up on decode?
4. Suppose the short string is the last six characters of the URL. Show `cut-name`, then step through it. Where is the first URL after the second encode?
5. Would a longer piece of the URL be safe?
6. Does the short string have to come from the URL at all? What is the one thing it must be?
7. What could you hand out that is certain to be new each time? Show `numbered`, then step through it.
8. Where does each number come from? Why can it never be one that is already used?
9. The shop URL comes a second time. What happens, and do both of its names still work?

## Traps

- **Cutting the name from the URL.** Ask what happens when two URLs end the same way. Let them run `shared-tail`.
- **Remembering only the last URL.** Ask which URL an older short string should give back. Let them run `two-urls-different-tails`.
- **Returning the short string without storing the pair.** Ask where decode will find the URL. Let them run `single-url`.
- **Using the URL's length as its number.** Ask whether two different URLs can be equally long. Let them run `decode-in-reverse`.

## Prerequisites

- Hash maps: store a value under a key, and find it again in one step on average.
- A small class whose methods share the data it keeps.
