## The question {#question}

Design a hash map that many threads use at once. A map stores values by key. A thread is one line of work in a program; many run at once, sharing its memory.

It offers put, get and remove, and a way to change a value in one step, so no thread's change is lost. No thread may see a key half-written, threads on different keys shouldn't wait for each other, and the map grows while others read it.

We'll follow one live poll. A server counts votes in one map that all its threads share. Each option is a one-letter key, and its value is its votes. The map starts with 8 buckets and 4 locks. A lock is something only one thread can hold at a time.

{{figure: poll}}

In {{fig:poll}}, look at the chips under the map: option a starts with 5 votes.

1. T1 and T2, two of the server's threads, each take a vote for a at the same moment.
2. Option i joins the poll and lands in the same place as a.
3. The seventh option, f, makes the map too full, so it starts to grow, while the scoreboard, a thread that only reads, shows the counts.

Here's one problem to keep in mind. The table is being swapped for a bigger one, and a helper thread, the Mover, carries entries across from the old table. Just then the scoreboard asks for i, which has 3 votes.

{{figure: mid-move}}

In {{fig:mid-move}}, read the strips from the top. The read looks in the new table: no i yet. The Mover moves it. The read looks in the old table: i has gone. What is the scoreboard told? Step 11 answers it.

Your code is checked by tests: short programs that call one class, StripedMap, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What are keys and values, and how do I know which thread is calling? | A key is a non-empty ASCII string, and a value a whole number from 0 up to 2147483647. Every call that changes the map names its thread. |
| What comes back for a missing key, or for bad input? | -1 for a missing key; a stored 0 is a value. A write with an empty key or a value below 0 gets -3 and changes nothing. Nothing throws. |
| How does a key find its place? | By one fixed hash, the same in every language. A hash is a number made from the key, and a bucket is one slot in the array the map keeps. Start at 0; for each character, times 31 plus its code, keeping the lowest 31 bits so it never goes negative. The bucket is the hash mod the bucket count: mod means the remainder after dividing. |
| Can a thread keep other writers off a key while it works on it? | Yes, with lock_key and unlock_key. Another thread's write gets -2, never a wait. Asking for a held lock gives waiting and a place in a first come, first served queue. Reads never wait. |
| When does the table grow, and who moves the entries? | When a new key makes the keys more than three quarters of the buckets, they double, one resize at a time. Entries move only when migrate is called, a bucket at a time. |
| How big does it get? | A few thousand keys at most, and a handful of threads. |
| Will real threads call the class? | No: the tests make one call at a time, and a thread is a name. Be ready to say what real threads need. |
| Will callers want more operations later? | Yes: put-if-absent and an add in one call (steps 8 and 9), then more, without changing callers that work. |

These are the calls the tests make, named the Python way; Java spells them in camelCase, such as containsKey.

| Call | Takes | Returns; when refused |
|---|---|---|
| new StripedMap | buckets, stripes; below 1 counts as 1 | the map |
| put | thread, key, value | the value it replaced, or -1 if new; -3 for bad input, -2 if another thread holds the key's lock |
| get, contains_key | key | the value, or -1; true or false |
| remove | thread, key | the value it had, or -1; -3 or -2 |
| size, keys | nothing | how many keys; every key, in alphabetical order |
| bucket_of | key | the key's bucket; -1 for an empty key |
| lock_key, unlock_key | thread, key | granted or waiting; the thread now holding the lock, in a list |
| holder, stripe_of | key | who holds the key's lock, and which lock it is |
| bucket_count, pending | nothing | the buckets new keys go in; old buckets still to move |
| migrate | count | how many old buckets it moved |
| put_if_absent | thread, key, value | -1 if it stored, or the value already there; -3 or -2 |
| update_add | thread, key, delta | the new value; -3 or -2 |

No key may be lost or counted twice, during a resize too. We leave out shrinking the table; steps 10 and 11 show real threads as code to read. Walking every entry while others write, entries that expire after a time, and a limit on size are in Go deeper.

