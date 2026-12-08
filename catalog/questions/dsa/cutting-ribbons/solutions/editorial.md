## Try every length

Pick a length `x`. Each ribbon of length `r` gives `r // x` pieces of length `x`, with the rest thrown away. Add those counts over all the ribbons. If the total is at least `k`, the length works.

Try every length from the longest ribbon down, and return the first one that works. If none does, return 0. That is O(max * n) time, where max is the longest ribbon and n is the number of ribbons. With 10^5 ribbons of length up to 10^5, that is far too many steps.

## Binary search on the length

Look at what happens as the length grows. Each ribbon gives the same or fewer pieces, so the total only falls. If a length `x` works, every shorter length also works. So the lengths that work form a block starting at 1, and the question is where that block ends.

Binary search for that end. Start with the range from 0 to the longest ribbon, where 0 means no length works yet. Test the middle length by adding up its pieces. If it works, the answer is at least the middle, so move the low end up to it. If it does not, the answer is below the middle. The search takes O(log max) counts, and each count is one pass over the ribbons: O(n log max) time and O(1) space.

Take example 2, `ribbons = [8, 3]` and `k = 3`. The range starts at 0 to 8. The middle is 4, which gives 2 + 0 = 2 pieces, too few, so the top drops to 3. The middle of 0 to 3 is 2, which gives 4 + 1 = 5 pieces, so the answer is at least 2. The middle of 2 to 3 is 3, which gives 2 + 1 = 3 pieces, so the answer is 3.
