## The question {#question}

Design a cache that many threads share. A cache is a small store in memory that keeps answers we've already fetched. Each answer has a time to live, and nobody may be given it after that. When an answer is missing, only one thread should fetch it.

{{figure: scores}}

We'll follow one evening of a sports app. It shows live scores, and each score comes from a slow score service. One fetch takes 2 seconds. So the app's server keeps every score in memory for 10 seconds.

Each user's request runs on its own thread, a worker that runs at the same time as the others. We call a thread by its user's name: Mia, Noor, Ravi or Omar. Time is counted in whole seconds from the start of the evening.

The derby is stored at second 0, at 1-0. The cup is stored at second 4, at 0-0. The semi has finished at 3-3, and it's stored at second 5.

Here's the problem to keep in mind. At second 10 Mia asks for the derby, and its time has just run out.

{{figure: second-ten}}

At second 11 Noor and Ravi ask for the derby too. Omar asks for the cup, which is still good.

How often is the score service asked, and who waits? Steps 6 to 8 answer it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What unit is time in, and at which moment exactly is a value gone? | Whole numbers, passed in on every call, in order. A value stored at 0 for 10 is good at 9 and gone at 10. |
| What if I store a key twice, or read one that isn't there? | The new value replaces the old one, and its time starts again. A missing or expired key reads as the empty string. |
| Can one entry have its own time to live? | Yes. A time below 1 is refused. |
| Does something remove expired entries in the background? | No. An entry goes when a call finds it expired, or when the owner asks for a clean-up. |
| When several threads want one missing key, who loads it? | The first to ask. The others wait, in the order they asked. If the load fails, they ask again. |
| Will the number of entries be limited? | Not at first. Later there's a maximum. Expired entries go first, then the one used longest ago. |
| Do real threads call it while you test? | No. One call at a time, and a thread is a name on the call. Say where the locks go. |
| How many entries and threads? | Thousands of entries, a few dozen threads. |

So the cache stores a value for a set time, and never returns it after that. One thread loads a missing key. Once a maximum is set, the cache stays within it.

Two promises sit above the rest. Two calls at once give the same result as one after the other. And a request that can't be met changes nothing and never throws.

We leave out saving to disk, sharing one cache between servers, and counting hits. The cache never fetches anything itself: the thread that's told to load does that.

## Step 1: Keep each score in a map {#one-map}

Every request for the derby waits 2 seconds, though the last one was given the same score a moment ago.

> Think first: Of cache, key, value, clock, thread and loader, which needs a class first, and why not the others?

So remember the answer. The prompt is full of nouns. Give a class only to one that has something to do.

{{figure: nouns}}

A key and a value are strings. The time and the thread's name come in on each call. An entry and a loader may need a class later, but no rule asks for one yet.

What has a job is the thing that holds the scores. Call it CacheStore. It's a map from a match to its score. put stores a score, get reads one, and remove takes one out. size counts the scores, and keys lists the matches.

Callers use TtlCache, the class we were asked for. It passes each call on, so the classes behind it can change.

The first request for the derby still waits, and the next gets 1-0 at once. The scores live in memory only, so after a restart the cache is empty, and fills again as people ask.

Then there's a goal. The map still says 1-0, and it will say so all evening.

## Step 2: Write the end time on the score {#end-time}

At second 10 the derby's 1-0 is too old to show, and get returns it anyway. The map holds a score and nothing about its age.

> Think first: The derby is stored at second 0 for 10 seconds. What should be written down so that every method agrees on when it ends?

A milk carton has a date on it, and you look before you drink. Do the same here. The map now holds an Entry, with the key, the value and the second it ends: 0 plus 10, so 10. An entry is live while now is before its end.

{{code: Entry.live}}

{{figure: edge}}

At second 9, 9 is before 10, so the read gets 1-0. At second 10, 10 isn't before 10, so the read gets nothing. One small `<` decides that, and it's written once. get, remove, size and keys all ask the entry.

You could keep the second it was stored instead, and let each method add the 10. That works until one method writes "at or before" and the others write "before".

Storing a match again makes a new entry, so its time starts again. Stored at 0, and again at 8, the derby ends at 18.

The promise is about the moment of the read. A score read at second 9 can still be on Mia's screen at 11.

