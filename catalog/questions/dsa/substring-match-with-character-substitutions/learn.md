## Pattern

Try every start, and check each position with one lookup in a hash set of pairs.

## Key insight

Once the start is fixed, `s` shows the one character each position must become. So each position is a yes or no question: the same character, or a pair in the set.

## Questions that lead there

1. Show `question`. Which character of `sub` has to change here, and into what?
2. How many versions of `sub` are there if ten of its positions can each change or stay?
3. Fix the place in `s` where `sub` starts. What does `s` tell you about each position?
4. When does one position fit? Show `one-start`, then step through it.
5. Does the choice at one position affect any other position?
6. You will ask about pairs millions of times. How would you store them so that each question is quick?
7. What can you do as soon as one position fails? Show `every-start`, then step through it.
8. In that picture, why did the second start fail, although 4 and h are in a pair? Then show `both-ways` and step through it.
9. Why did the third start fail, although a can become 4 and 4 can become h?
10. Which start is the last one worth trying?

## Traps

- **Reading a pair both ways.** Ask: "The pair changes o into 0. Does it change 0 into o?" Show the picture of the pairs read both ways, then let them run `reversed-mapping`.
- **Chaining two pairs.** Ask how many times one position may change. Let them run `no-chaining`.
- **Stopping one start early.** Ask where the last start is when s has six characters and sub has two. Let them run `last-window`.
- **Keeping one new character for each old one.** The same old character can appear in several pairs, so a map from old to new loses some. Let them run `mapped-everything`.

## Prerequisites

- Substrings, and comparing two strings position by position.
- A hash set, a store that says whether an item is in it in constant time on average.
