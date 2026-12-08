## Rescan after each fix

Scan from the left and find the first place the rule breaks. That is either a lone ')' or a pair of ')' with no '(' waiting for it. Insert the missing bracket there, then scan again from the start. When a scan finds no break, every '(' still waiting needs two ')' at the end, and the total is the insertions made plus those two-bracket costs.

Each fix is correct, but every rescan walks the whole string. With 100,000 brackets and many breaks, that is quadratic. Time is O(n^2) in the worst case, space O(n).

## Count the waiting opening brackets in one pass

Walk left to right and keep a count of '(' still waiting for their pair. The cost of each piece depends on what is waiting.

- A pair of ')' closes a waiting '(' if one exists. Otherwise it needs a '(' inserted in front, which costs 1.
- A lone ')' (the next character is not ')', or the string ends) costs 1 if a '(' is waiting, since one more ')' completes its pair. With nothing waiting it costs 2: a '(' in front and a ')' after.
- At the end, each '(' still waiting needs two ')', which costs 2.

Time is O(n), space O(1).

Walkthrough on example 2, ")())". The first ')' is lone and nothing is waiting, so it costs 2. The '(' at position 1 starts waiting. The last two ')' form a pair, and they close it. Nothing is left waiting, so the total is 2.