And get now takes three steps: find, check, and remove a dead one. This server has many threads.

## Step 3: Let one thread in at a time {#one-lock}

A fresh score vanishes. Say that at second 10 Mia's get finds the derby's 1-0, and it's dead. Before it's removed, Ravi's thread stores a new score, 2-0.

Then Mia's get carries on. It removes "the derby", and that's now Ravi's entry.

{{figure: overlap}}

> Think first: Mia's get has found a dead score and is about to remove it. Ravi stores a new one at that moment. What can go wrong, and what stops it?

Mia's check was about the old score, and her remove hit the new one. In {{fig:overlap}}, Noor asks next and gets nothing.

This is a **race condition**: a result that depends on how the steps of two threads happen to mix.

So the check and the remove must be one step. We can do that with a lock, a pass that only one thread can hold at a time. A thread that wants it waits until it's free. Where should it go?

| Option | Verdict |
|---|---|
| A ready-made map that's safe for many threads | Works at a cost: each single call on it is safe, but find, check and remove are three. Every method must remember to use its "remove only if unchanged" call |
| A lock that lets readers share | Works at a cost: our get removes dead scores. It would have to let go, come back as a writer, and look again |
| One lock on the store, held for the whole call | Our pick |

{{figure: overlap-locked}}

Now Mia's get runs whole before Ravi's put, or whole after it. Noor gets 2-0 either way.

{{code: CacheStore.get}}

The lines that count uses are for step 10. Skip them for now.

Every method of the store takes the lock, even size and keys, which change nothing. They walk over the whole map, and a walk can fail halfway if another thread changes the map under it.

Letting go between the check and the remove doesn't work. Ravi's put fits in that gap again.

The price is that calls on the cache go one at a time. Each is a short piece of work in memory, so that's fine for a few dozen threads.

But every score lasts 10 seconds, and the semi has already finished.

## Step 4: Give one score its own time {#own-time}

The semi is over at 3-3, and we still fetch it again every 10 seconds. That score will never change, so it should be kept for 60.

> Think first: The semi should last 60 seconds and the derby 10. What has to change, in storing and in checking?

Checking doesn't change, because each entry already carries its own end. Only storing does. A second call, `put_for`, takes the time to live as an argument. In Java it's putFor. Then put is one line: it calls putFor with the usual 10.

{{figure: bars}}

The semi is stored at 5 for 60 seconds, so it ends at 65. At 15 a usual score would be gone, and the semi is still 3-3. At 65 it's gone.

{{code: CacheStore.putFor}}

The counting and the trim are for step 10 again. The first check is for now: an empty key, an empty score or a time below 1 changes nothing.

There is now one place where a score enters the map, which will help twice later. The caller must choose the time well. A match marked finished by mistake shows a wrong score for a minute.

And scores now end at all sorts of seconds. Nobody has said when a dead one leaves the map if nobody asks for it.

## Step 5: Let a dead score lie until someone looks {#found-dead}

It's second 10. The derby has just ended, and nobody has asked for it since. The map still holds it, beside the cup and the semi.

> Think first: The derby ended at second 10 and nobody has asked for it since. Is it a problem that it's still in the map?

No reader can be given it, because every read checks first. A dead score costs a little memory, and never a wrong answer. So leave it there.

This is **lazy expiry**: an entry is removed when a call finds it dead, not at the moment its time ends. No thread watches the clock.

| Option | Verdict |
|---|---|
| A timer or a thread for each score | Works at a cost: thousands of timers, and reads must check the time anyway |
| One background thread that walks the map now and then | Works at a cost: somebody must start it and stop it, and it takes the lock too. It can come later, and it would only call our clean-up |
| Remove what a call finds dead, and clean up on request | Our pick |

So the cache has two counts. size says how many scores are live, and stored says how many are held. {{fig:shelf}} follows both, in a run of its own where nobody loads the derby again.

{{figure: shelf}}

At second 10, size is 2 and stored is 3. A get for the derby gives nothing, and drops the dead entry. For scores nobody asks for again there's purge. It removes every dead entry and says how many it removed: at 14, that's 1, the cup. Calling it late harms nobody.

{{code: CacheStore.purge}}

{{code: CacheStore.dropExpired}}

