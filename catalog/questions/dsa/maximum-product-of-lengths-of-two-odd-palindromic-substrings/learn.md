## Pattern

Two pieces that don't overlap always have a cut between them. Keep the best length on each side of every cut, then multiply. For palindromes, both lists come from one count at every centre.

## Key insight

A palindrome trimmed by the same amount on both sides is still a palindrome. So for any end, the smallest centre that still reaches it gives the longest piece that stops there.

## Questions that lead there

1. Show `question`. Which two pieces would you choose here, and why can't you take both `bcb` and `bab`?
2. If someone fixed a cut between two letters, what would you need to know about each side?
3. An odd palindrome has a middle letter. How would you find every palindrome around one middle? Show `grow-centres`, then step through it.
4. At centre 2 the picture writes four lengths, not two. Why do we want the shorter ones?
5. Show `try-cuts`, then step through it. What does the last cut multiply?
6. How many comparisons does growing take when 100,000 letters alternate between two values?
7. Suppose a long palindrome is already found, and the next centre is inside it. What do you know before comparing anything?
8. Show `mirror-scan`, then step through it. When is the copied count final, and when must we compare on?
9. Now stand at one end. Several centres reach it. Which one gives the longest piece? Show `end-sweep`, then step through it.
10. A centre stops short of this end. Could it help at a later one?
11. The second list was made from the string read backwards. Which entry goes with a cut after place `j`? Show `join-cuts`, then step through it.

## Traps

- **Keeping only the longest palindrome of each centre.** Ask what happens when it crosses the cut. Let them run `inner-palindrome-trap`.
- **Letting both pieces use the same letter.** Ask where the second piece may start. Let them run `nested-palindrome-trap`.
- **Counting palindromes of even length.** Ask which letter is in the middle. Let them run `double-pair`.
- **Keeping only pieces that touch the cut.** Ask whether the best piece must end right at the cut. Let them run `zig-zag`.
- **Reading the backwards list from the wrong end.** Ask how many letters are left after the cut. Let them run `one-letter-run`.
- **Copying the mirror's count without a limit.** Ask what the mirror knows about letters past the brace. Let them run `binary-random`.
- **Keeping the product in 32 bits.** Ask how large two halves of 100,000 letters can make it. Let them run `alternating`.

## Prerequisites

- Growing a palindrome from its middle letter.
- Carrying a best value along a list.
- A queue: add at the back, remove from the front.
