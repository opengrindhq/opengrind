## The question {#question}

Ada sells tea online from a shop in Ely. At checkout, her page asks a postage service what a parcel to the buyer's town costs, in pence. The service is slow, and the buyer waits for it.

So her server keeps a few answers in memory, in a cache: a small, fast store that keeps answers so they needn't be fetched again. Ada's has room for three towns.

{{figure: checkout}}

Most orders go to York and Leeds, some to Bath, and now and then one goes to Hull. Ely is local, and posts free. When the cache is full and a fourth town arrives, one town must go: the one used the fewest times.

We'll follow one day of Ada's cache, with the calls numbered in the order she makes them.

Here's one problem to keep in mind. York, Leeds and Bath have each been used twice, and the cache is full. Ely arrives. York went in first, but Leeds was last used longest ago.

Which goes, and how does the cache know without looking at every town? Steps 3, 5 and 6 answer it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What are the keys and the values, and what comes back for a key that isn't there? | Keys are text, here a town: the key is what a value is found by. Values are whole numbers of 0 or more, here pence. A missing key gives -1 and changes nothing. A negative value is refused and changes nothing. Nothing throws. |
| Is the limit a number of entries, and what if it is 0? | A number of entries, its capacity, given when the cache is made. 0 or less holds nothing, so every put is ignored. |
| When it's full and a new key arrives, which entry goes? | The one used the fewest times. If several tie, the one whose last use is oldest. Exactly one goes, and never the new key. |
| What counts as a use? | The put that stores a key, a get that finds it, and a put that replaces its value. A miss and a refused put count nothing. A key that leaves forgets its count. |
| Will callers want to look inside, or change the size? | Yes, later. First a key's count, removing a key and the order the entries would be dropped in. Then changing the limit while the cache runs. |
| How many entries, and how often is it called? | Up to a few hundred thousand, called all the time. No get or put may read every entry. |
| Do several threads call it at once? | The tests make one call at a time. Be ready to say what breaks with two. |

So we build five things.

- Store and find values, and count every use exactly (up to 2,147,483,647 uses of one key in Java).
- Hold no more than the capacity, dropping the least used entry before a new key.
- Show a key's count and the order of dropping, and remove a key.
- Change the capacity while running.
- Keep the choosing of the victim in one part, so a second rule can sit beside it.

Three promises sit above them. No get or put reads every entry: a removal may look through the counts, and only the call that lists every entry reads them all. The same calls always give the same answers, whatever order a library happens to keep. And a refused call changes nothing.

We leave out asking the postage service: the page does that after a miss, and puts the answer in. Other key types, sizes in bytes and saving to disk are out too. Threads, a second rule and expiry come back in Go deeper.

The code on this page is the reference: the tested code, in Java and Python. Where a step says side run, we ran a changed copy of it. The reference has no lock, no disk and no clock, so every claim here holds for one call at a time.

## Step 1: Remember each town's postage in a map {#one-map}

Every checkout asks the postage service, and the buyer waits each time. Even York waits, though it was asked a moment ago.

> Think first: Bath is put at -5 pence, and Hull was never put. What does the cache do with the put, and what do get bath and get hull return?

Start with one class, Cache, holding a map: a table that finds a value by its key without searching. The key is the town, and the value its postage. get returns it, or -1 when the town isn't there.

The task fixes the class callers use, LfuCache. It only passes each call on to Cache, so we show it whole in the final design.

A negative value is no price, so a put of Bath at -5 stores nothing. A capacity of 0 or less holds nothing: side runs with LfuCache(0) and LfuCache(-2) ignore put york 350, then give -1 for get york and 0 for size.

Calls 1 to 8 run the start of Ada's day. York is put at 350 and Leeds at 420. get leeds gives 420, and get york gives 350. get hull gives -1, since Hull was never put. put bath -5 is refused, so get bath gives -1 too, and size says 2.

{{figure: found-or-not}}

{{fig:found-or-not}} shows four of them. Ely is the trap: it posts free, so its value is 0. A get that treated 0 as missing would send every Ely order back to the slow service. So ask the map whether the town is there, never whether its value looks empty.

