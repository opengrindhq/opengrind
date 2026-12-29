## Count cheeses as you go

Each cheese has a mouse that likes it more, but we can't always give it to that mouse. The first mouse must eat exactly `k`, so taking one cheese means leaving another.

The plainest way is to try every choice of `k` cheeses. With 100 cheeses and `k = 50` that is about 10^29 choices, far too many.

Most of those choices look alike, though. Say some cheeses are already handed out. For the ones still to come, only one thing matters: how many the first mouse has eaten so far. So for each count, keep just the best total.

Take a new cheese and a count `j`. There are two ways to end up there:

- The second mouse eats the cheese. The count was already `j`, so add `reward2` to that total.
- The first mouse eats it. The count was `j - 1`, so add `reward1` to that total.

Keep the larger. The picture below fills one box at a time on the first example.

<figure data-figure="count-table"></figure>

This is dynamic programming: each answer is built from smaller answers already worked out. The code keeps only one row and overwrites it from right to left. Going left to right would read a box that already includes this cheese, and count it twice. On the first example that returns 18, not 11.

There are `n` rows of `k + 1` boxes, so it takes O(n × k) time and O(k) space. With 100,000 cheeses and `k` near 50,000, that is 5 billion boxes. We need a way to pick the cheeses directly.

## Sort by the gain

A tempting shortcut lets the first mouse take the `k` cheeses worth most to it. The picture below tries that on the fourth example.

<figure data-figure="favourites-first"></figure>

The first mouse took a cheese that was worth even more to the second. Its own points don't tell us what to take. We have to compare the two numbers of each cheese.

So start from a plan that is easy to add up: the second mouse eats everything. Now exactly `k` cheeses must switch to the first mouse. Switching cheese `i` changes the total by `reward1[i] - reward2[i]`. Call that its gain. The picture below works out all five.

<figure data-figure="gain-of-a-switch"></figure>

Here is the insight: a switch adds the same gain, whichever other cheeses switch. So the best plan is simply the `k` biggest gains.

Sort the gains from biggest to smallest and add the first `k` to the starting total. Watch the last step below. It loses a point, but the first mouse still needs a third cheese.

<figure data-figure="biggest-gains"></figure>

### Why it is correct

Take any other choice of `k` cheeses. It trades some gains we took for the same number we left out. Every gain left out is no bigger than any gain we took, so the total can't go up. Taking the best option at each step is called a greedy algorithm, and this proof by trading is an exchange argument.

The smallest test that breaks the tempting rule is `switch-trap`: `reward1 = [4, 3]`, `reward2 = [4, 1]`, `k = 1`. The first mouse likes cheese 0 more, but it is worth 4 to either mouse. Taking it gives 4 + 1 = 5. Cheese 1 has a gain of 2, so taking that gives 3 + 4 = 7.

### Cost

Working out the gains is one pass, and the sort takes O(n log n) time. The gains and their sorted copy take O(n) space.
