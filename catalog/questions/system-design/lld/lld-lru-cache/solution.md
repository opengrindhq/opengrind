## The question {#question}

Design a cache for the till of a small shop. Asking the office for a price takes a moment, so the till keeps the last few prices in memory and looks there first. It has room for a fixed number. When it's full and a new price arrives, it drops the one that has gone unused the longest.

{{figure: till}}

We'll follow one till, in Farah's shop. Nila works it, and it has room for three prices. That store is the till's **cache**: a small, quick place for answers that are slow to fetch.

Nila scans tea, milk and rice, then tea again. Now there's soap on the belt. Soap is a fourth price, so one of the three has to go.

Here's one problem to keep in mind. It's noon, and the till holds tea, milk and rice. Tea came in first, and it was also read last. Farah flips a switch: from now on, drop the price that has been in the longest.

{{figure: switch-at-noon}}

Then soap is scanned. Which price should go? And how can the till know, when all morning it only cared who was used last? Step 6 answers it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What are the keys and values? What does a missing key give? | Text, and whole numbers that are never negative. A missing key gives -1, and changes nothing. |
| Is the limit a number of entries, or of bytes? | Entries, set when the cache is made. Zero or less means it stores nothing. |
| It's full and a new key arrives. Which entry goes? | The one whose last use is the oldest. Exactly one goes. |
| What counts as a use? | A get that finds its key, and a put. Two other calls only look: `has` and `recent_keys`. |
| What does a put do for a key that's already there? | It replaces the value and counts as a use. Nothing is dropped. |
| Will the rule for dropping change? | Yes. A second one, "fifo", drops the entry that was added earliest. It can be switched on while the cache is full. |
| How many entries, and how often are they read? | Up to hundreds of thousands, read all the time. A call mustn't search through them. |
| Can two calls run at the same moment? | Design for one call at a time. Then be ready to say what breaks with two. |

That gives us five things to build.

- Store a price under a name, and find it again.
- Never hold more than the capacity, the most entries allowed.
- List what's stored, newest use first.
- Switch the rule for dropping at any time.
- Count how often a look-up found its key, and how often something was dropped.

We also make two promises. No put or get searches through the entries. And a new rule that reads what we already keep is one new class, plus the line that adds its name.

We leave out asking the office. The till does that after a miss, a look-up that finds nothing, and puts the answer in. Prices that go out of date, and two calls at once, come back in Go deeper.

## Step 1: Remember each price in a map {#one-map}

Nila scans the same tea again, and the customer waits again. Nothing remembers a price, so every scan asks the office.

> Think first: The till is asked for the price of a paper bag, and the answer is 0. How does your code know that isn't "missing"?

Start with a map: a table that finds a value by its key without searching. Here the key is a name, such as tea, and the value is its price. A class called Cache holds the map.

The task also talks of entries. An entry is only a name and a price, with no work to do, so a row in the map is enough.

The task fixes the name callers use, LruCache. Our code keeps the work in Cache, behind it.

A name that isn't stored gives -1. A paper bag is stored, at 0. It's tempting to fetch the price, see the 0, and call it missing.

{{figure: bag}}

Then every paper bag would go back to the office. In {{fig:bag}}, 0 is a price, and bread has no row at all. So ask the map whether the key is there, never what the value looks like.

{{code: Cache.has}}

Python makes this mistake easy to write: `if price:` is false for a 0.

A second tea is now found at once. But the map only grows, and a fourth price is on the belt.

## Step 2: Make room before you add {#make-room}

Nila scans soap with tea, milk and rice already in. The map takes it, and a till with room for three holds four.

> Think first: The cache is full. One put is for soap, which is new, and one is for milk, which is stored. What does each one do?

A new key at a full cache drops exactly one entry. That's an **eviction**: dropping an entry to make room for a new one.

A map can't say which one to drop, since it keeps no order. So keep a list of the names beside it, in the order they came, and drop the one at the front.

We could drop it before soap goes in, or after.

{{figure: full}}

After is worse. For a moment the till holds one more than we promised. And soap is now on the list too, so it could be picked itself. Choose first, then add.

Not every put needs room. Say milk is marked down to 20. Its price changes, and all three stay. Dropping one here would lose tea for nothing.