A small class for each town and its value would have no job yet. It earns its place in step 2, with a count.

{{figure: map@one-map}}

The cost is only memory. But the map only grows, and there's room for three towns. Hull is the third today, and Bath the fourth.

## Step 2: Count the uses and drop the fewest {#make-room}

The map holds no count to say who goes. At call 9, Hull is put, and the cache holds three towns. At call 10, Bath is put, the map takes it, and the cache holds four towns where it has room for three.

> Think first: The cache is full: York and Leeds used twice, Hull once. Bath is put. Then Bath is put again at a new price. What does each put do?

So a new town at a full cache first removes one entry to make room. That is an **eviction**. The task says which entry: the one used the fewest times. So each entry now keeps a count of its uses.

The map's value becomes an Entry: the town, its postage, and its number of uses. `frequency` is the code's name for the count.

{{code: Entry}}

The put that stores a town starts its count at 1. A get that finds it adds 1, and so does a put that replaces its value. A miss and a refused put add nothing.

put now makes its checks in this order.

1. A negative value, or a capacity of 0: do nothing.
2. A town already here: new value, one more use, nothing evicted.
3. A full cache: look at every entry for the lowest count, and evict that one.
4. Store the new town, with 1 use.

{{figure: bath-arrives}}

{{fig:bath-arrives}} runs call 10. Before it, York has 2 uses, Leeds 2 and Hull 1. Bath is new and the cache is full, so put looks at all three. The lowest count is Hull's 1, so Hull is evicted, and then Bath is stored with 1 use. Call 11, get hull, gives -1.

Call 12 puts Bath again, at 390. Its value changes and it has 2 uses. Nothing is evicted: a new price adds no town.

Why choose before storing? The new town has 1 use, the fewest anyone can have. Stored first, it could be its own victim.

{{figure: one-room}}

{{fig:one-room}} shows it in a side run with LfuCache(1). York is put five times and has 5 uses, then Bath arrives. Choosing first evicts York and keeps Bath, as the task asks. Storing first makes Bath the lowest, so Bath evicts itself.

Evicting the town whose last use is oldest is a different rule. In a side run with it, Bath's put evicts Leeds, though Leeds was used twice and Hull once.

{{figure: map@make-room}}

Each put to a full cache now looks at every entry, which nobody notices with three towns. But York, Leeds and Bath now have 2 uses each, and the scan evicts whichever it meets first.

## Step 3: Break a tie by the oldest use {#ties}

At call 13, Ely is put, and York, Leeds and Bath have 2 uses each. A scan of the map in the order towns were stored meets York first, and evicts it. But York was used after Leeds.

> Think first: York, Leeds and Bath have 2 uses each. York went in first; Leeds was last used longest ago. Ely arrives. Which goes, and what must the cache remember to know?

A tie needs a rule, and the task gives one. Among the towns with the lowest count, evict the one whose last use is oldest. Storing counts as a town's first use.

{{figure: three-tied@a}}

"Any of the lowest" won't do. The answer would then hang on the map's own order, which nothing promises, and the same calls could evict different towns. "The one stored first" won't do either: York was stored first, but used after Leeds.

So the cache must know the order of last use. Keep the entries in an **insertion-ordered map**: a map that also remembers the order its keys went in. Every use takes the town out and puts it back, so it moves to the end. The front is then always the oldest last use.

A scan from the front that keeps the first town with the lowest count now follows the rule. A town that leaves takes its count and its place with it.

{{figure: three-tied}}

Trace call 13. In order of last use, the towns are Leeds (used at call 3), York (call 4) and Bath (call 12), each with 2 uses. The scan starts at Leeds and finds nobody lower, so Leeds is evicted. Ely is stored with 1 use, at the end: York, Bath, Ely. Call 14, get leeds, gives -1.

A time of last use on each entry works too, but finding the oldest still compares them all.

{{figure: map@ties}}

There's a cost. A read now writes, since it moves a town in the order. And the scan still looks at every entry.

Cache now stores, counts and chooses. The task also asks how a second way of choosing would fit.

