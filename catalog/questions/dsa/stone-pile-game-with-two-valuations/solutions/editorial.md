## Search over the stones taken so far

The stone worth most to you may not be the best one to take. A stone also counts for what it keeps from the other player, and it is not clear how to weigh the two.

The simplest way is to try every order of takes. Judge a position by its lead: how many more points the next player will score than the other, from the stones left. Take a stone, and you score its value. Then the other player moves next, with a lead of their own. So your lead is the stone's value minus theirs. Keep the largest.

The picture below does this on the first example. The game runs from left to right, and the leads are worked out from the right.

<figure data-figure="every-game"></figure>

The lead depends only on which stones are left, not on the order the others went in. So each set of stones is worked out once and remembered. The orange boxes are the ones reused.

This is correct, because no take is skipped. But n stones have 2^n sets, and each set tries up to n takes. That is O(2^n × n) time and O(2^n) space. It is fine for 15 stones and hopeless for 100,000.

## Sort by combined value and alternate

A tempting shortcut is to always take the stone worth most to you. The picture below runs it on the test `steal-the-five`.

<figure data-figure="own-best"></figure>

Alice's 4 cost her the game, because it left Bob his 5. We need one number for a stone that counts both sides.

Look at the lead again, now always as Alice's points minus Bob's. If Alice takes stone `i`, the lead goes up by `alice_values[i]`. If Bob takes it, the lead goes down by `bob_values[i]`. The picture below draws that range for each stone in the third example.

<figure data-figure="swing"></figure>

Call the length of a bar the stone's swing. It is the two values added: `alice_values[i] + bob_values[i]`. Here is the insight: the swing is how much a stone counts towards winning, and it is the same number for both players.

So sort the stones by swing, largest first, and let the players take them in turn. In the picture below, watch what each take crosses out.

<figure data-figure="walk"></figure>

### Why it is correct

Start by giving Bob every stone. The lead is then minus the sum of his values, which is −18 in the third example. Each stone Alice takes raises it by that stone's swing. Her stones swing 11, 7 and 4, and −18 + 22 = 4, the lead in the picture.

So Alice wants the largest sum of swings, and Bob wants to leave her the smallest. Say Alice always takes the largest swing left. She gets the 1st. At her next turn only two stones are gone, so the largest left is at least the 3rd. After that it is at least the 5th, and so on.

Bob can do the same. He is sure of at least the 2nd, the 4th, the 6th and so on. Together those are all the stones, so neither player can get more against best play.

Taking the best choice on each turn like this is called a greedy algorithm. Equal swings can go in any order, because the sums stay the same.

A near miss is to sort by the difference, `alice_values[i] - bob_values[i]`. On the test `second-steal` it returns 0, but Alice can win. A stone worth 6 to both players has a difference of 0, so that rule leaves it until late. Its swing is 12, the largest in the pile.

### Cost

Working out the swings is one pass. Sorting them takes O(n log n) time, and the walk is one more pass. So the time is O(n log n). The swings and the sorted order take O(n) space.