So a put works in this order.

1. If the capacity is 0 or less, do nothing.
2. If the key is already stored, replace its value and stop.
3. If the cache is full, drop one entry.
4. Add the new key, at the back of the list.

{{figure: typed}}

In {{fig:typed}}, milk leaves at the second question. Soap goes all the way, and tea, at the front of the list, is dropped for it.

Now there are two structures to keep in step. A dropped key must leave both, or the list will name it again later.

And look which price went: tea, which Nila scanned a moment ago. The next customer is holding some.

## Step 3: Let a look-up count as a use {#last-use}

So the next customer waits for tea's price. We dropped the one the till needed most.

{{figure: tea-or-milk@arrival}}

> Think first: Tea came in first and was just scanned. Soap arrives. Which price should go, and what must a get do to make that happen?

Our list remembers who came first. We want to know who has gone unused the longest.

So change what the order means: a get that finds its key moves that name to the back. So does every put. A get that finds nothing moves nothing.

Here are the same five calls, kept both ways.

{{figure: tea-or-milk}}

By last use, the get sends tea to the back. So milk goes, and the next tea is found.

The front of the list is now always the one whose last use is the oldest. That's the rule the task is named after. LRU is short for "least recently used".

It's tempting to move the name only on a put, since a get "changes nothing". But tea is put once and read all day. It would look unused, and go first.

So a get is no longer only a read. Some callers only want to look, such as a screen that lists what the till holds. That's why `has` and `recent_keys` move nothing.

{{figure: look}}

In {{fig:look}}, a get of tea means milk goes next. After `has`, the order hasn't moved, so it's tea.

Our list is `byUse` in the code, or `by_use` in Python. To give the newest first, read it from the back.

{{code: Cache.recentKeys}}

There's a cost: every look-up that finds its key now writes as well. That matters once two tills share a cache, in Go deeper.

And moving tea means finding it in the list first. With three names, nobody notices.

## Step 4: Move a name without searching for it {#no-search}

On a busy website, walking the list can't keep up. Farah's shop belongs to a chain, and the chain's website uses our class too. It keeps {{prices_kept}} in memory.

It builds {{pages_per_s}}, with {{prices_per_page}} on each, so its cache takes {{looks_per_s}}.

Each of those must find a name in the list, starting from the front. If the look-ups fall evenly, the name is about halfway along, after {{names_per_look}}. Searching from the back would help a name read moments ago. A name in the middle is still a long walk, and every call shares this one list.

{{figure: walk}}

Multiply the two, and the cache reads {{names_per_s}} just to find its place. A core is the part of a processor that runs one thing at a time. Say one core reads along a list at {{core_names_per_s}}. It can't keep up, and it still has pages to build.

> Think first: Tea is somewhere in the middle of a very long order, and it was just read. How do you get it to the back without walking there?

Two things are slow in a plain list: finding a name, and closing the gap it leaves.

For the gap, use a **doubly linked list**: a list where each name knows the one before it and the one after. Taking tea out joins its two neighbours to each other, and touches nobody else.

That alone still leaves the walk. So add a map from each name to its place in the list.

{{figure: relink}}

In {{fig:relink}}, the map gives tea's place at once. Jam and eggs are joined to each other, and tea goes on after rice. That's a few steps on average, however many names there are, and taking the one at the front is just as quick.

| Option | Verdict |
|---|---|
| A plain list of names | Breaks: every move walks the list, and one core can't keep up |
| The time of last use, kept beside each value | Moves the work: a get is quick, but each drop must look at every entry for the oldest time |
| A linked list, with a map into it | Our pick: a get, a put and a drop each take a few steps |

Libraries ship the pair as one thing. Java has LinkedHashSet. A set holds each name once, and this one also remembers the order they went in. Python has OrderedDict, a map that remembers order, and we use only its keys.

So `byUse` is now one of these. Say what's inside it, then use it. Go deeper shows how to write the links yourself.

{{code: Cache.touch}}

Java's set has no call that moves a name, and adding one it already holds leaves it where it was. So take it out, then add it again.

It takes more memory: each name now carries two links and a place in a second map.

Everything is quick now. But a price that's read all day is never dropped, even when it's wrong.

## Step 5: Let a rule name the one to drop {#name-one}

