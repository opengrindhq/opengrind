## Track live links, then count

An event doesn't always do what it says. A `CONNECT` may repeat a link that is already there. A `DISCONNECT` may remove a link that never was.

### Counting events goes wrong

The tempting way keeps one number for each user. Add one to both users at a `CONNECT`, and take one away from both at a `DISCONNECT`.

The picture below tries this on the fourth example, where `n` is 2. Watch the two red rows, the events that change no link.

<figure data-figure="event-counts"></figure>

This version puts ana among the users with 2 links or more, but ana has only one link. A number can't tell us whether an event changes anything. To know that, we need to know which pairs are linked right now.

### Keep the links themselves

So keep every live link in a set, a collection that holds each value once. Adding a link that is already in the set changes nothing. Removing one that isn't there changes nothing either. Those are exactly the rules of the log.

One thing could still fool the set. The log may write the same pair as ana, ben or as ben, ana. So always store the two names in alphabetical order. Then each pair has one form, whichever way the event wrote it.

The picture below reads the same log this way. Compare the links before and after each event, and watch what the orange events do.

<figure data-figure="replay"></figure>

The users are kept too, from the first time each one is named. That matters for eve. The only event with eve removes a link that isn't there, yet eve must be in the answer.

### Count once, at the end

Only the links left after the last event matter. Each belongs to two users, so go through the set once and add one to both.

The counts sit in a hash map, which stores a value under a key and finds it again in about one step. Here the key is the user's name. Every user named in the log starts there at zero.

<figure data-figure="tally"></figure>

Now each user goes in one of the two lists.

<figure data-figure="split"></figure>

### Why it's correct

After each event, the set holds exactly the pairs that are linked at that moment. It starts empty, and every event changes it just as the rules say. So at the end it holds the final links, each one once. Every link then adds one to each of its two users and to nobody else.

The boundary is easy to get wrong. A user with exactly `n` links belongs in the second list. In `exact-threshold`, user a has 2 links and `n` is 2. Testing `count <= n` for the first list puts a on the wrong side.

### Cost

Let `e` be the number of events and `u` the number of users. Each event takes about one step to update the set. The set ends with at most `e` links to count, and then there are `u` users to split. That is O(e + u) time. The set and the counts take O(e + u) space.

The C++ code uses a set and a map that keep their items in order. Each step there takes O(log e), so its total is O(e log e).