## Step 4: Give the choosing its own class {#rule-apart}

The task asks how a new way of choosing could be added beside this one. Today the choosing is a scan inside put, next to the storing and the counting. A second rule would be a branch through all three.

> Think first: A second way of choosing is coming. What is the smallest part you can make swappable, and which class removes the victim?

Only one thing differs between ways of choosing: which entry leaves. So the choosing gets its own part.

| Option | Verdict |
|---|---|
| An if inside put for each rule | Works at a cost: each new rule opens the method that also stores |
| A subclass of the cache for each rule | Works at a cost: each overrides put, so storing and choosing still share a class |
| A policy that is told about every use and names the victim, and a cache that removes it | Our pick |

The part is an eviction policy. Cache holds it behind an **interface**: a list of methods a class promises to have, saying nothing of how they work. Ours is EvictionPolicy.

Cache tells the policy about every store (added), every use (used) and every departure (removed). And it asks one question, victim: who goes next? A fifth method, order, comes in step 7.

Cache keeps the map, the capacity and the storing. It also does the removing, in one method, evict_one. That asks for the victim, deletes it from the map, and tells the policy, which takes the entry out. With both in one place, no policy can do it by half.

{{figure: who-asks}}

{{fig:who-asks}} runs call 13 again through the two classes, with the same answers as before.

A policy that removed the victim itself doesn't own the map, so a town would leave one and stay in the other. A policy that scanned Cache's map would depend on how Cache stores.

LfuPolicy is the rule we have. For now it keeps step 3's insertion-ordered map, does the scan, and adds 1 to an entry's count on each use. Python needs no interface class: Cache calls the methods by name.

get tells the policy about a use.

{{code: Cache.get}}

put makes step 2's checks, and tells the policy each thing it does.

{{code: Cache.put}}

And evict_one, which Python calls `_evict_one`, is the only place a town is evicted.

{{code: Cache.evictOne}}

{{figure: map@rule-apart}}

The cost is one more class, an interface in Java, and a call to the policy on every path. And the count sits on the entry, written by the policy. Go deeper, *A second rule*, says what that costs a second rule.

The policy still scans every entry to find the victim, and Ada's real cache holds a few hundred thousand towns.

## Step 5: Group the towns by their count {#groups}

Every put to a full cache scans all few hundred thousand towns to find one victim. We promised that no get or put reads every entry.

> Think first: York is used again. Where does it go, and which town with 2 uses is now first to leave?

| Option | Verdict |
|---|---|
| Scan every entry | Breaks: a put to a full cache reads a few hundred thousand entries |
| A heap ordered by count, then last use | Works at a cost: a heap, a tree that keeps the smallest on top, has the victim there. But every use changes an entry inside it, and old copies pile up |
| Groups by count, each in order of use | Our pick: a use is one move between two groups, and the victim is a front |

Keep the entries grouped by their count: one insertion-ordered map for each count that has entries, and a plain map from each count to its group. A group of entries with one count is often called a **frequency bucket**.

From here on we write the groups lowest count first, each front first. So "1: ely | 2: york, bath" means Ely alone has 1 use, and York and Bath have 2, with York in front.

A new town joins the end of group 1. A use takes the entry out of its group and puts it at the end of the next group up. A group left empty is dropped.

Each group stays in order of last use by itself. An entry joins a group at the moment of a use, so whoever joined earlier was used earlier. The victim is the front of the lowest group, and ties need no rule of their own.

{{figure: york-moves@before}}

Trace call 15. So far: 1: ely | 2: york, bath. get york returns 350. York leaves group 2 and starts group 3: 1: ely | 2: bath | 3: york. The next victim is Ely, the front of group 1. And within group 2, Bath is now first.

{{figure: york-moves}}

Taking an entry out is its own small method, which Python calls `_take_out`. A group left empty goes with it.

{{code: LfuPolicy.takeOut}}

Only LfuPolicy changed. Cache and its calls are as they were.

One list of every town, sorted by count, would make each use walk past every town with its new count.

{{figure: map@groups}}

