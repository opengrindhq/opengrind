## Pattern

One pass with a stack of kept letters: each new letter either goes together with the top or is put on it.

## Key insight

A removal only joins the last letter kept with the next letter read. So the top of the stack is the only letter a new one can pair with, and every new bad pair is seen the moment it forms.

## Questions that lead there

1. Show `question`. Which pairs are bad now, and what stands side by side after you remove them?
2. What if you just do what the question says, one removal at a time? Show `scan-again`, then step through it.
3. The b and the B were apart at first. What made them neighbours, and why couldn't that same scan catch them?
4. Which letters does each new scan read again for nothing?
5. Now read only once. A pair has just gone: which two letters meet?
6. So which one of the letters you kept can the next letter pair with?
7. What do you need to do quickly with that letter? What structure lets you? Show `one-pass-kept`, then step through it.
8. After c and C go, how does the stack know that a b is waiting?
9. What does the test have to say about two small a's side by side? Show `same-case`, then step through it.
10. Would it do to compare each letter only with the next one in the string? Show `never-looks-back`, then step through it.

## Traps

- **One pass that never looks back.** Ask: "After the middle pair goes, what stands beside the first letter?" Let them run `nested-pairs`.
- **Treating equal letters as a pair.** Ask: "Is aa a bad pair under the rules?" Let them run `same-case-pair`.
- **Catching only the small letter first.** Ask: "Is Bb a bad pair as well as bB?" Let them run `example-1`.
- **Reading the top of an empty stack.** Ask: "What is on top when everything so far is gone?" Let them run `all-pairs-gone`.

## Prerequisites

- Strings and one pass over their letters.
- A list you can add to and take from at one end.
- Upper and lower case letters, and how to compare them ignoring case.
