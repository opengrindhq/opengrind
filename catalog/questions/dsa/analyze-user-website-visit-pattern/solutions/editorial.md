## Collect each user's patterns, then count users

One user can match the same pattern many times. The question counts users, so those repeats must not add up.

First, what does a user match? Any three of their visits, in time order, spell a pattern. So group the visits by user, then try every way to pick three. The visits arrive in time order, so each user's list is in order too.

### Why counting matches goes wrong

The simplest count adds one for every pick. The picture below does that on the fourth example. Watch the first user, Kim, who opened `blog` three times before `cart`.

<figure data-figure="count-matches"></figure>

Kim alone gives `blog, blog, cart` 3 matches. It ends with 4 and wins, although only two users matched it. `ads, blog, cart` has two users as well, and it comes first in dictionary order.

### One set for each user

The fix is to give each user a set, a collection that keeps one copy of each item. However many picks spell the same pattern, the set holds it once.

The picture below goes through every pick. Watch for the crosses: each is a repeat that the set stops.

<figure data-figure="pick-three"></figure>

Ann and Bob both hold `ads, blog, cart`. That is not a repeat, because each user has a separate set.

Now each user adds one to the total of every pattern in their set. A hash map, a table from key to value, keeps the totals.

<figure data-figure="count-users"></figure>

### The most users, then the tie

Find the largest total first. Then go through the patterns with that total and keep the one that comes first in dictionary order.

<figure data-figure="break-tie"></figure>

A tie must not go to whichever pattern was found first. On `lex-tie-two-users`, `m, n, o` is found before `a, b, c`, and both have one user. The answer is `a, b, c`.

### Why it's correct

Every pick of three is tried, so no pattern a user matches is missed. Picks may skip visits, which allows other pages in between. Each user adds at most one to a pattern, so a total is exactly its number of different users.

### Cost

A user with `m` visits has `m(m-1)(m-2)/6` picks. The work is largest when one user made all `n` visits, so the time is O(n³). With `n = 50` that is 19,600 picks, which is small. The C++ code keeps its patterns in sorted order, which adds a log factor.

Every pick may spell a different pattern, so the sets and the totals take O(n³) space.
