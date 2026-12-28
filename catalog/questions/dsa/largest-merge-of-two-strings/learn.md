## Pattern

Greedy: at each step, compare what is left of the two words as whole strings, and take the front letter of the larger one.

## Key insight

When the front letters tie, the letter is the same either way. What matters is which word brings its next bigger letter to the front sooner, and the first difference between the two words tells you.

## Questions that lead there

1. Show `question`. What are your choices for the first letter? How many choices do you have at each step after that?
2. If the two front letters differ, which one do you take? Could a smaller letter now ever pay off later?
3. What if the front letters are the same? Show `front-only`, then step through it. Where does it first fall behind the best string?
4. The third letter is wrong, but which earlier choice made it wrong?
5. Show `either-way` up to the tie. Where do the two words first differ?
6. Take the first letter from word1. What is the best third letter you can get? And if you take it from word2? Show the other two stages.
7. So how would you settle any tie, however long? What everyday operation on two strings does exactly that?
8. Show `walk`, then step through it. Before each step, ask which column decides.
9. At step 6 word1 runs out before any letter differs. Which word should go first, and why?
10. What is left to do when one word is empty?

## Traps

- **Taking from word1 on every tie.** Ask: "What is waiting behind each of those two letters?" Let them run `tie-break-trap`.
- **Reading only one letter past the tie, and taking from word1 if that matches too.** Ask what happens when the second letters match too. Let them run `shared-tail`.
- **Letting the shorter rest go first when the other only adds letters to it.** Ask which word still has something to bring forward. Let them run `example-2`.
- **Forgetting the letters left over.** The loop stops when one word is empty, and the other may not be. Let them run `example-1`.

## Prerequisites

- How two strings are compared: letter by letter, and the longer one is larger when the other is its beginning.
- Walking through two strings with an index in each.