Farah raised tea to 45 in the office this morning, and the till still charges 40. The office can't reach into the till's memory. And the till asks again only for a price it has dropped, which tea never is.

So she wants another rule: drop the price that has been in the longest. It sets no time limit, but even a busy price is dropped after a few new ones, and asked for again. And she wants a switch, to turn the rule on while the till is running.

> Think first: Farah wants a second way to choose, and wants to switch while the till is full. What is the smallest part you could swap?

Today the choice is one line inside put: take the front. Between two rules, only one thing differs, the name that comes back. {{fig:rule-places}} tries three homes for that line.

{{figure: rule-places}}

| Option | Verdict |
|---|---|
| An `if` inside put for each rule | Fine for two, but every new rule opens the method that also stores and replaces |
| A subclass for each rule, a Cache class with one method changed | Breaks: a full cache can't turn into another class at noon, and a new one starts empty |
| A rule that names one key, in a class of its own | Our pick |

So the choice becomes a small class with one method, `victim`. It reads an order and returns a name. Put asks whichever rule is in use.

Policy is the interface: a type that lists the methods every rule must have. LeastRecentlyUsed is the rule we already had.

Who takes the price out? The rule could, since it knows the name.

{{figure: half-removed}}

But the rule holds the order, not the map. In {{fig:half-removed}} milk has left the order, but its price is still in the map. Nothing names milk any more, so it would sit there for good.

So the rule only names, and the cache removes. One method, `drop`, takes the key out of everything.

Swapping one small class for another with the same method is the **strategy pattern**.

{{figure: map@name-one}}

That's one more class and an interface. And the rule is handed the cache's own order, so "it only reads" is an agreement. To enforce it, hand over a wrapper that lets a rule look at the order but not change it.

A second rule now has a place to go. But "longest in" has nothing to read: step 3 stopped keeping who came in first.

## Step 6: Keep both orders all the time {#both-orders}

This is the problem from the start. It's noon, and Farah flips the switch. The only order we have is by use: milk, rice, tea. Nothing in it says that tea came in first.

> Think first: It's noon, the cache is full, and the rule is switched. What must the cache have been keeping all morning?

A rule can only read what was already written down. So the cache keeps two orders over the same names, all day, whichever rule is on. One is by last use, and the other is by arrival.

{{figure: two-orders}}

Each rule reads the front of its own order. So in {{fig:two-orders}}, with Farah's rule on, it's tea that goes when soap arrives.

| Option | Verdict |
|---|---|
| Start the order of arrival when the rule is switched on | Breaks: at noon it starts empty, and the arrivals are already lost |
| Let each rule keep its own order | Can work, but every rule must be told of every put, get and drop, even while it's switched off |
| The cache keeps both, always | Our pick |

Each call treats the two orders differently.

{{figure: key-life}}

In {{fig:key-life}}, a new key joins the back of both, and a dropped key leaves both. A get that finds its key, or a put on a stored one, moves it in the order of use only. A new price isn't a new arrival.

The cache hands both orders to `victim`.

{{code: Policy}}

{{code: LeastRecentlyUsed}}

The second rule is one line too. Its name is "fifo", short for "first in, first out".

{{code: FirstInFirstOut}}

Removing now covers three places, still in one method.

{{code: Cache.drop}}

The cache keeps its rules by name, so switching is one look-up. Nothing stored moves, and the new rule is first asked at the next drop. A name it doesn't know gives false and changes nothing.

{{code: Cache.setPolicy}}

{{figure: map@both-orders}}

Each key now takes one more linked entry, kept even if nobody ever switches. And `victim` had to take a second order, so the first rule was opened too. Go deeper has a rule where that becomes too much.

We have two orders, two rules and a switch, and nobody has run them together.

## Step 7: Run the noon switch by hand {#noon}

There are two easy mistakes with the new rule. Neither shows until a price is changed, or comes back after being dropped. An interviewer will say "show me", so run a few calls aloud and find them first.

> Think first: After the switch, milk gets a new price, then soap arrives. Which price goes, and where does milk stand in each order?

Write down both orders after every call, front first.

{{figure: trace}}

Slow down at two of them. The first is milk's new price. It makes milk the newest by use, and leaves its arrival alone. So once soap has pushed tea out, milk is the next to go, though its price was just changed.