dropExpired takes no lock, since its caller already holds it.

Old matches pile up until somebody calls purge, and purge holds the lock while it walks every entry.

The derby is gone now, and someone has to fetch it.

## Step 6: Fetch without holding the lock {#fetch-outside}

Mia needs a derby that isn't there. The tempting change is to let get fetch it, in the place where it finds nothing. That place is inside the store's lock.

{{figure: waiting}}

Omar pays for it. At 11 he wants the cup, which is right there in the map. But Mia's thread holds the lock until 12, so he waits a second for a score we already have.

> Think first: Mia's thread needs 2 seconds to fetch the derby. Should it keep the store's lock while it does?

Holding the lock does give us one fetch for the derby. But the lock covers every match, so one slow fetch holds up all of them. Never do slow work while you hold a lock that others need.

So the cache never fetches. Mia's thread asks, is told there's nothing, and lets go. It fetches with no lock held, then comes back and stores the score.

```java
String score = cache.get("derby", clock.now());
if (score.isEmpty()) {
    score = scoreService.fetch("derby");      // 2 seconds, and no lock is held
    cache.put("derby", score, clock.now());
}
```

```python
score = cache.get('derby', clock.now())
if not score:
    score = score_service.fetch('derby')      # 2 seconds, and no lock is held
    cache.put('derby', score, clock.now())
```

That's the caller's code, not the cache's. So we have no Loader interface: the thread that needs the score runs the fetch itself. Real code would wrap this in one call, `getOrLoad(key, loader)`, where the loader is the function that fetches. Go deeper writes it.

Omar now gets 0-0 at once. But look at Noor and Ravi.

{{figure: waiting-outside}}

Nothing in the cache says that a fetch is under way. Noor and Ravi ask at 11, find nothing, and fetch the derby too.

This is a **cache stampede**, also called a thundering herd: many threads miss one key at once, and all of them fetch it. With a popular match it's hundreds of them, in the seconds after its score ends.

The threads need a way to know that Mia is already on it.

## Step 7: Write down who is loading {#one-load}

Mia, Noor and Ravi each fetch the derby. Each saw "nothing here", and none could see the others.

> Think first: Three threads find the derby missing within a second. What must the cache remember so that only one fetches it?

Before a thread fetches, it should ask the cache who fetches. That's a new call, `begin_load`, or beginLoad in Java. It gives one of three answers.

- **hit:** the score is here, so read it.
- **load:** nobody is loading it, so fetch it yourself.
- **wait:** someone else is on it.

To answer, the cache keeps a small record for each match being loaded. Call it a Flight. It holds the loader's name, and the waiting names in the order they asked.

{{figure: line@asks}}

Mia asks at 10 and is told load. Noor and Ravi ask at 11, and each is told wait. If Noor asks twice, she keeps her place in the line.

Sharing one load like this is called **single-flight**: one load in progress for a key, shared by everyone who wants it.

Where does the record live? A "loading" entry in the map of scores would need a special case in get, size, keys and purge. It isn't a score, and it has no end time. So the records get a class of their own, LoadCoordinator. It holds the store, and asks it for a live score first.

{{code: LoadCoordinator.begin}}

The coordinator has a lock of its own, held from the look to the answer. {{fig:two-loaders}} shows why.

{{figure: two-loaders}}

Without it, Mia and Noor could both look, both find no record, and both be told to load.

The store's lock can't do this job as it is, because the store lets go of it as soon as it has looked. So begin takes the coordinator's lock first. Inside it, the store takes its own for a moment.

There are other ways to have one fetch.

| Option | Verdict |
|---|---|
| A lock for each match, held while fetching | Works at a cost: Omar is free, but after a failure the waiting threads fetch one after another, each holding up the rest |
| A mark on the match, "being loaded" | Works at a cost: nobody knows whom to tell, so the others must keep asking |
| A future for each match, in a concurrent map | Works at a cost: a sound answer in real code, but it hides who loads and who waits, and our tests must see both |
| The concurrent map's own computeIfAbsent | Works at a cost: it fetches while part of the map is locked, so storing or loading another match can stall |
| A record with the loader and a line of names | Our pick |

A future is an object that will hold a result later, and threads can wait on it. Our Flight is the same idea, opened up.