## Step 1: Put each key in a bucket {#buckets}

The poll keeps one count for each option, and every vote must find its option's count at once. A list of pairs would be read from the start on every vote, past every other option.

Every character has a code number: a is 97, b is 98, i is 105.

> Think first: a is 97 and i is 105. In a table of 8 buckets, where does each go, and how does get tell them apart?

So keep an array of buckets, numbered from 0. A **hash function** is a fixed rule that turns a key into a number; ours is the scope's, so a one-letter key's number is its code. A longer key mixes its characters: ab is 97 times 31, plus 98, which is 3105. The bucket is that number mod the bucket count.

{{figure: hashing}}

{{fig:hashing}} follows three keys. Look at the last strip. a is 97, and 97 mod 8 is 1. b is 98, bucket 2. i is 105: 13 eights are 104, so i is in bucket 1 too.

One entry per bucket breaks here: i would overwrite a's 5 votes, or have nowhere to go. So a bucket holds a short list of entries, a chain, each a key and its value. A search walks the chain, comparing keys.

{{figure: chain}}

In {{fig:chain}}, look at bucket 1: a, then i. A get of i compares a first, sees it isn't i, and moves on.

Three classes so far. Table is the array, which finds, adds, replaces and removes. Entry is one key and its value. Hashing holds the function, on its own because a key's number belongs to the key, not to a table.

Code is shown in Java and Python, with methods named the Java way.

{{code: Hashing.of}}

{{code: Table.bucketOf}}

{{code: Table.find}}

put returns the value it replaced, or -1 for a new key; no stored value is below 0.

{{code: Table.put}}

{{code: Table.remove}}

For example, put a 5 and put i 3 each return -1, and the chain of bucket 1 is a, i. get b is -1, and put a 6 returns 5.

This is the class map. It grows with each step; look at the newest box.

{{figure: map@buckets}}

The cost: a search walks its key's chain, short while the table has room.

## Step 2: Keep the count above the table {#store}

size and keys answer for the whole map, and we were told the table grows, so these 8 buckets will be replaced. Listed bucket by bucket, the keys come out a, i, b now, and a, b, i in 16 buckets.

> Think first: Where should the count of keys live, given that the table will be swapped for a bigger one?

{{figure: layout-order}}

In {{fig:layout-order}}, look at i. In 8 buckets it shares bucket 1 with a. In 16 it moves to bucket 9, after b: six sixteens are 96, and 105 minus 96 is 9.

So add Store, the owner of the table. It keeps the count of keys as one number. A put adds 1 only for a new key, and a remove takes 1 off only when it found one.

{{code: Store.size}}

keys sorts the keys alphabetically, so the answer never depends on the layout.

Counting by walking every bucket reads the whole table per size call. A count inside Table would belong to a table about to be replaced.

For example, put a 5, i 3 and b 2: size is 3, and keys is a, b, i.

{{figure: map@store}}

The cost: keys sorts on every call, a few thousand keys at most.

Anything can be stored, even a negative count.

## Step 3: Check each call before the data {#checks}

For example, a buggy caller stores -1 for b. The store takes it, so get b says -1, no such key, while size counts b. An empty key goes in just as easily.

> Think first: A caller puts -4 for b. Who should notice, and what comes back?

Put SafeMap in front of the store, to check every call before the data is touched. A put with an empty key or a value below 0, and a remove with an empty key, return -3 and change nothing. A get of an empty key is -1, and contains_key of it is false.

These answers are **sentinel values**: numbers a real value can never be, so -1 means none and -3 means refused. The store sees only allowed calls.

{{code: SafeMap.containsKey}}

{{code: SafeMap.bucketOf}}

{{figure: refusals}}

In {{fig:refusals}}, look at the last column: only allowed calls reach the store. put b 0 returns -1, then get b is 0, since a stored 0 is a value. remove b returns 0, and a second remove returns -1.

