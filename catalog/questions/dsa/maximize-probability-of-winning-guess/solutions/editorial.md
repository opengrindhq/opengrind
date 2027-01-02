## Try every guess on every draw

You want the best chance, but there are `n` numbers to pick from. It isn't clear whether to stay near the rival's number or get away from it.

Every draw `C` is equally likely. So the chance of winning is the number of draws you win, divided by `n`. The best guess is the one that wins the most draws.

The simplest way is to count. For each guess, go through every draw and check whether the guess is strictly closer than `rival`. Keep the guess with the most wins. Replace it only when a later guess wins strictly more, so the smallest guess stays on a tie.

The picture below runs this on the second example, one guess at a time. Watch how the blue boxes grow as the guess nears 7, and which side of 7 they stay on.

<figure data-figure="every-row"></figure>

This is correct, because nothing is skipped. But it checks `n` draws for each of `n` guesses. That is O(n²) time and O(1) space. With `n` up to a billion, even one pass over the numbers is slow.

## Compare the two neighbours of the rival's number

Look at the guesses below the rival's number. The picture below compares two of them, 3 and 6, against the rival's 7.

<figure data-figure="one-side"></figure>

A guess below `rival` can never win `rival` itself or any draw above it. Those draws are always closer to the rival. So `rival - 1` draws are the most any lower guess can win.

The number just below `rival` wins all of them. It leaves no gap for the rival to share. The same holds above: the number just above wins all `n - rival` draws on its side.

So only two guesses need counting, and each count is one subtraction. The picture below uses the grid from before. Watch how many rows are crossed out without being counted.

<figure data-figure="two-rows"></figure>

Return the guess with more wins. This is a greedy choice: take the best number on each side, then the better side.

### The cases that break a near miss

- **The two sides are equal.** With `n = 5` and `rival = 3`, both 2 and 4 win two draws. The smaller must be returned, so the code takes the lower side when `below >= above`.
- **The rival is at an end.** With `n = 6` and `rival = 6` there is no number above. The code gives the missing side a count of -1, so it is never chosen.
- **There is only one number.** With `n = 1` you must pick 1, the rival's own number, and you can't win. Both sides are missing, so the code returns 1.

Getting far away from the rival looks tempting, but it loses draws. With `n = 10` and `rival = 4`, guess 10 wins only 8, 9 and 10. Guess 5 wins every draw from 5 to 10.

### Cost

There are two subtractions and a few comparisons, whatever `n` is. That is O(1) time and O(1) space.
