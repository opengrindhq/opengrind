## Pattern

A wrapper object that keeps a little state between calls and changes what each call does based on it.

## Key insight

"Has the function run yet?" is a fact of its own. Store it apart from the result, in a yes/no field that starts as no and turns to yes on the first call. Any result, even 0 or a negative sum, can be what the first call returns, so the result can't double as that sign.

## Questions that lead there

1. A call on its own only sees its arguments. How could it know whether it is the first call?
2. Where can the wrapper keep something that lasts from one call to the next?
3. What is the smallest thing you need to remember? Do you need the first result at all?
4. Suppose you check the stored result to decide whether the function ran. What happens if the first sum is 0, or -1?
5. What does a second wrapper see when it is made after the first one has already run?
6. So what single yes/no value does each wrapper need, and when do you set it?

## Traps

- **Testing the stored result for truthiness.** The candidate writes "if result, return nothing". Ask what the second call sees when the first sum is zero. Run `zero-sum-first`.
- **A sentinel result for "not run yet".** The candidate starts the result at minus one. Ask whether the function can ever return that value itself. Run `minus-one-first`.
- **Empty arguments taken as "no call".** The candidate skips the run, or returns nothing, when the list is empty. Ask whether a call with no arguments is still a call. Run `empty-args-first`.
- **State shared by every wrapper.** The candidate keeps the yes/no value in a global or a static field. Ask what a brand new wrapper's first call should return. Run `two-wrappers`.

## Prerequisites

- Classes with fields, or closures that capture a variable.
- Returning a list with one value or none, and why an empty list is not the same as a list holding 0.
- The difference between a falsy value and a missing one.
