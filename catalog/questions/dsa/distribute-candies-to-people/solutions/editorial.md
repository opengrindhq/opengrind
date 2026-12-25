## Hand out one candy at a time

The rule is easy to follow by hand. The hard part is the size of the pile: it can hold a billion candies.

Start with the plainest way. Take one candy, and give it to the person whose turn it is. Count how many candies the current gift has so far. When the gift is complete, move to the next person and make the next gift one bigger.

The picture below hands out 12 candies to 2 people. Watch how many steps in a row go to the same person.

<figure data-figure="one-candy"></figure>

This is correct, because it does just what the rule says. But it takes one step per candy, so O(candies) time. A billion candies need a billion steps, which is too slow. The space is O(num_people), for the answer.

## Take bigger steps

Every candy of a gift goes to the same person. So we can add the whole gift to that person's total in one step.

The picture below fills the same boxes, one gift at a time. Watch the last gift, where the pile runs out.

<figure data-figure="by-gift"></figure>

Each step does four things:

1. The amount is the gift size, or the candies left if that is less.
2. Add the amount to this person's total, and take it from the pile.
3. Make the next gift one bigger.
4. Move to the next person. `(person + 1) % num_people` gives 0 after the last person, because the remainder drops back to 0 there.

### Few gifts, even for a billion candies

The gifts keep growing, so they use up the pile faster and faster. The next picture counts the candies in the first four gifts.

<figure data-figure="few-gifts"></figure>

So `k` gifts use `k × (k + 1) ÷ 2` candies, which is about half of `k × k`. A billion candies make only 44,721 gifts, not a billion steps.

### Why it is correct

One step adds the same candies, to the same person, as that gift's single candies would. So the totals after each gift agree with the first approach. The amount is never more than what is left, so the pile ends at exactly 0. Then the totals add up to `candies`.

If the pile empties before everyone has a turn, the later people keep the 0 they started with. If the last gift fits exactly, nothing is left and the loop stops. With one person, every gift goes to person 0.

### Two near misses

**Starting each round at 1.** Only the person goes back to the front of the row. The gift size must keep growing. The test `fixed-gift-trap` catches this: it returns 3 and 6, not 4 and 5.

<figure data-figure="restart"></figure>

**Giving the last gift in full.** This hands out candies that aren't in the pile. The test `short-last-trap` catches it: the totals add up to 10, from a pile of 8.

<figure data-figure="overshoot"></figure>

### Cost

There is one step per gift, and the number of gifts grows with the square root of the pile. Setting up the answer takes one step per person. So the time is O(sqrt(candies) + num_people), and the space is O(num_people) for the answer.

Following a process step by step like this is called simulation. The saving comes from choosing a bigger step.