There's a cost left. Finding the lowest group still means looking at every count that has a group: fewer than the entries, but nothing keeps them few. And when the only member of the lowest group is used, that group is gone.

## Step 6: Remember the lowest count {#lowest}

At call 16, Ely is read, and it was alone in group 1. Ely moves up, group 1 is gone, and the next victim needs a look at every count again.

> Think first: Ely was the only town with 1 use, and it's read. What is the lowest count now, and how do you know without looking?

Keep the lowest count that has a group in one number. Then keep it right in the calls that change it.

- A new town always comes in at 1, the least any town can have. So added sets the lowest to 1.
- A use moves one entry from its count to the next. If that count was the lowest and its group is now empty, the lowest is one more, where the entry just went.
- An eviction is always followed by the new town's added, which sets it to 1.

In the design so far, neither get nor put searches.

{{figure: ely-moves@read}}

Trace it. So far: 1: ely | 2: bath | 3: york, and the lowest is 1. Call 16, get ely, returns 0. Group 1 is empty and goes: 2: bath, ely | 3: york. The lowest was 1 and its group is gone, so it becomes 2.

Call 17 puts Leeds at 450. The cache is full, so Bath, the front of group 2, is evicted, and Leeds comes in at 1: 1: leeds | 2: ely | 3: york. Call 18 puts Hull at 460. Leeds, alone at 1, is evicted, and Hull comes in at 1. The lowest is 1.

{{figure: ely-moves}}

The task asks about one key updated many times in a row. A side run with LfuCache(1) puts York five times. Each put empties York's group and starts the next, so the lowest climbs with it, up to 5.

added puts a new entry at the end of group 1.

{{code: LfuPolicy.added}}

used moves the entry up one group, and repairs the lowest in its last two lines.

{{code: LfuPolicy.used}}

victim reads the front of the group the number names, and changes nothing. With no entries, it returns nothing.

{{code: LfuPolicy.victim}}

What if you lowered the number when a new town comes in, and never raised it? A side run takes out used's repair. After Ely moves up, the lowest still says 1. Call 17 then looks for its victim in group 1, which is gone, and throws.

Looking at every count again would be right, but it is the search we were removing.

{{figure: map@lowest}}

One number now has to be right on every path. If it names a group that's gone, the next victim is looked up in nothing. get and put are done, but Ada can't see a town's count yet, or who goes next.

## Step 7: Look inside without using {#look-inside}

Ada wants to see how often each town is asked for, and who would go next, without changing what the cache will do.

> Think first: York has 3 uses and Ely 2. Ely is read. In what order would they go?

There are two ways to look, and neither is a use. frequency returns an entry's count from Cache's map. A town that isn't there gives 0, and that includes one that was evicted.

{{code: Cache.frequency}}

eviction_order lists every town in the order they would go, one after another, with no new uses between. That's the groups from the lowest count up, each from front to back. The groups sit in a plain map by count, which keeps no order of its own, so the counts are sorted first. Cache's order only passes the call to the policy.

{{code: LfuPolicy.order}}

Neither call tells the policy about a use, so nothing moves.

{{figure: read-out@before}}

Trace it. So far: 1: hull | 2: ely | 3: york. Calls 19 to 21 ask frequency: York 3, Leeds 0 (evicted at call 18), Ely 2. Call 22, eviction_order, gives hull, ely, york.

Call 23 is get ely, a real use. It returns 0, and Ely joins group 3 behind York. Call 24, eviction_order, now gives hull, york, ely.

{{figure: read-out}}

If frequency counted as a use, looking would change who goes next.

You might keep the groups in a map sorted by count, so listing needs no sort. But every new group is then a sorted insert, on the path of a use.

{{figure: map@look-inside}}

That sort has a cost: eviction_order reads every town. With a few hundred thousand towns, that's fine for a look Ada makes now and then, and too slow for the path of every put. Then Ada stops posting to Hull, and nothing can take a town out yet.

## Step 8: Remove a town by hand {#remove}

Ada stops posting to Hull. Its postage must leave the cache now, not whenever it happens to be evicted.

> Think first: Hull, the only town with 1 use, is removed. Then Leeds is put. Is anything evicted, and what count does Leeds start with?