Throwing breaks what we were told. Checking inside Store would teach the store the rules, and the lock rules to come too.

The tests call StripedMap, a thin front that passes each call to SafeMap, so callers keep it while the classes behind change.

{{figure: map@checks}}

The cost: every call passes through two more classes.

The map is right for one thread.

## Step 4: Make writers take turns {#take-turns}

a has 5 votes. T1 and T2 each take a vote for a: each reads 5, and each writes back 6. Two votes went in, and the count went up by one.

> Think first: T1 and T2 both read 5 for a and both write back 6. What must T1 hold between its read and its write, and what happens to T2 meanwhile?

{{figure: lost-vote}}

In {{fig:lost-vote}}, look at the last put: it returns 6, T1's vote, and writes 6 over it.

That is a **race condition**: the answer depends on which thread gets where first. A thread that reads a value and then writes it must keep other writers off it in between.

So the map gets a lock, kept by a class named Stripes for a reason step 5 gives. It records who holds the lock, and a queue of threads waiting.

lock_key says granted if the lock was free or this thread held it. Otherwise it says waiting, and the thread joins the queue once, however often it asks. unlock_key by the holder hands the lock to the first in the queue; by anyone else it changes nothing.

{{code: Stripes.acquire}}

{{code: Stripes.release}}

Locks are numbered from 0, so with one lock every key gets lock 0. Before each write, SafeMap asks whether another thread holds the key's lock. If so, the write gets -2 and nothing changes. Bad input is still refused first, and reads never look at the lock.

A real thread can pause until a lock frees up. In the tests, calls come one at a time, so a paused put would stop the whole test, and T1 could never unlock. That is why the write answers -2 at once.

{{code: Stripes.blocked}}

{{code: SafeMap.put}}

{{code: SafeMap.remove}}

{{figure: one-lock}}

{{fig:one-lock}} runs the two votes on a map with one lock, a at 5 and b at 2. Watch the holder column. T1's read of 5 and write of 6 sit inside its turn. unlock_key hands the lock to T2, who reads 6 and writes 7.

Making reads take the lock makes the scoreboard wait for every vote. Refusing T2's lock_key instead of queueing it makes T2 keep asking, and a lucky thread can jump the line.

{{figure: map@take-turns}}

The cost: one lock for the map, so T2's put of b is refused while T1 works on a, though they share nothing.

## Step 5: Give each group of keys its own lock {#stripes}

With one lock, T2's vote for b is refused while T1 holds the lock to work on a. Nothing that T1 reads or writes is b's.

> Think first: T1 holds a's lock. Should T2 be able to write b? And i, whose hash leaves the same remainder as a's?

| Option | Verdict |
|---|---|
| A lock for every key | Works at a cost: a holder and a queue for each of a few thousand keys |
| A lock for every bucket | Breaks: a key's bucket changes when the table doubles, so its lock would change under the holder |
| A fixed number of locks, picked by the hash | Our pick |

That pick is **lock striping**: several locks, each guarding a fixed group of keys, and each lock is a stripe. A key's stripe is its hash mod the stripe count, 4 here. a is 97, and 97 mod 4 is 1; b is 98, stripe 2. Say a, i, b, c, d and e are stored, b with 2 votes.

{{code: Stripes.stripeOf}}

{{figure: stripes}}

In {{fig:stripes}}, look at stripe 1: a, i and e share it, since e is 101, and 101 mod 4 is 1. Then T1 locks a, and the last strip shows T2's calls.

T2's put of b 3 returns 2, because stripe 2 is free. T2's put of i 4 gets -2: 26 fours are 104, so i is in stripe 1. T2's lock_key of i says waiting, and holder of i is T1. When T1 unlocks a, T2 holds stripe 1.

A bucket lock would work until the table doubles; step 7 shows it breaking.

{{figure: map@stripes}}