Two small gaps stay. A plain put can land just after `begin_load` looked, and then one fetch is wasted. And after a hit, the score can end before the get that follows. The caller then asks again.

Noor and Ravi are in the line. At 12 Mia has the score, and something has to tell them.

## Step 8: Finish the load in one step {#hand-over}

Mia is back at 12 with 2-0, and stores it with a plain put. But the record still says that she's loading and two threads wait, and nobody will ever tell them.

> Think first: Mia is back with the derby's score, and two threads are waiting for it. What must happen, and what must no other thread see halfway?

A load needs an end as well as a start. `finish_load` does three things in one call.

1. It stores the score, through the store's own put.
2. It removes the record.
3. It returns the waiting names, in the order they asked.

{{figure: line}}

The names are the threads to wake. In our tested version a thread is only a name, so the call returns the list, and each thread on it asks again. At 12 Noor is told hit, and her get gives 2-0. Then the same for Ravi.

That answers the problem from the start. The score service is asked once. Noor and Ravi wait a second for Mia's fetch, and Omar waits for nobody.

{{code: LoadCoordinator.finish}}

All of it happens under the coordinator's lock. Say we removed the record first and stored the score after, each under its own lock. A thread that asks in between finds no score and no loader, and is told to fetch again.

Only the loader may finish. If Noor calls it, or Mia brings an empty score, nothing changes and the load goes on.

{{figure: two-locks}}

{{fig:two-locks}} shows one thread holding two locks. If another took the same two in the opposite order, each could wait for the other for ever. That's a **deadlock**.

It can't happen here. A thread that needs both always takes the coordinator's first, as begin did. The store never calls back.

A loaded score always gets the usual 10 seconds, so this one ends at 22. A finished match that's loaded again loses its 60 seconds, unless `finish_load` takes a time too.

All this works if Mia comes back with a score. At 22 the derby ends again, and this time the score service is down.

## Step 9: Let the next one try when a load fails {#load-fails}

At 22 Mia is told to load the derby. Noor joins the line at 22, and Ravi at 23. The score service answers with an error, and Mia has nothing to store.

> Think first: Mia's fetch failed, and Noor and Ravi are waiting on it. What should the cache do with them?

If she just leaves, the derby stays "being loaded" for good, and every new thread joins a line that never moves. So a failed load must end too.

| Option | Verdict |
|---|---|
| Make the first in line, Noor, the loader | Works at a cost: her thread may have given up, and then the load belongs to nobody |
| Tell all three that it failed | Works at a cost: one bad moment of the service becomes three errors |
| End the load, and let whoever asks first load | Our pick |

`fail_load` removes the record, stores nothing, and returns the waiting names. They're told to ask again, and the first to ask becomes the new loader. As with finishing, only the loader may call it.

{{code: LoadCoordinator.fail}}

{{figure: retry}}

At 24 Ravi happens to ask first, so he's told load. Noor asks after him and is told wait. The old line is gone. Ravi comes back at 26 with 2-1, and Noor's next ask is a hit.

{{figure: load-life}}

In {{fig:load-life}} only the loader can end a load. That's the weak spot. If Mia's thread dies and calls neither, the load never ends. So a caller must always finish or fail. Go deeper adds a time limit.

While the service is down, the waiting threads take turns to fail, one at a time.

There's now one fetch at a time for each match. But the app covers more and more matches, and the map only grows.

## Step 10: Push out a score when the cache is full {#full}

Memory is short, and the cache may now hold only two scores. At second 27 it holds three: the derby, the semi, and a cup that has ended.

> Think first: The cache may hold two scores and has three, one of them dead. Which goes, and which would go if none were dead?

Dead scores go first, since nobody can read them. Step 5 already wrote that clean-up.

If that isn't enough, a good score has to go. One that nobody has asked for lately is the least likely to be missed. So drop the one used longest ago. That rule is called **least recently used**, or LRU.

Storing a score is a use. So is a get or a `begin_load` that finds it live.

For the order, the store keeps a counter. Each use adds one, and the number is written on the entry.

Count the evening's uses so far. The three puts are 1 to 3, so the semi has 3. The derby's read at 9 is 4, and Omar's cup is 5. The derby has been stored and read since, and it's at 13.