remove takes the town out of Cache's map and tells the policy removed, which takes the entry out. Those are the same two steps as an eviction. It returns true, and a town that isn't there gives false.

{{code: Cache.remove}}

Deleting from the map alone isn't enough: the policy would still hold Hull, and the next victim would be a town that isn't stored.

The place is free, so the next new town evicts nothing. The count goes too, so a town that comes back starts again at 1, behind towns used since.

{{figure: hull-leaves@before}}

Trace it. So far: 1: hull | 3: york, ely, and the lowest is 1. Call 25, remove hull, returns true, and group 1 goes. In the design so far, the lowest count still says 1. Call 26, remove hull again, returns false. frequency hull gives 0, and size says 2.

Nothing reads the lowest yet. put evicts nothing while there's room, and the next new town sets it to 1. Call 29 puts Leeds at 450 and evicts nothing. Leeds comes in at 1, and the lowest is right again. Call 30, eviction_order, gives leeds, york, ely.

{{figure: hull-leaves}}

To say it plainly: the reference already holds step 10's repair, so its lowest says 3 after call 25. Steps 8 and 9 tell the design without it, because that's where the fault shows.

{{fig:key-life}} sums up what each call does to one town's count.

{{figure: key-life}}

{{figure: map@remove}}

A removal can leave the lowest count naming an empty group. Today a new town always comes in before anything asks. A call that asks for victims with no new town between them would trip on it.

## Step 9: Shrink the cache at night {#shrink}

At night, Ada's server needs memory back. The cache must hold fewer towns while it keeps running.

> Think first: The cache holds Leeds with 1 use, and York and Ely with 3. It shrinks to 2. Which town goes, and in the design so far, what does the lowest count still say?

set_capacity changes the capacity. Then, while the size is above it, it evicts one entry at a time, and returns the towns in the order they went. It uses the same evict_one a full put uses, so a shrink evicts by the same rule as a put.

{{code: Cache.resize}}

Growing evicts nothing. A negative capacity changes nothing, and 0 holds nothing, as at the start. Counts and places are kept, so the order is as it was.

Emptying the cache and refilling it would lose every count. Evicting the towns stored last would break the rule: Leeds goes because it has the fewest uses.

{{figure: night}}

Trace call 31, set_capacity(2). So far: 1: leeds | 3: york, ely, and the lowest is 1. Leeds is evicted, and the call returns leeds.

Group 1 is gone, and no new town comes after it. So in the design so far, the lowest still says 1. The reference, with the next step's repair, says 3.

Call 32, set_capacity(-1), changes nothing and returns an empty list. frequency york gives 3, and eviction_order gives york, ely.

{{figure: map@shrink}}

A shrink is a loop of evictions with no new town between them: the very call step 8 warned about. The lowest count says 1, and no town has 1 use.

## Step 10: Find the lowest again after a removal {#lowest-again}

Call 35 is set_capacity(1). The policy is asked for a victim, looks in group 1, and finds no group there. In a side run without the repair, Python throws KeyError and Java a NullPointerException: each language's error for a lookup that finds nothing.

> Think first: A shrink has just evicted Leeds, the only town with 1 use. York and Ely have 3. Why can't the lowest simply become 2, and what does it become?

{{figure: second-victim@a}}

When an entry leaves, and its group was the lowest and is now empty, the lowest must be found again. It isn't one more, as after a use. The entry left; it didn't move up. And the next count up may be any number: here there's no group 2, only group 3.

So look at the counts that still have a group, and take the smallest. When the cache is empty, it's 0.

{{code: LfuPolicy.removed}}

This is the one place a get, put, remove or shrink searches. It lives in removed, so remove, a shrink and a put's eviction all keep the number right. A fix in set_capacity would leave remove without one.

{{figure: second-victim}}

Trace it with the reference. So far: 3: york, ely. Call 31's eviction of Leeds already set the lowest to 3. Call 35, set_capacity(1), evicts York, the front of group 3, and returns york. Call 36, eviction_order, gives ely.

