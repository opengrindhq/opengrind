## Pattern

One pass over the list, with a hash set of the words still waiting for a partner.

## Key insight

A word has only one possible partner: its reverse. So there is no need to compare it with every earlier word. One look in a set of waiting words says whether the partner has come. A word looks before it joins the set, so a palindrome never finds itself.

## Questions that lead there

1. Show `question`. Which words form a pair, and which word is left over?
2. How would you count the pairs with no cleverness at all? Show `every-two`, then step through it.
3. How many cells of the grid does one comparison settle?
4. Take the word "xo". Which words could be its partner?
5. Could making one pair ever spoil another? Why not?
6. What could you keep as you walk, so that one look tells you whether the partner has come?
7. Show `one-pass`, then step through it. When the look finds nothing, which cells does it rule out?
8. When a pair forms, what happens to each of its two words?
9. Should a word join the set before or after it looks? What would "yy" do?
10. Show `both-counted`, then step through it. Why does it answer 5?

## Traps

- **Counting both words of a pair.** Ask: "How many pairs do ab and ba make?" Let them run `pair-simple`.
- **Joining the set before looking.** Ask: "What does a palindrome find then?" Let them run `lone-palindrome`.
- **Halving the words that aren't palindromes.** Ask: "Does every one of them have a partner in the list?" Let them run `no-partners`.

## Prerequisites

- Hash sets: adding, finding and removing an item.
- Reversing a short string.
