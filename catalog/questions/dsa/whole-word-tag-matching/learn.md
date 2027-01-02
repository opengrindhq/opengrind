## Pattern

Hash set lookup: read one list once, keep its values in a set, then answer each question about it with one lookup.

## Key insight

A tag counts only when it equals a whole word. So a set of the sentence's lower-case words answers each tag with one lookup, and the sentence is read only once.

## Questions that lead there

1. Show `question`. Which tags would you keep? Why doesn't `catching` matter for `cat`?
2. How would you find where each word starts and ends? What do you do about capitals?
3. Take one tag and the list of words. When can you keep the tag? When are you sure enough to drop it?
4. Show `every-word`, then step through it. Which row costs the most, and why?
5. With 10,000 tags and 50,000 words, how many comparisons could that be?
6. What does a tag need to know about the sentence? Does it matter where a word is, or how often it comes?
7. What could you keep from one reading of the sentence? Show `keep-words`, then step through it. What happens when a word comes again?
8. Now how do you settle one tag? Show `check-tags`, then step through it. Why does a single no prove that the tag is absent?
9. Could you skip the split and ask whether the sentence contains the tag? Show `inside-a-word`, then step through it.

## Traps

- **Looking for the letters anywhere.** Ask whether nation is a word of a sentence that has only internationalization. Let them run `substring-trap`.
- **Leaving the capitals in the sentence or the tag.** Ask whether both sides were put in lower case. Let them run `single-word`, then `mixed-case`.
- **Returning the lower-case copy.** Ask how the tag was spelled when it was given. Let them run `mixed-case`.
- **Going through the words instead of the tags.** Ask what order the answer needs, and what happens when a word repeats. Let them run `tag-order`, then `repeated-words`.

## Prerequisites

- Splitting a text at its spaces, and putting it in lower case.
- A set: adding a value, and asking whether a value is in it.
