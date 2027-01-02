## Pattern

Work out the answers once with a hash map: encrypt the dictionary up front, and count how many words give each code.

## Key insight

A block can stand for several letters, but a letter has only one code. So go from word to code, never back. A word fits exactly when its own code equals the input, and that code never changes, so count the codes once.

## Questions that lead there

1. Show `question`. How do you encrypt `tack`? Why does `cart` give the empty string?
2. Look at `okmeus`. Which letters could its first block be? What happens to the number of spellings as the code gets longer?
3. Which direction needs no guessing: from code to word, or from word to code?
4. So how could you test one dictionary word against `okmeus`? Show `every-word`, then step through the first call.
5. Keep stepping into the second call. Which columns of the table are the same as before?
6. What does a word's code depend on? Does it depend on what decrypt is asked?
7. When could that work be done instead, and what would you keep from it?
8. `cat` and `kat` give the same code. What should be stored for it? Show `build`, then step through it.
9. What does a decrypt have to do now? Show `answer`, then step through it.
10. What if the code asked about isn't stored?

## Traps

- **One letter per code.** Turning the keys round keeps only one of the letters that share a code. Ask: "Which letters could this block stand for?" Let them run `shared-code-trap`.
- **A set of codes.** A set only says that some word gives the code, not how many. Ask: "How many words gave this code?" Let them run `mixed-codes`.
- **Skipping a letter that is not a key.** The rest of the word can then match by accident. Ask what the code of a word should be when one letter has none. Let them run `example-4`.

## Prerequisites

- Hash maps: store a value under a key, and look it up.
- Counting with a hash map.
- Writing a class whose methods share fields.