The second is tea coming back. The get finds nothing, so the till asks the office, and hears 45. Tea was dropped, so this is a new arrival. It goes to the back of both orders.

After each call, check one thing: the map and both orders hold the same names. If they ever differ, some method forgot one.

Tea's price is right at last. But the till had to wait for it, and milk was dropped on the way. So which rule is better for this shop?

## Step 8: Count whether it helps {#counts}

Farah asks which rule keeps fewer customers waiting, and nobody can tell her. The cache knew every time it helped, and wrote none of it down.

> Think first: How would you find out which rule serves this shop better, and where would you keep that?

Keep three plain numbers in Cache. Each goes up at the one place where its event happens, as {{fig:what-counts}} shows.

{{figure: what-counts}}

A get that finds its key is a hit, and one that doesn't is a miss. A drop to make room is an eviction, whichever rule named the key.

Nothing else counts. `has` and `recent_keys` only look, and a put is no look-up.

That finishes the two main methods. Put makes its checks in step 2's order.

{{code: Cache.get}}

{{code: Cache.put}}

The counts sit on paths that were already there, so no answer changes.

Hits out of all look-ups is the **hit rate**: how often the till didn't have to ask. Here are two short mornings, each under both rules.

{{figure: two-mornings}}

On the first, last use finds one more. On the second, arrival does. So neither rule always wins, and you count on the shop's own scans.

One till runs one rule at a time, and a switch doesn't reset the counts. So run each rule for a day, note the counts at each switch, and subtract. Or feed the same scans to two caches, one under each rule. That's fairer, since both see the same day.

Why not count in a class in front of the cache? It could count hits and misses from get's answers. But a drop shows in no answer, so it would have to repeat the cache's own checks.

The hit rate has a limit. It can't say whether the price the till used was still right, and that's why Farah wanted the second rule.

## The final design {#final}

Those counts were the last piece. Here's the whole cache.

{{figure: map}}

Callers talk to LruCache, which passes each call to Cache. Cache owns the values, the two orders and the counts, and it's the only class that changes them. A Policy reads the two orders and names one key.

Here's a put at a full till, through all of it. The rule in use is by last use.

{{figure: new-price}}

Each class has its own reason to change. A new way to store opens Cache. A rule that reads the two orders is a new class, plus one line that adds its name. One that needs a new fact also changes Cache.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the limit, what counts as a use, what's left out |
| 9 | Steps 1 to 3: the map, making room, moving a name on a get |
| 8 | Step 4: moving it without a search |
| 10 | Steps 5 and 6: the rule, and both orders |
| 5 | Step 7: the noon switch by hand |
| 4 | Step 8: the counts |
| 4 | One more change, usually two callers at once |

Name the map and the linked list early, and say what each is for. Then write `put` in full, since its order of checks is what people get wrong.

If time runs short, speak the counts instead of writing them. Keep the run at noon, because it shows both mistakes.

Then expect a push or two. Go deeper answers the usual ones.

The more senior the job, the more they expect:

{{levels}}

## Recap {#recap}

We started with a map, and let one till full of prices break it.

1. The same wait for the same tea: a map from name to price.
2. A fourth price: drop one, and choose before you add.
3. Tea dropped just after it was read: a get moves its name to the back.
4. A walk along a very long list: links, and a map into them.
5. A second rule, and a switch: a small class that only names a key.
6. A rule that asks about the past: two orders, kept all the time.
7. A price changed and a price come back: both orders, run by hand.
8. Two rules and no way to compare them: three counts, where the events happen.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### Two tills share one cache {#two-tills}

"Many threads share one cache. What breaks, and how do you fix it?"

Farah opens a second till, and Omar works it. Both tills now ask one program in the back office, and that program holds one cache. Each till's call runs on its own thread, one of several lines of work a program can run at the same time.

{{figure: race}}

In {{fig:race}}, Nila's get has found milk, but hasn't moved it yet. Omar's put of soap drops milk, the one at the front. Then Nila's call moves milk to the back.

Java's move is a remove and an add, and the add works even though milk is gone. So milk is back in the order, with no price in the map. Python's `move_to_end` needs the name to be there. It throws, meaning the call stops with an error, and Nila gets no price at all.