The cost: keys on one stripe still take turns, as a, i and e do.

The poll keeps adding options, and the table still has 8 buckets.

## Step 6: Start a bigger table when this one fills {#grow}

a, i, b, c, d and e are stored, with 5, 3, 2, 1, 4 and 6 votes: six keys in 8 buckets. Then f is written in, the seventh. The fuller the buckets, the longer the chains every vote walks.

> Think first: f is the seventh key in 8 buckets. What starts, and where do a read of i and a write of c go?

The **load factor** is the number of keys for each bucket. We grow when a new key takes it past three quarters. In whole numbers, the keys times 4 must be more than the buckets times 3.

{{figure: fill}}

In {{fig:fill}}, look at the last row. Six keys give 6 times 4, which is 24, not more than 8 times 3, also 24. Seven give 28, so f starts a resize. Overwriting e adds no key, so it starts nothing.

| Option | Verdict |
|---|---|
| Copy everything to a bigger table, in the put that fills it | Works at a cost: everyone waits for the copy, and the pause grows with the map |
| Keep the old table, start an empty one, and move entries later | Our pick |

Store makes a new, empty table with twice the buckets. Its field current now names the new table, and its field old the one before, kept as it is: that is the swap. Only one resize runs at a time.

{{code: Store.maybeGrow}}

While both exist, get looks in the new table, then the old. put writes the key into the new table and takes it out of the old, so a key lives in one table only, and size stays right. remove takes it from both. keys lists both tables, and bucket_of uses the new one.

{{code: Store.get}}

{{code: Store.put}}

{{code: Store.remove}}

{{code: Store.keys}}

{{figure: two-tables}}

{{fig:two-tables}} shows the map just after f. Look at the old table: all seven keys, f too, and the new one empty. bucket_count is 16, 8 old buckets wait, and size is 7. get i is 3, from the old table. T2's put of c 9 returns 1, the votes c held, and c now sits in the new table.

{{figure: map@grow}}

The cost: for a while there are two tables, and a read of a key that hasn't moved looks twice.

## Step 7: Move the old buckets a few at a time {#move}

8 old buckets wait to be moved, and the old table stays until the last one has. Moving must never make a reader wait, and a test must decide exactly when it happens.

> Think first: The Mover moves buckets 0 and 1 while T1 holds stripe 1. Where is i now, which stripe guards it, and who holds that?

migrate(count) moves up to count whole buckets from the old table, lowest number first. A cursor in Store, a number, remembers the next old bucket to move. On a real server the Mover calls it; in the tests it is just a call. Each entry goes to its own bucket in the new table: a to 1, i to 9.

{{code: Table.take}}

{{code: Store.migrate}}

pending says how many old buckets are left. When the last one moves, the old table is gone.

{{code: Store.pending}}

This is **incremental rehashing**: moving entries into a bigger table a few buckets at a time, so no single call pays for the whole copy.

{{figure: moving}}

{{fig:moving}} follows two moves while T1 holds stripe 1. Look at the row for bucket 1. migrate 2 returns 2, and pending is 6. bucket_of i is now 9, but stripe_of i is still 1, holder of i is still T1, and get i is 3.

A move changes where an entry sits, never its value or its stripe. Using the bucket number as the lock breaks here: T1 holds bucket 1's lock, so T2 would take bucket 9's, and both would write i.

Then migrate 100 returns 6, all that was left, and pending is 0. migrate 1 returns 0. In this model, moving looks at no lock (until step 10).

{{figure: map@move}}

The cost: until the Mover finishes, a read may look twice, and no second resize can start.

Back to the votes.

## Step 8: Add to a count in one call {#one-call}

A vote is four calls: lock_key, get, put, unlock_key. A caller who forgets the lock is back where T1 and T2 were: both read 5 for a, and both write 6.

> Think first: Callers add votes with get then put. What one call would make every vote land, and what must it refuse?

