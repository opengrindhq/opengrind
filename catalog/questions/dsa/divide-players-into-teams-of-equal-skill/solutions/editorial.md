## Scan for a partner

Every team must have the same total, but nobody tells us what that total is, or who plays with whom.

The total comes first. Add up all the skills and divide by the number of teams. That is the target every team must reach. If it doesn't divide evenly, no split can work, so return -1.

The target settles what each partner must be. A player of skill 2 with a target of 6 needs a partner of skill 4. So take any player, look through the others for that number, and pair the two. If nobody has it, return -1.

Two players with the same skill can trade places, so any match is as good as another.

The picture below runs this on the first example. Watch how many players each step looks at.

<figure data-figure="scan"></figure>

It is correct, but each player can cost a walk over almost everyone still waiting. With 100,000 players, a bad order means over a billion looks. The time is O(n²), and the list of waiting players takes O(n) space.

## Pair the smallest with the largest

We can know a player's partner without looking for one. Think about the two extremes: **the weakest player and the strongest**.

Suppose they are in different teams. The picture below uses the third example, and gives each of them the best partner left.

<figure data-figure="forced"></figure>

The 1 falls short of 1 + 8, even with the 7. The 8 goes over it, even with the 2. The two totals can't be equal, so the 1 and the 8 must share a team.

So every team must total the weakest skill plus the strongest. Set those two aside, and the same argument holds for the players left.

That gives the method. Sort the skills, then pair the first with the last, the second with the second last, and so on. Check each team against the target and add up the products. Two positions moving toward each other like this is called two pointers.

Each blank cell in the grid below is a possible team. Watch how many are crossed out without a single sum.

<figure data-figure="ends"></figure>

### When no split works

The first team always reaches the target, because it set the target. A later one may not. The picture below shows the fourth example, whose skills add up to 24. That divides evenly into 3 teams of 8, and still no split works.

<figure data-figure="no-split"></figure>

### Why nothing is missed

The weakest player left can total at most weakest plus strongest. The strongest player left can total at least that. Equal teams force both to be exactly that sum. If several players tie for strongest, they are interchangeable, so taking the last one is safe.

Three details break a near miss:

- Pairing neighbours in sorted order fails. On `[1, 2, 3, 4]` it makes teams of 3 and 7 and returns -1, but the answer is 10.
- Adding products without checking each team fails. On `[1, 1, 2, 3]` it returns 5, but the answer is -1.
- The answer can reach 50,000 × 1,000,000 = 50 billion. That overflows a 32-bit integer, so keep the total in a 64-bit one.

### Cost

Sorting takes O(n log n) time. The walk after it makes `n / 2` teams with constant work each, so sorting decides the total. The sorted copy takes O(n) space.
