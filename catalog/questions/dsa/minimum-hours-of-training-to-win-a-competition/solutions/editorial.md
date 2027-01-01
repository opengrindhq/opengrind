## Lose, train one hour, start over

You must train before the contest, but you only find out what you lack once you are in it. Energy falls with every win and experience rises. So the opponent who stops you may be deep in the line.

The simplest way is to play it out. Start with what you have and meet the opponents in order. When you lose, train one hour in the stat that fell short, and play again from the first opponent.

The picture below runs this on the first example. Each row is one try. Watch the red cell: it says which stat needs the next hour.

<figure data-figure="replay"></figure>

Every hour here is forced. Suppose you reach an opponent with too little energy. Extra experience can't change that, because fights cost the same energy either way. So every winning plan starts with more energy than this try did. The same holds for experience. No hour is wasted, and the first try that wins gives the fewest hours.

Each hour replays up to `n` fights. That is O(n × answer) time and O(1) space. With 100 opponents of 100 energy and 100 experience each, and a start of 1 in both, the answer is 10,100 hours. That means about 500,000 fights, most of them repeats.

## Train each stat to its own minimum

Look at what forced each hour. An energy loss was fixed only by energy, and an experience loss only by experience. Neither stat ever changes the other. So we can find the smallest start for each one alone, then add the two gaps.

**Energy** only goes down. After a fight, you have your start minus every cost so far. To win fight `i`, your start must be more than the sum of the costs up to and including `i`. The last fight has the largest sum, so it decides: you need the total cost plus 1.

The picture below uses the fourth example. It lays the costs end to end, one cell for each unit, with your starting energy above them. The cells you are missing are the training.

<figure data-figure="energy"></figure>

**Experience** only goes up, so the last opponent may not be the hardest. At each opponent you have your start plus everything the earlier wins gave. You need `x + 1` against an opponent with `x`. So the start must be at least `x + 1 - gained`, where `gained` is the sum of the earlier wins.

Every opponent asks for its own smallest start. The start has to satisfy them all, so we keep the largest. Watch the green parts in the picture below.

<figure data-figure="experience"></figure>

Opponent 2 asks for the most, a start of 4. Opponent 3 asks for nothing, because the wins before it already give enough.

### Why it is right

A smaller start in either stat loses to the opponent that set the minimum. A start at the minimum beats everyone in that stat. Training one stat never helps the other, so the two gaps simply add up. If a start is already high enough, its gap is 0, never negative.

Two slips are easy to make:

- **Training energy to exactly the total cost.** With 2 energy against a cost of 2, you tie, and a tie loses. The answer is 1 hour, not 0.
- **Training past the strongest opponent's experience.** Start with experience 1 against 5, 10 and 15. You reach the last one with your start plus the 15 that the first two gave. A start of 6 is enough, not 16.

This is a greedy method: take the smallest start that each fight allows, and never look back.

### Cost

One pass adds up the costs and one pass checks the experience, so this is O(n) time. It stores a few numbers, so it is O(1) space.