{{figure: evict}}

At 27 the limit is set to 2, and the dead cup leaves. Without "dead first", the semi would have gone, though it's good until 65.

At 28 someone reads the derby and then the semi, so they have 14 and 15. A new cup is stored, 1-0, with 16. Three are held and none is dead. The lowest number is the derby's, so it goes.

Why a counter, when every call carries the time?

{{figure: same-second}}

Both reads and the new cup happen in second 28. By the time alone that's a three-way tie, and the order of the map would decide. We ran it that way, and it dropped the semi, which was read after the derby.

{{code: CacheStore.trim}}

Setting a limit trims at once, and so does every putFor. Both do it under the store's lock, so nobody sees the cache over its limit. A loaded score comes in through put, so loading needed no change.

For now, read `policy.victim` as one line that finds the lowest use number. Step 11 says why it's apart.

Every read now writes a number, so step 3's lock that lets readers share would no longer help a get. And a trim that's over the limit walks the entries twice, for the dead ones and for the lowest number. That's fine for thousands and slow for millions. A map kept in order of use finds the oldest in one step. But the clean-up before it still walks. To lose that walk too, drop "dead first", or keep a second order, by end time.

A good derby has just been thrown out, and will have to be fetched again. The team would rather try another rule.

## Step 11: Move the choice into its own class {#rule-apart}

The new rule drops the score that ends soonest, since it must be fetched again soonest anyway. With the choice inside trim, that means editing the class that holds the lock and every score.

> Think first: The team wants to drop the score that ends soonest instead. Which part of the store should you be able to swap, and what stays?

Two jobs are mixed in trim: when to remove, and which one. The second moves out.

| Option | Verdict |
|---|---|
| An `if` in trim for each rule | Works at a cost: each new rule opens the store again |
| A rule that picks the score and removes it too | Works at a cost: it must be trusted to touch the map only under the lock |
| A rule that only names one, and a store that removes it | Our pick |

So the rule is a class with one method, victim. It's given the entries, and names one. It changes nothing.

{{code: LeastRecentlyUsed.victim}}

In Java the store holds it as an EvictionPolicy, an interface: a type that names a method and says nothing of how it works. Python needs none. Any object with a victim method will do.

{{figure: two-rules}}

{{fig:two-rules}} tries both rules on one moment. It's second 27, and a new cup has just been stored. "Used longest ago" names the semi. "Ends soonest" names the derby, which ends at 36, a second before the cup.

This shape is the **strategy pattern**: rules with the same method in classes of their own, so one can be swapped for another. "Ends soonest" is one small class, and one line in the store where the rule is made.

Dropping dead scores is right whatever the rule is, so it stays in the store.

{{figure: twist-capacity}}

{{fig:twist-capacity}} is what to say when you're asked what the limit changed, over this step and the last. Loading is the same.

Don't promise that every rule is only a new class. A rule sees what an entry holds, and no more. "Used least often" needs a count of uses, so Entry and the store would change too.

And "ends soonest" can name the score that was stored a moment ago, if that one has the shortest time.

## The final design {#final}

{{figure: map}}

From the left, TtlCache passes each call to one of two classes. CacheStore holds the scores, and LoadCoordinator holds the loads. Each has a lock of its own.

Here's the missing derby from the start, through all of it.

{{figure: missed-score}}

Omar isn't in the picture. At 11 his get goes straight to the store.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: when exactly a value is gone, who loads, what's left out |
| 10 | Steps 1 to 3: the map, the end time, the lock |
| 5 | Steps 4 and 5: its own time, and dead entries |
| 13 | Steps 6 to 9: fetching, one load, finishing and failing |
| 8 | Steps 10 and 11: the limit and its rule |
| 4 | One more change, or real threads |

Write get, begin and finish in full. Those are the three where a gap between two steps loses something. The rest can be a name and a line of talk.

Draw two threads as two columns, with time going down, as {{fig:overlap}} does. It's the quickest way to show a race.

If time runs short, speak the rule for who leaves instead of writing it. Keep the failed load.

Then expect a push or two. The usual ones are real waiting threads, a remove during a load, a loader that dies, and one lock being too slow. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a map, and each new trouble added one thing to it.