Call 37, set_capacity(3), evicts nothing. Call 38 puts Bath at 380: 1: bath | 3: ely. Call 40, set_capacity(0), evicts bath, then ely. After Bath, group 1 is gone and the smallest count left is 3, so the second eviction finds Ely. Call 41, put york 360, changes nothing, and size is 0.

The search looks at each count that has a group, usually far fewer than the entries. In the worst case it is as many: a few hundred thousand towns, each with a different count.

It runs on remove and on a shrink. It also runs on a put's eviction of a town alone in its group, where the new town's added sets 1 straight after anyway. Go deeper, *Write the linked lists yourself*, removes it.

{{figure: map@lowest-again}}

Nothing is left open. This is the final design.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the left. LfuCache only passes calls on. Cache owns the entries and the capacity, and evicts in one method. Entry is a town, its postage and its count. EvictionPolicy is the five methods any rule must have. LfuPolicy is ours: groups by count, each in order of last use, and the lowest count.

{{code: LfuCache}}

Here's one put through all of it, call 18. The cache holds Leeds with 1 use, Ely with 2 and York with 3, and the lowest count is 1.

{{figure: hull-arrives}}

A new check on what comes in opens Cache. A new way of choosing is a new policy, though it also touches LfuCache and the count.

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: keys and values, what counts as a use, ties, what's left out |
| 10 | Steps 1 to 3: the map, the counts, the tie |
| 5 | Step 4: the choosing in its own class |
| 10 | Steps 5 and 6: groups and the lowest count |
| 5 | Steps 7 and 8: looking and removing |
| 7 | Steps 9 and 10: the shrink, and the lowest found again |
| 3 | A push or two |

Say early that ties go to the oldest last use, and that storing counts as a use. Write used and removed in full, since people get those two wrong. Then trace a small case aloud, with the groups and the lowest count after each call.

If time runs short, speak the shrink, but keep the lowest count's two repairs. The usual pushes are a second rule, expiry, sizes, and two threads at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one map, and let Ada's day break it.

1. Every checkout waited: a map from town to postage.
2. Bath at a full cache: a count on each entry, and the fewest uses evicted before storing.
3. Three towns tied: the oldest last use, from an insertion-ordered map.
4. A second rule to come: the choosing in its own class, told about every use.
5. A few hundred thousand towns: groups by count, with the victim at a front.
6. Ely's group emptied: the lowest count, kept in one number.
7. Ada wanted to look: frequency and eviction_order, neither a use.
8. Hull removed: the map and the policy, as in an eviction.
9. A smaller cache at night: evict_one in a loop.
10. A shrink after an emptied group: the lowest found again among the counts.

Step 4's shape has a name worth saying in an interview, the strategy pattern: rules with the same methods in classes of their own, so one can be swapped for another.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A second rule: the oldest use goes {#other-rule}

"Some callers want the town used longest ago to go, whatever its count. How do you offer both?"

{{figure: twist-other-rule}}

The new rule is a new policy. It keeps one insertion-ordered map of the entries. A use moves the town to the end, and the victim is the front.

Two other things change. LfuCache builds Cache with LfuPolicy, so it must learn to build it with the other one. And the count lives on Entry but is written only by LfuPolicy's used.

A side run put the new policy behind the same Cache, on calls 1 to 20. Bath's put evicts Leeds, and Ely's put evicts York. And frequency says 1 for every town, since nothing adds to the count. So move the count into Cache, which adds 1 on every use whatever the rule, or have each rule keep its own.

### Postage that goes out of date {#out-of-date}

"Postage prices change. Each town should expire after a set time. Where does that go?"

{{figure: twist-expiry}}

Time comes in as a whole number on each call, never from a clock, so a test still has one right answer. An Entry keeps its end time.

get treats an expired town as missing, and counts nothing. It takes the town out by remove's path, the map and then removed, so no group keeps it. A full put first removes expired towns, before it asks the policy. Finding them without a scan needs a second order, by end time, such as a heap.

### Entries that take more room {#bigger-towns}

"Entries now have sizes, and the cache holds a total size, not a number of towns. What changes?"