Give callers update_add(thread, key, delta). SafeMap reads, adds and writes inside one call, so in this model no other call falls between the read and the write; step 10 gives the real lock. That is an **atomic operation**: a change that no other thread can see half done.

A missing key counts as 0, so a delta of 0 creates the key with 0. The checks come in order: an empty key is -3, another thread's lock is -2, and a result below 0 or above 2147483647 is -3. A Java int holds at most 2147483647, and one more wraps to a large negative number. So the Java sum is a long, a wider number, checked before it is stored.

{{code: SafeMap.updateAdd}}

{{figure: add-race}}

In {{fig:add-race}}, look at the last cell of each strip. With a at 5, T1's update_add of 1 returns 6 and T2's returns 7, with no lock_key.

For example, the refusals with a at 7 and T1 holding stripe 1:

| Call | Returns | Why |
|---|---|---|
| T2 update_add a 1 | -2 | T1 holds stripe 1 |
| T2 update_add a -100 | -2 | the lock is checked before the range |
| T2 update_add i 1 | -2 | i is in stripe 1 too |
| T1 update_add a -8 | -3 | 7 minus 8 is below 0, and a stays 7 |

At the limit, a key at 2147483646 plus 1 gives 2147483647, and 1 more is -3.

Telling callers to always lock_key first works while every caller remembers.

{{figure: map@one-call}}

The cost: any other read and write still needs lock_key.

Two threads can both see a new option missing.

## Step 9: Add an operation without touching callers {#if-absent}

Option g is new. T1 and T2 each ask contains_key g: false, false. T1 puts 0 and adds its vote, so g is 1. Then T2 puts 0, and T1's vote is gone.

> Think first: Two threads both see g missing and both store 0. What one call fixes it, and which classes does it touch?

That is **check-then-act**: a check, and an act that is right only if the check still holds. The two must be one call.

put_if_absent stores the value only if the key is missing, and returns -1. If the key is there, it changes nothing and returns the stored value, even 0. It has put's refusals, -3 then -2.

{{code: SafeMap.putIfAbsent}}

{{code: StripedMap.putIfAbsent}}

{{figure: first-vote}}

In {{fig:first-vote}}, look at what g ends as in each strip. T1's put_if_absent g 0 returns -1, and its update_add returns 1. T2's put_if_absent g 0 returns 1, and g stays 1.

It is one method on SafeMap, made of the store's get and put, and one line on StripedMap. Store and Table don't change. StripedMap's interface, the set of calls it offers, only grows, so working callers and their tests stay.

A flag on put that says "only if new" costs more: every caller of put passes it.

{{figure: map@if-absent}}

The cost: each new operation repeats the two checks, which a small helper can hold.

Every answer so far assumes one call at a time. On real threads, the Mover and a writer can be in the same bucket at once.

## Step 10: Make each stripe a real lock {#real-writes}

For example, on real threads the Mover has taken bucket 1, a and i, out of the old table, and not yet put them in the new one. T2's put of i 8 runs whole in that gap: it finds no i, answers -1 and counts a new key. Then the Mover puts the old i back.

> Think first: The Mover has taken bucket 1 out of the old table and not yet filled the new one. T2 puts i 8. What does the map end up saying, and what lock stops it?

No test can make this happen. These values come from splitting migrate into its take and its put, and running T2's put between them.

{{figure: lost-write}}

In {{fig:lost-write}}, look at the last line. i was 3 and size 7 before. Now i is still 3, T2's 8 is gone, and size says 8: the 7 stored, plus the 1 T2 counted.

A **critical section** is a stretch of code that only one thread may run at a time, and a lock guards one only if every thread that touches the data takes it. The reference has no real lock: with one call at a time, no other thread could ever want it, so it would test nothing.

> Know first: A condition variable is a place where threads sleep until something becomes true. A thread that waits on it lets go of its lock and sleeps, as one step. Another thread signals it, and the sleeper takes the lock back before going on.