{{figure: fourth-price}}

Java's fault hides for a while. Three new prices later, milk reaches the front. The next put asks for a name, hears milk, and has nothing to remove. So it adds the new price anyway, and a cache with room for three holds four.

That's a **race condition**: a result that depends on which of two callers gets there first. Other timings can damage Java's sets themselves, which aren't made for threads.

A lock is something only one thread can hold, while the others wait. Some locks let many readers in together, but that doesn't help here, because our get writes. Python's own global lock doesn't help either: it can switch threads between the check and the move.

So put one plain lock round each whole call. Every call comes in through LruCache, the counts too, so the lock goes there. In Java, `synchronized` takes it for the length of the method. In Python, `with` does.

```java
public synchronized int get(String key) {
    return cache.get(key);
}

public synchronized void put(String key, int value) {
    cache.put(key, value);
}
```

```python
def get(self, key):
    with self.lock:  # threading.Lock(), made in __init__
        return self.cache.get(key)

def put(self, key, value):
    with self.lock:
        self.cache.put(key, value)
```

The other methods take it the same way. The tested code has no lock, since the tests make one call at a time.

{{figure: race-locked}}

In {{fig:race-locked}}, Omar's put waits until milk has moved, and soap drops rice.

Don't hold the lock while the office is asked, or every till waits for that too. Two tills may then miss the same price and both ask.

Usually that's only a wasted wait. But if the price changed in between, the slower till can put the old price over the new one. An end time, as in *Prices that go out of date*, limits how long it stays.

If the lock itself becomes what everyone waits for, split the cache by key into parts, each with its own lock. Then "the oldest" is only the oldest in its part. Say so before you offer it.

### A rule that drops the least used {#least-often}

"Another team wants a policy that drops the entry used least often. What changes?"

{{figure: twist-new-policy}}

This rule needs a fact nobody keeps, how often each key was used. So Cache changes too: it keeps that count all day, like the orders.

Don't add a third argument to `victim`. Hand it one view of everything kept: an object a rule can look at but not change. The two old rules change once, to read from it, and no later rule opens them again. LruCache stays as it is.

Many interviewers have a second design in mind. The cache tells the rule what happens, through `added`, `used` and `removed`, and asks it for a `victim`. Each rule keeps whatever it needs. Then even a rule that needs a new fact is only a new class and its name.

The trouble is the switch at noon. A rule that wasn't told while it was off knows nothing when it comes on. So the cache must tell every rule, even the ones not in use.

If new rules will keep coming, tell the rules. If there are a few, and they read the same facts, ours is less to get wrong.

Either way, a drop mustn't search for the smallest count. Keep the names in groups, one for each count.

{{figure: count-groups}}

A use moves a name up one group. The one to drop is at the front of the lowest group, so the oldest use breaks a tie.

To find that group without a search, keep the lowest count in one number. A new key sets it to one. If a use empties the lowest group, it goes up by one.

The rule has a weak spot: a price scanned all last month stays, long after anyone wants it. Halving every count lets old favourites fade. That pass does touch every name and rebuilds the groups, so do it rarely.

### Any kind of key and value {#any-types}

"The cache must hold any kind of key and value, not just text and numbers. What changes?"

{{figure: twist-any-types}}

Only the types. Cache and LruCache become generic, which means the caller says which types they hold: `Cache<K, V>`. The rules see keys and never values, so they need only the key's type. No logic moves.

The keys get one new duty. A map finds a key by its hash, a number worked out from it, and then by comparing. So two equal keys must give the same hash, and a key must not change while it's stored. If it does, the map looks in the wrong place, and nobody can find the entry.

A miss needs a new answer too. -1 worked because no price is negative, but now it may be a real value. In Java, return an Optional, a box that holds a value or is empty. In Python, None will do if you refuse to store None.

### Prices that go out of date {#old-prices}

"Entries must now expire a set time after they are written. What changes?"

This is the full answer to tea's old price. Farah's rule drops old prices only when new ones arrive. An end time works on a quiet day too.

{{figure: twist-expiry}}

Each value gets an end time beside it, set at every put. The time comes from a Clock, a small class that says what time it is. LruCache's constructor takes it and passes it in, so a test can use a clock it moves by hand. Cache and LruCache change, and both rules stay the same.