1. The same slow fetch again and again: a map.
2. A score that never got old: an end time on each entry.
3. A fresh score thrown away: one lock, held for the whole call.
4. A finished match fetched for nothing: a time of its own.
5. Dead scores nobody asks for: found by the next call, or by a purge.
6. A reader stuck behind someone else's fetch: no lock while fetching.
7. Three fetches for one score: a record of who loads.
8. Waiting threads nobody told: store, remove and return in one step.
9. A load that never ended: fail, and let the next one ask.
10. A full cache: dead ones first, then the one used longest ago.
11. A second rule for who leaves: a class that only names one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change, and the ones that don't, before any detail.

### Make the waiting threads really wait {#real-threads}

In real code a waiting thread sleeps, and the loader wakes it.

{{figure: asleep}}

The tool is a condition, which belongs to a lock. A thread that waits on it lets go of the lock while it sleeps, and takes it again when it's woken. So Mia can get in to finish while Noor sleeps.

This is `getOrLoad` in the coordinator, begin and finish in one. The Flight holds a done flag and the value, in place of the names. The store reads the clock itself, so the calls carry no time.

```java
private final ReentrantLock lock = new ReentrantLock();
private final Condition changed = lock.newCondition();

String getOrLoad(String key, Function<String, String> loader) throws InterruptedException {
    Flight flight = null;  // set when this thread is the one to load
    lock.lock();
    try {
        while (flight == null) {
            String value = store.get(key);
            if (!value.isEmpty()) {
                return value;
            }
            Flight other = flights.get(key);
            if (other == null) {
                flight = new Flight();
                flights.put(key, flight);
                continue;
            }
            while (!other.done) {
                changed.await();  // sleeps, and lets go of the lock
            }
            if (!other.value.isEmpty()) {
                return other.value;
            }
        }
    } finally {
        lock.unlock();
    }
    String value = "";
    try {
        value = loader.apply(key);  // slow, and no lock is held
        return value;
    } finally {
        lock.lock();
        try {
            store.put(key, value);
            flights.remove(key);
            flight.value = value;
            flight.done = true;
            changed.signalAll();
        } finally {
            lock.unlock();
        }
    }
}
```

```python
def get_or_load(self, key, loader):
    flight = None  # set when this thread is the one to load
    with self.changed:  # a threading.Condition, in place of the lock
        while flight is None:
            value = self.store.get(key)
            if value:
                return value
            other = self.flights.get(key)
            if other is None:
                flight = self.flights[key] = Flight()
            else:
                self.changed.wait_for(lambda: other.done)
                if other.value:
                    return other.value
    value = ''
    try:
        value = loader(key)  # slow, and no lock is held
        return value
    finally:
        with self.changed:
            self.store.put(key, value)
            del self.flights[key]
            flight.value, flight.done = value, True
            self.changed.notify_all()
```

- **The wait is in a loop.** A thread can wake for another match, so it checks again.
- **The end is in a `finally`.** If the loader throws, the value is still empty. The store refuses it, and a waiting thread takes over.
- **The score is handed over in the Flight.** With a limit of 1, another score can push the derby out before Noor wakes. She still gets 2-0.
- **The clock is read inside the store's lock.** A time read before the wait can be old, and lets a dead score through. Use a clock that never jumps back.

### A put or a remove during a load {#remove-mid-load}

"Someone stores the derby while Mia is fetching it. Who wins?" The rule we were given is that the finish does. A put at 11 is good for a second, and Mia's score replaces it at 12.

A remove is worse. Say the goal is ruled out at 11, and the owner removes the derby. There's nothing in the map to remove. Then Mia finishes with the 2-0 she asked for before that.

{{figure: old-score}}

The wrong score is back, and it's good until 22.

The fix is to send remove through the coordinator. If the match is being loaded, it marks the Flight. A marked load still ends and still returns its waiting names, but it stores nothing. They ask again, and the first of them fetches the corrected score.

TtlCache, LoadCoordinator and Flight change. The store and the entry don't.

### A waiting thread that gives up {#give-up}

"A waiting thread should give up after some time instead of waiting for ever. What changes?"

{{figure: twist-waiter-timeout}}