| Option | Verdict |
|---|---|
| One lock around every call on the map | Works at a cost: it is step 4 again, every write waiting for every other |
| One lock per stripe, held from lock_key to unlock_key | Works at a cost: the Mover would wait for any thread holding a stripe across calls |
| A short lock per stripe for each call, beside the holder and the queue | Our pick |

So each stripe gets a guard, a short real lock held inside one call. A write takes its key's guard, checks the holder, changes the store and lets go. update_add and put_if_absent hold it from their read to their write. A thread told waiting now sleeps on the stripe's condition until unlock_key hands the stripe to it.

Each stripe now has two locks. The holder, from lock_key, lasts across calls; the guard lasts one call. The Mover needs only the guard, never the holder's turn.

```java
class Stripe {
    final ReentrantLock guard = new ReentrantLock();
    final Condition handed = guard.newCondition();
    String holder;
    final ArrayDeque<String> waiting = new ArrayDeque<>();
}

String lockKey(String thread, String key) throws InterruptedException {
    Stripe s = stripeFor(key);
    s.guard.lock();
    try {
        if (s.holder == null) {
            s.holder = thread;
        } else if (!s.holder.equals(thread)) {
            s.waiting.addLast(thread);
            while (!thread.equals(s.holder)) s.handed.await();
        }
        return "granted";
    } finally {
        s.guard.unlock();
    }
}
```

```python
class Stripe:
    def __init__(self):
        self.guard = threading.Lock()
        self.handed = threading.Condition(self.guard)
        self.holder = None
        self.waiting = deque()


def lock_key(self, thread, key):
    s = self.stripe_for(key)
    with s.guard:
        if s.holder is None:
            s.holder = thread
        elif s.holder != thread:
            s.waiting.append(thread)
            while s.holder != thread:
                s.handed.wait()
        return "granted"
```

In the code, ReentrantLock and threading.Lock are the guard; await and wait sleep on the condition, letting the guard go. finally and with let go of the guard however the call ends.

The Mover takes the guard of a bucket's stripe while it moves that bucket. A bucket's keys share one stripe while the bucket count is a multiple of the stripe count: 8 and 4, and doubling keeps it so. For example, old bucket 1 holds a, 97, and i, 105. Both leave 1 mod 4, as any key in bucket 1 must.

{{figure: short-lock}}

In {{fig:short-lock}}, look at T2: it waits while the Mover holds stripe 1's guard, then finds i in the new table, answers 3 and writes 8. size stays 7.

Three more things are shared across stripes, so no guard covers them.

1. The count. For example, with a, i and b stored, T1 adds c in stripe 3 while T2 adds d in stripe 0. Both read 3, for a, i and b, and write 4, so size says 4 for five keys. In Java the count becomes an AtomicInteger, an integer whose add can't be split into a read and a write.
2. The resize. It starts when a thread flips a flag from false to true, and only one thread wins the flip.
3. The two table fields. A writer reads them once, after it takes its guard, and keeps them for the whole call. The Mover needs that guard to move the writer's bucket. A key written into the table that has just become old sits in a bucket the Mover can't reach until that writer lets go.

The Python version keeps a small lock of Store's own for the count and the resize.

"Python runs one thread at a time, so it can't happen" breaks: Python can switch threads between any two steps.

{{figure: map@real-writes}}

The cost: every write takes a lock, even with nobody near, and every new key touches the one count.

Readers still take no lock, and the Mover can move a bucket in the middle of a read.

## Step 11: Read during a move without a lock {#real-reads}

This is the problem from the start. The scoreboard's read of i, 3 votes, looks in the new table: no i yet. The Mover moves bucket 1. The read looks in the old table: no i, so the scoreboard is told -1.

> Think first: The scoreboard reads i while the Mover moves its bucket. In what order must the Mover write, and the reader look, so i is always found?

These values come from splitting get into its two looks and running migrate 2 between them.