A get checks the end time first. If it has passed, the cache drops the entry and answers -1, a miss.

`has` checks it too, so it may now remove something, and is no longer a pure look. `recent_keys` and `size` can still count expired entries, unless they clear those out first.

A full cache should drop an expired entry before it asks a rule for a live one. If every price lasts equally long, the first to expire is the one that was written first. So keep a third order, by last write, and look at its front. The order of arrival won't do, because putting a new price doesn't change it.

Ask if an expired entry counts as an eviction. Our count means "dropped to make room", so leave it out.

Sometimes a caller only wants one price forgotten now. That's a public `remove(key)`, which calls `drop` if the key is stored. It counts no eviction, and neither rule changes.

### Write the linked list yourself {#by-hand}

"No library for the order, please." It takes two small methods.

Start with one order. A node holds a key, a value and two links, one to the node before it and one to the node after. A map goes from each key to its node.

Put a dummy node at each end, `front` and `back`, that holds no key. Then every real node always has two neighbours, and no move is a special case.

{{figure: dummy-ends}}

```java
void unlink(Node node) {
    node.before.after = node.after;
    node.after.before = node.before;
}

void joinBack(Node node) {
    node.before = back.before;
    node.after = back;
    back.before.after = node;
    back.before = node;
}
```

```python
def unlink(self, node):
    node.before.after = node.after
    node.after.before = node.before

def join_back(self, node):
    node.before = self.back.before
    node.after = self.back
    self.back.before.after = node
    self.back.before = node
```

A use is an unlink and a join at the back. A drop unlinks the node after the front dummy. Then it must take that key out of the map, which is why the node keeps its key.

The code above handles one pair of links, and we keep two orders. So give each node two pairs, one for use and one for arrival, and each order its own dummies. One map still finds both places.

A use moves only the first pair. A drop unlinks both, then removes the key.

"Then why do you keep three tables, and not one map to a node?" One map would look each key up once and use less memory. We keep the library's sets because the code is short.

Java's LinkedHashMap can keep its own order of use, and drop the oldest by itself. But it holds one order, and our switch at noon needs two.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each job its own file, since the reviewer opens the file tree first.

- The class the callers use: `solution.py`, or `LruCache.java`.
- The values, the two orders and the counts: `store.py`, or `Cache.java`.
- The rules for dropping: `policies.py`, or `Policy.java`, `LeastRecentlyUsed.java` and `FirstInFirstOut.java`.

{{timeplan}}

Get storing and dropping right first, with the choice already in a class of its own.

Then add the second order and the second rule. In `put`, that changes only the call to `victim` and one line that adds to `byAge`. If it changes more, the split was wrong. The counts come last, and take minutes.

Write a small demo that runs the same scans under both rules, and prints the order after each call. The reviewer runs that first, then asks questions like these.

- "Where would I add a rule?" Write a new class with `victim`, then add its name: in `POLICIES`, or in Cache's constructor in Java. Step 6 says what it can read.
- "Can a rule break the cache?" It's handed the real orders, so yes, if it changes them. Step 5 says how to stop that.
- "Why two classes at the front?" The task names one, and Cache holds the work. Merging them is fine.
- "How do you know the structures agree?" Show the check from step 7, run after every call in a test.
- "Can the counts overflow?" The tests ask for `int`, and at the website's {{looks_per_s}} Java's would run out within days. A busy server would use `long`.

### In an implementation round {#stage-by-stage}

You write the class in the interview, and tests run against it. The work comes in three parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Store and drop** is steps 1 to 4. A put, a get and a drop each take a few steps, whatever the size. Only `recent_keys` goes through every entry, because it lists them all. The tests that catch people:

- a capacity of zero, below zero, and one
- a stored 0, which is not a miss
- a put on a stored key at a full cache, which drops nothing

**Another way to choose** is steps 5 to 7. Watch for these:

- a switch while the cache is full, with the next drop checked at once
- a price replaced under "fifo", which keeps its place by arrival
- a name nobody knows, which changes nothing

**Count what happens** is step 8. A replaced value is no drop, `has` is no look-up, and a put into a cache of no capacity counts nothing.
