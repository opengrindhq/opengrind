## Pattern

A wrapper: an object that stands in front of a function and decides on each call whether to run it. It can decide because it keeps a little state between calls.

## Key insight

"Has the function run yet?" is a fact of its own, so store it apart from the result. A flag starts as false, and the first call sets it to true. Nothing sets it back, so exactly one call runs the function. A stored number is a poor sign, because the first sum may be 0 or -1 too. Storing the result can work if it starts as an empty value, such as None or null, and the check asks for exactly that value. A flag is plainer, and no later call needs the sum.

## Questions that lead there

1. Show `question`. The first and third calls pass the same numbers. Why do they return different things?
2. A call sees only the numbers passed to it. Where could it look to learn that it is not the first?
3. Suppose every call runs the function. How many additions do 10,000 calls with 100 numbers each make, and how many were needed?
4. What is the smallest thing the wrapper must remember? Does any later call need the first sum?
5. Show `flag`, then step through it. Which line could ever set the flag back to false?
6. Someone stores the result and checks whether it counts as true. Show `zero-result`, then step through it. What did the second call see?
7. Could the result start at a special number instead? Show `minus-one-result`, then step through it.
8. A second wrapper is made after the first one has run. What should its first call return, and where must the flag live?

## Traps

- **Asking whether the stored result counts as true.** The code returns an empty list only when the stored result counts as true. Ask what the second call sees when the first sum is 0. Let them run `zero-sum-first`.
- **A starting number for "not run yet".** The stored result starts at -1. Ask whether the function can ever return that number itself. Let them run `minus-one-first`.
- **Empty arguments taken as no call.** The code returns an empty list, or leaves the flag alone, when the first call passes no numbers. Ask whether a call with no numbers is still a call. Let them run `empty-args-first`.
- **One flag for every wrapper.** The flag is global or static. Ask what a new wrapper's first call should return. Let them run `two-wrappers`.
- **Returning the first result again.** Later calls return the stored sum. Ask what the statement says a later call returns. Let them run `example-1`.
- **Running the function and hiding the sum.** Every test passes, because the tests see only what is returned. Ask them to point at the line that stops the function from running a second time.

## Prerequisites

- Classes with fields, or closures that keep a variable between calls.
- Returning a list with one item or none, and why an empty list is not the same as a list holding 0.
- Which values count as false in your language, such as 0 in Python and JavaScript.