{{figure: missed-read}}

In {{fig:missed-read}}, look at where the move falls: between the two looks. i was in the old table for the first and in the new one for the second.

A reader that takes no lock must find every key, whole, at every moment, so the order of writes matters. The tested reference does it the wrong way round: it reads new first, and its move and put empty the old table first. One call at a time, no test can tell.

**Safe publication** means letting other threads see an object only once it is whole. A new entry is built, key and value, then linked into its chain by one write. For example, a reader sees either no i or the whole entry i 3.

| Option | Verdict |
|---|---|
| Make reads take the stripe lock | Works at a cost: every read waits for writers, and we were told reads never wait |
| Empty the old bucket, then fill the new one; read new, then old | Breaks: i is in neither table between the two halves of the move |
| Fill the new bucket, then empty the old; read old, then new | Our pick |

So the Mover copies an entry into the new table before it takes it out of the old, and a put writes the new table before it clears the old. A read looks in the old table, then the new. A key leaves the old table only once it is in the new, so one look finds it.

{{figure: read-order}}

In {{fig:read-order}}, look at the scoreboard's first answer. The Mover copies a and i, the read finds i at 3 in the old table, and then the Mover empties old bucket 1. Later reads find 3 in the new table.

One more case: a read can start before a swap and still hold the old pair of tables after it. So a miss counts only if neither field changed while it looked; otherwise it looks again.

```java
int get(String key) {
    while (true) {
        Table now = current;                           // current first, then old
        Table before = old;
        Entry e = before == null ? null : before.find(key);
        if (e == null) e = now.find(key);
        if (e != null) return e.value;
        if (now == current && before == old) return -1;       // nothing swapped meanwhile
    }
}

void moveBucket(int bucket) {                          // under the stripe's guard
    for (Entry e = old.head(bucket); e != null; e = e.next) current.put(e.key, e.value);
    old.clear(bucket);                                 // fill first, then empty
}

int put(String key, int value) {                       // under the key's guard
    Table now = current, before = old;                 // read once, for the whole call
    int previous = valueIn(now, before, key);
    now.put(key, value);                               // write the new table first
    if (before != null) before.remove(key);            // then clear the old
    if (previous < 0) countNewKey();
    return previous;
}
```

```python
def get(self, key):
    while True:
        now, before = self.current, self.old  # current first, then old
        entry = before.find(key) if before is not None else None
        if entry is None:
            entry = now.find(key)
        if entry is not None:
            return entry.value
        if now is self.current and before is self.old:
            return -1  # nothing swapped meanwhile


def _move_bucket(self, index):  # under the stripe's guard
    for entry in list(self.old.buckets[index]):
        self.current.put(entry.key, entry.value)
    self.old.buckets[index].clear()  # fill first, then empty


def put(self, key, value):  # under the key's guard
    now, before = self.current, self.old  # read once, for the whole call
    previous = self._value_in(now, before, key)
    now.put(key, value)  # write the new table first
    if before is not None:
        before.remove(key)  # then clear the old
    if previous < 0:
        self._count_new_key()
    return previous
```

In Java the table fields are volatile, a field every thread sees at once, and so are each entry's value and next. In Python, a list chain shifts under a reader. Build the changed chain as a new list and swap it in with one assignment, or the same order is not enough.

{{figure: map@real-reads}}

The cost: a read during a move may look in two tables, and may see a value one write old while a put is still running.


## The final design {#final}

{{figure: map}}

StripedMap passes calls on. SafeMap checks input, then locks, and runs the one-call operations. Stripes keeps each stripe's holder and queue. Store owns the tables, the cursor and the count, and a Table is buckets of Entry chains.

Here is T1's vote for b, then the scoreboard's read.

{{figure: vote-flow}}

