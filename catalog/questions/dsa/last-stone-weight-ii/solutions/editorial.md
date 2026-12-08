## Try every split

Give each stone a plus or a minus sign. Every smashing sequence leaves a final weight equal to the absolute value of such a signed sum, and the best signed sum can always be reached by smashing. So try all of them and keep the smallest absolute value. With 30 stones there are about a billion patterns, so this is O(2ⁿ · n) time and O(1) space. It is only comfortable for short lists.

## Subset sum up to half the total

Splitting the stones into two groups, with the gap between them as small as possible, gives the same answer. So we want the group total that is as close as possible to half the overall total `S`, without going over.

Build a table `reachable` of every total a group can reach. Start with only 0. For each stone of weight `w`, every total `s` that was reachable becomes `s + w` reachable. Walk the sums from high to low, so each stone is used once. Then take the largest reachable total `t` that is at most `S / 2`. The answer is `S - 2t`.

Take `stones = [9, 4, 6, 2]`, so `S = 21` and `S / 2 = 10.5`. The totals reachable up to 10 are 0, 2, 4, 6, 8, 9 and 10. The largest is `t = 10` (from 4 and 6). The answer is `21 - 20 = 1`.

With 30 stones of weight up to 100, the total is at most 3,000. The table has that many entries and each stone updates it once: O(n · S) time and O(S) space.