The line in the Flight now holds each name with the second it began to wait. The coordinator drops the ones that are too old whenever it looks, and the others keep their order. TtlCache must pass a time to waiting and `fail_load`, which carry none today.

The store, the entry and the eviction rule stay the same.

The loader needs a limit too, for the thread that dies while it's fetching. Give the load a start time. Once it's too old, the next thread to ask becomes the loader. If the first one comes back late, its finish is refused, because it's no longer the loader. Keep the fetch's own time limit shorter than this one.

### Remember a failed load for a while {#remember-failure}

"When a load fails, remember the failure for a short time, so that threads don't all try again at once."

{{figure: twist-negative-caching}}

A failure is an entry too, one with a short time to live. So the end time, the lazy removal and purge all work for it already.

The entry must say that it's a failure, so that the store's get, size and keys don't count it as a score. The coordinator stores it when a load fails, and `begin_load` has a fourth answer, failed. TtlCache's `fail_load` needs the time, which it doesn't take today.

Flight and the eviction rule are the same. Keep the time to a second or two, because the service may be back already.

### A read that keeps an entry alive {#kept-alive}

"A read should keep an entry alive, so it expires only after a time with no reads."

{{figure: twist-sliding-expiry}}

The entry remembers its time to live, and its end can now move. A get that finds it live sets the end to now plus that time. It already holds the lock, so nothing else needs one.

TtlCache, the coordinator, the Flight and the rule don't change. `begin_load` reads through get, so a hit keeps an entry alive too.

It suits a login, which should last while someone is active. It's wrong for our scores: a derby read every second would stay at 1-0 all evening. If you need both, add a second end that never moves.

### When one lock is too slow {#many-locks}

"One lock around the whole cache is now the bottleneck. How do you split it?"

First, a cheap win. A thread can call get, and call `begin_load` only when get finds nothing. Then most reads never touch the coordinator's lock.

After that, split the cache. This is **lock striping**: the keys are shared out over several locks, so two keys rarely wait for each other.

{{figure: twist-striping}}

TtlCache keeps, say, 16 pairs of a store and its coordinator. The key's hash, a number worked out from the key, picks the pair. That splits both locks at once, and the coordinator itself is the same.

Two things pay for it.

- size, keys and purge must visit every pair. If the count has to be true for one moment, take every store's lock first, always in the same order. The store then has to lend its lock.
- The limit is now per pair, and so is "used longest ago". A busy pair can push scores out while another has room.

One very popular match still goes to one pair.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job.

- The class the callers use: `solution.py`, or `TtlCache.java`.
- The scores, the lock and the limit: `store.py`, or `CacheStore.java`.
- Who loads and who waits: `loading.py`, or `LoadCoordinator.java`.
- The two small records: `models.py`, or `Entry.java` and `Flight.java`.
- Who leaves: `policy.py`, or `EvictionPolicy.java` and `LeastRecentlyUsed.java`.

{{timeplan}}

Get the end time exactly right first, because every later part asks the entry. Put the lock in from the first method.

Write a small demo that runs the evening, seconds 0 to 28, and prints what each call returned. Then expect these.

- "When exactly is a value gone?" Show the one line in Entry, from step 2.
- "Why two locks?" Step 7, with the two threads that both look.
- "Where would I add a new rule for who leaves?" A class beside LeastRecentlyUsed.
- "How did you test three threads?" Each is a name, so a test is a list of calls in the order you choose.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last. The code in the steps is the finished version, so leave out what a later part adds. put, get and remove are one look in a map. size, purge and a trim walk every entry.

**Entries that expire** is steps 1 to 3. These tests catch people:

- a read at the last good second and one at the end
- remove on a dead entry, which says false and still drops it

**Own time and lazy expiry** is steps 4 and 5. These tests catch people:

- size and keys, which must remove nothing
- a time of 0, which must leave the old value alone

**One load for each key** is steps 6 to 9. These tests catch people:

- a stranger who finishes, or the loader finishing with an empty value
- a waiting thread that asks twice and keeps its place
- a load that fails, then a new loader and a new line

**A size limit** is steps 10 and 11. These tests catch people:

- a dead entry that was used last, which still goes first
- a new value for a key that's already there, which pushes nobody out
- a hit from `begin_load`, which counts as a use
