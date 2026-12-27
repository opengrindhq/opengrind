## Pattern

Recursive descent: one function reads one expression and calls itself for the parts. A stack of scopes, one table of names for each open `let`, says what each name is worth.

## Key insight

Give each `let` a table of its own, on top of the tables of the lets around it. The first table from the top that has a name holds the value that counts. When the `let` ends, its table goes, and the outer values are back without any repair.

## Questions that lead there

1. Show `question`. What is x worth inside the blue part, and what is it worth after it?
2. Forget the names for a moment. What must an add know before it can give its value?
3. Each of those values may be a whole expression. What one job could a function do, so that it can call itself for each part?
4. When that function returns, where in the text must the next call start?
5. Inside a let, you reach a name. How do you tell a new pair from the body?
6. Now the names. Say we keep one table for all of them. What will the second value of the add be? Show `shared`, then step through it.
7. The inner let wrote over a value we still needed. Where else could it have put its x?
8. When should that place go away? Show `tables`, then step through it.
9. The inner let sets only x, and its body reads y. Where do you look, and in what order? Show `outward`, then step through it.
10. How many tables can one read check? What does that make the total cost?

## Traps

- **One table for every name.** Ask what x is after the inner let ends. Let them run `outer-after-inner`, then step through the shared picture.
- **Looking from the outermost table.** Ask which table answers first when two of them have the name. Let them run `shadow-deep`.
- **Reading a let's expressions without its earlier pairs.** Ask what the second pair may use. Let them run `chain-of-pairs`.
- **Taking the body for a new pair.** Ask what comes right after a name when it is the body. Let them run `reuse-name`.
- **Missing the minus sign.** A check for digits only takes a negative number for a name. Let them run `negative-int`.

## Prerequisites

- Recursion: a function that calls itself on a smaller part and uses what comes back.
- A hash map from a name to a value.
- A stack: you add and take only at the top.
