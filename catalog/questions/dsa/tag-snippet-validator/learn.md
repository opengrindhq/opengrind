## Pattern

A stack: read the snippet once from left to right, and match each end tag with the newest start tag still open. Jump over the parts that are plain text.

## Key insight

An end tag can only close the newest open tag, so keep the names of the open tags in a pile and look only at its top. A CDATA section is the one place where a tag is not a tag, so jump over it whole.

## Questions that lead there

1. Show `question`. Which end tag closes A, and why not the one before it?
2. Forget CDATA for now. How could you check that every tag that opens also closes?
3. Would a count of open tags be enough? Show `count-only`, then step through it.
4. What did the count forget? What would you have to write down instead?
5. An end tag arrives. Which of the open tags may it close, and why only that one? Show `crossed`, then step through it.
6. Now put CDATA back. What happens if every less-than sign starts a tag? Show `misread`, then step through it.
7. So what must you check first at a less-than sign, and where do you continue after a CDATA section?
8. Show `walk`, then step through it. Before each step, ask what will happen to the pile.
9. The outer tag has closed, and there is still something to read. What now? Show `outside`, then step through it.
10. The snippet is over and no step failed. Is it valid?

## Traps

- **Only counting the tags.** Ask: "Which tag does this end tag close?" Let them run `crossed-tags`.
- **Reading a CDATA section as tags.** Ask what the text inside the section means. Let them run `trap-cdata-tag`.
- **Carrying on after the outer pair.** Ask: "What may follow the last end tag?" Let them run `stray-greater`.
- **Not checking what is left open.** Ask: "What is still in the pile when the snippet ends?" Let them run `unclosed-outer`.
- **Forgetting that the end marker may be missing.** A failed search often gives minus one, and a jump from there goes backwards, again and again. Let them run `cdata-unfinished`.
- **Checking only the letters of a name.** Ask how long a name may be. Let them run `ten-letter-name`.

## Prerequisites

- Strings, and searching for a short text from a given position.
- A list you can add to and take from at one end.