{{figure: twist-weights}}

put calls evict_one in a loop until the new entry fits, as a shrink does. A new price that makes York bigger must never pick York itself as a victim, so take it out of the running first. An entry bigger than the whole cache is refused and changes nothing. Entry, Cache.put and size change, and the policy stays as it is.

### Two checkouts at once {#two-checkouts}

Two buyers check out at once, on two threads. A side run starts after call 17, at 1: leeds | 2: ely | 3: york, and interleaves two puts, Hull and Bath, by hand.

{{figure: race}}

Both ask victim, and both hear Leeds. Hull's put deletes Leeds and stores Hull. Bath's put deletes Leeds again, and Python throws KeyError (we ran it in Python only). Asking for the victim and deleting it must be one atomic step.

A get moves an entry between groups, so it writes too, and letting readers in together isn't enough.

So take a lock: something only one caller can hold at a time, while the others wait. All the state sits in one Cache, and each call is one pass through it, so one lock round each public call of Cache covers this design.

```java
private final Object lock = new Object();

int get(String key) {
    synchronized (lock) {
        Entry entry = entries.get(key);
        if (entry == null) {
            return -1;
        }
        policy.used(entry);
        return entry.value;
    }
}
```

```python
def get(self, key):
    with self.lock:  # threading.Lock(), made in __init__
        entry = self.entries.get(key)
        if entry is None:
            return -1
        self.policy.used(entry)
        return entry.value
```

Every other public method takes the same lock. The tests make one call at a time, so the reference leaves it out.

{{figure: race-locked}}

With the lock, Bath's put waits for Hull's. Then it hears Hull, alone at 1, and evicts it.

Calls to one cache now go one at a time. If that's too slow, split the towns into shards: several caches, each holding part of the towns with its own lock. Each shard then evicts its own least used town, not the least used of all.

### Write the linked lists yourself {#linked-groups}

Some interviewers take the library's insertion-ordered map off the table. Then you build it.

{{figure: linked}}

Each entry becomes a node with two links, to the one before and the one after. Each count gets a doubly linked list of its nodes, and a map from town to node finds any node without a search. The groups are linked to each other in count order too.

Then the count after an emptied group is its neighbour, so removed needs no search. Every call but eviction_order and set_capacity, which pays per town evicted, takes a few steps on average. The price is more code to get wrong, since every move mends several links.

### A favourite that never leaves {#old-favourites}

Counts only grow, up to 2,147,483,647 uses of one key in Java. A town asked for all December keeps its place in a quiet January, while new towns start at 1 and push each other out.

{{figure: churn}}

A side run from call 18 shows it. Bath evicts Hull, Leeds evicts Bath, and Bath evicts Leeds, while Ely and York stay.

Two fixes are common: halve every count now and then, or count only recent uses. Either is a new rule with new answers, so the tests would change too.

### In a machine coding round {#coding-round}

One file for each job, named after the job.

- The class the tests call: `solution.py`, or `LfuCache.java`.
- The entries, the capacity and the evicting: `cache.py`, or `Cache.java`.
- One entry: `models.py`, or `Entry.java`.
- The choosing: `policy.py`, or `EvictionPolicy.java` and `LfuPolicy.java`.

{{timeplan}}

Get get and put right with a scan first, and put the policy apart early. Then add groups and the lowest count, then looking and removing, and the shrink last.

The reviewer asks where a second rule goes (a new policy, plus LfuCache and the count), what each call costs (a few steps on average, a removal that empties the lowest group looks at the counts), and whether a Java count can overflow (yes, after 2,147,483,647 uses of one key; a long holds far more).

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last.

**Store, read and evict** is steps 1 to 6. The tests that catch people are a capacity of 0 and below, a negative value, a replaced value counted as a use, a tie above 1 use, and a new key that must not evict itself.

**Counts, removal and order** is steps 7 and 8. A removed key comes back at 1, and asking changes nothing.

**Changing the capacity** is steps 9 and 10. One case no test tries: a shrink that empties the lowest group and goes on evicting. The tests pass even with step 10's search taken out, so trace calls 31 to 35 yourself.