In {{fig:vote-flow}}, look at the last message: the scoreboard's get takes no lock.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: threads as names, -1, -2 and -3, waiting without blocking |
| 8 | Steps 1 to 3: buckets, the count, the checks |
| 9 | Steps 4 and 5: turns on a lock, then a lock for each group of keys |
| 9 | Steps 6 and 7: when to grow, and moving a bucket at a time |
| 6 | Steps 8 and 9: the operations done in one call |
| 8 | Steps 10 and 11: real locks, and the order of writes for readers |

Say early why a wait is a place in a queue. Write SafeMap.put, Stripes.acquire and release, Store.put and migrate in full.

If time runs short, speak put_if_absent, but keep steps 10 and 11.

What each level should show:

{{levels}}

## Recap {#recap}

Each moment of the poll broke the design once.

1. Finding a's count: buckets of chains.
2. size and keys: one count in Store.
3. -1 for b: SafeMap refuses it.
4. Two votes for a: one lock and a queue.
5. T2's vote for b: a lock per group of keys.
6. The seventh option: a second table.
7. The old buckets: migrate, lowest first.
8. A vote in four calls: update_add.
9. g's first vote: put_if_absent.
10. T2's put inside a move: short real locks.
11. The scoreboard's read of i: fill first, look old first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### Walk every entry while others write {#walk}

"Callers want to walk every entry while other threads keep writing. What do you promise them?"

{{figure: twist-snapshot-walk}}

Look at the changed boxes: Store gets a walk. It copies one bucket at a time under its stripe's guard, old table first, with no lock over the whole map. Collect keys in a set so each key shows once; one written meanwhile may show its old or new value, or not show.

### Move votes from one key to another {#transfer}

"A caller needs to take votes from one key and add them to another as one step. What changes?"

{{figure: twist-move-between-keys}}

Look at SafeMap: it holds two stripes, taken in stripe order, so two callers can't wait on each other for ever. a and b take stripe 1, then 2; a and i share one. Check both keys and results before any change.

### Entries that expire {#expiry}

"Entries should disappear after a time to live. How do you add that?"

{{figure: twist-expiry}}

Look at Entry: it carries its own deadline, and time comes in on each call. A search treats an expired entry as missing, so no cleaner must run for a read to be right.

### A map with a limit on entries {#bounded}

"The map may hold at most a fixed number of entries, and the oldest should be dropped. What does that cost?"

{{figure: twist-bounded}}

Look at what stays: the stripes. One order of age that every writer changes brings back the one lock step 5 removed. A limit and an order per stripe is cheaper, and less exact: it drops the oldest of a stripe.

### Replace a value only if it is unchanged {#replace-if}

"A caller wants to replace a value only if it is still the one they read. Where does that go?"

{{figure: twist-replace-if}}

Look at how little changes. replace_if(thread, key, expected, value) is one more check and act in one call, beside put_if_absent, with its -3 and -2. Every existing caller and test stays.

### How many stripes, and what real maps add {#how-many}

If hashes spread evenly, two writes on two keys picked at random share a stripe one time in the stripe count: one in 4 here. More stripes mean fewer clashes, and a holder, a queue and a guard each. Keep both counts powers of two, so the buckets stay a multiple of the stripes and each bucket has one stripe. A key many threads write is one stripe whatever the count.

Real maps also leave a marker in each moved bucket, which sends a late reader straight to the new table.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Java has a file for each class. Python keeps Entry in `models.py`, the others in a file each, and StripedMap in `solution.py`.

{{timeplan}}

Get one thread's answers right first, then the turns, growth, and the one-call operations last. Demo the poll: two votes for a, i in a's bucket, and f starting the resize.

### In an implementation round {#stage-by-stage}

The tests that catch people: basic (steps 1 to 3), a stored 0 and a chain of two. Locks (4, 5), a stranger's unlock_key, a waiter asking twice, -3 before -2. Growth (6, 7), the seventh key, an overwrite, a remove mid-resize. Atomic (8, 9), a delta of 0, the limit, the lock before the range.
