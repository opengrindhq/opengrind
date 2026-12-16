## The question {#question}

Design a rate limiter: a small library that a web service asks, for every request, whether this caller may go ahead now. A caller gets a set number of requests in a stretch of time. A request past that is refused.

{{figure: service}}

We'll follow one caller. Our service tells phone apps when the next bus comes. Kite is a small app that uses it, and every app may make 3 requests in 10 seconds.

Kite sends eight requests. {{fig:asks}} shows the second each one arrives at. There are two at second 9, so one stands on the other.

{{figure: asks@sent}}

Which of them get through? That depends on how you count, and we'll run these eight through two ways.

Wren is the city's own app, and later it's given a higher limit. Mia runs the service, and she changes limits and rules while it runs.

Here's one problem to keep in mind. Kite has got through three times by second 9. We count in slots of ten seconds, so a new slot starts at second 10, and Kite's count is back to nothing.

{{figure: second-ten}}

At that same second, Mia switches the way of counting. From now on, look at the ten seconds just before each request. Then Kite asks, as in {{fig:second-ten}}.

Should it get through? And how can our code know what happened before the slot began? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What exactly is the stretch of time a limit covers? | Slots of a set length that start at 0. With a length of 10 they are 0 to 9, 10 to 19, and so on. The count starts again in each slot. |
| Does a refused request count? | No. Only a request that was allowed counts. Asking what's left doesn't count either. |
| Will the way of counting change? | Yes. A second way, called "sliding", looks at the stretch just before each request. It can be switched on while we run, and nothing already allowed is forgotten. An unknown name changes nothing. |
| How are callers told apart, and do they all get the same limit? | By a text key. A caller can be put in a tier, a named group with its own limit. Everyone else gets the default. |
| What if a caller's limit changes while it's sending? | The new limit applies from its next call, and what it has used stays used. A tier that was never defined can't be given to anyone. |
| What should a refused caller be told? | How many seconds until a request would be allowed. If its limit is 0 or less, -1, because waiting never helps. |
| Where does the time come from? | It comes in with each call, in whole seconds, and never goes backwards. |
| Can two requests arrive at once? | Design for one call at a time. Then be ready to say what breaks with two. |

We'll call the length of that stretch the window. Ours is 10 seconds. So we build five things.

- Each request is allowed or refused, and only the allowed ones count.
- A caller can ask how many requests it has left.
- A tier has its own limit, and that limit can change at any time.
- A refused caller is told how long to wait.
- The way of counting can be switched while callers are sending.

Three promises sit above those. No caller gets more than the rule in use allows, even when two requests arrive at once. The same calls always get the same answers. And what we keep for a caller who keeps calling stops growing.

We leave out the reply a refused caller sees, checking who the caller is, and running a refused request later. A limit for each part of the service, and one limit shared by many machines, come back in Go deeper.

## Step 1: Count what you let through {#one-count}

Kite's app has a bug, and it asks again and again. Every request gets a yes, because no code remembers that Kite has asked before.

> Think first: The limit is 3, and Kite asks for the fourth time. In what order do you count and compare, and what has changed afterwards?

The question above is full of nouns: caller, key, limit, request, decision. Give a class only to a noun that does something. A key is a piece of text that names the caller, and a decision is yes or no.

The limiter does something: it remembers, and it decides. So start with one class, Limiter. It holds a map, a table that looks a value up by its key. Here it goes from each caller's key to a count.

{{figure: map@one-count}}

A thin class, RateLimiter, stands in front. The service calls it, and it only passes calls along, so the classes behind it can change.

The order inside the limiter matters. It's tempting to add one first and then compare.

{{figure: tally}}

{{fig:tally}} shows the trouble with that. Kite's fourth request is refused, yet the count has gone up.

So check first. If the count is under the limit, add one and say yes. If not, say no and write nothing.

A second method, `remaining`, says how many requests are left. It's the limit minus the count, never below 0, and it only looks.

This costs one number for each caller we've ever seen. But it only goes up, so Kite is refused for ever.

## Step 2: Start again in each slot {#slots}

At second 10 Kite is still refused, though a new slot has begun. Our count never goes back to nothing.

> Think first: Kite's first request came at second 2. When should its count start again, and how do you work that out?

A common answer is "ten seconds after the caller's first request". {{fig:fresh-start}} tries it. Kite would be refused at 10 and 11, in a slot where it has used nothing.

{{figure: fresh-start}}

The slots we were promised start at 0, 10 and 20, whoever is asking. So where a slot starts comes from the time alone. Take the time, and take away what's left over when you divide it by the window.

```text
13 divided by 10 leaves 3 over
13 - 3 = 10, so second 13 is in the slot that starts at 10
```

Beside each count, keep the start of the slot it belongs to. When a request comes in a later slot, the count starts again from nothing.

This is the **fixed window**: a limit counted in slots that start at set times, whoever is asking.

A timer could set every count to 0 every ten seconds. But a request at second 10 can arrive just before the timer does. The time of the request already says which slot it's in.

{{figure: asks@by-slot}}

All eight of Kite's requests now have an answer, and six get through. It costs two numbers for each caller.

That's right for the rule we have. But the count forgets everything when a slot ends, and we were told that a switch to a second way of counting must forget nothing.

## Step 3: Keep the times, not the count {#keep-times}

The second way looks at the ten seconds just before a request. At second 10, our count says only that three got through in the last slot. It can't say when.

> Think first: Two callers each have a count of 3. At second 10, the new way of counting lets one through and not the other. What must you have stored?

Take Kite and another app, both with the same count. The other app sent all its requests at second 0. Kite's came later.

{{figure: same-three}}

In {{fig:same-three}}, the other app's requests are all ten seconds old. Under the new way they no longer count, so it may go on. Kite's are younger, so it must wait.

The count and the time of the last request aren't enough either. Three requests, the last at 9, doesn't say when the first one stops counting.

So keep the time of each request we allowed, oldest first, in place of the count.

{{figure: time-list}}

The slot rule still works. Its count is the number of times at or after the slot's start. At second 10 that's none of Kite's, as {{fig:time-list}} shows. The three times are still there for another question.

Storing times only from the day of the switch is too late. There would be no times yet, so a caller who has just used its limit would get all of it again.

The list has a price: many numbers where two would do. For the fixed window alone, the count is better. Say that you chose the list for the switch.

And the list only grows. A caller that uses its whole limit all day adds three more times in every slot.

## Step 4: Drop the times that can't count again {#trim}

Left alone, Kite's list holds every request it ever made, and each check reads them all. At second 12 it's already five long.

> Think first: It's second 12, and Kite's list is 2, 8, 9, 10, 11. Which times can you throw away for good?

The slot that started at 10 needs only the last two. So throw the rest away?

{{figure: drop-line}}

But look at the first row of {{fig:drop-line}}. The requests at 8 and 9 are only a few seconds old. If the new way is switched on now, it must still see them.

Calls come in time order. So a time that is one whole window old can never count again, under either way of counting. At second 12 that's the first one, and only that one.

Why not keep just the last three, since the limit is 3? Because a limit can change. Say slots let Kite through at 12 too. Its recent times are now 8, 9, 10, 11 and 12, and we'd keep only 10, 11 and 12.

Then Kite's limit goes up to 5, and the new way is switched on. Five recent requests should fill that limit. But the new way finds three, and lets two more through.

So trim at the start of each call, for that caller only. The list is oldest first: drop from the front, and stop at the first time that's young enough. A new caller starts with an empty list.

{{code: Limiter.timesOf}}

Nothing the trim drops can change an answer. So even a call that only looks may trim.

A caller's list now stops growing. While the limit stays the same, it holds at most twice that limit: the end of one slot and the start of the next. Only a call trims, though, so a caller who goes away leaves its last times behind. Go deeper clears those out.

One thing is getting worse. The slot sum is written inside `allow`, and again inside `remaining`.

## Step 5: Let a rule do the counting {#counting-rule}

Each of the two methods now needs an "if" on the name of the way in use, because a second way of counting is coming.

> Think first: Two methods need the count, and a second way to count is coming. Who should count, and who should keep the times?

| Option | Verdict |
|---|---|
| An "if" on the name of the way, in each method | Works at a cost: each new way opens every method, and one of them gets missed |
| A rule that keeps each caller's times itself | Breaks: at the switch the new rule's lists are empty, so everything used is forgotten |
| A rule that is handed the times and only counts | Our pick |

So split the work in two. The limiter remembers: it keeps the lists, compares with the limit, and writes. A rule counts. It's handed one caller's times, the time now and the window, and it answers with a number.

FixedWindow is the first rule. In the code, `at` is the time of the request.

{{code: FixedWindow.used}}

It keeps nothing of its own. So one rule object serves every caller, and swapping it for another loses nothing.

The limiter holds its rule as a WindowRule. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work. Ours has one for now, `used`.

{{figure: map@counting-rule}}

Now a request always takes the same path.

1. Trim the caller's list.
2. Ask the rule how many count.
3. Compare that with the limit.
4. Write the time down, only on a yes.

{{figure: who-counts}}

{{fig:who-counts}} follows the first of Kite's two requests at second 9. The other takes the same path, finds three used, and writes nothing. Saying what's left is the same path too, with no write.

If the rule added the new time itself, you couldn't ask what's left without using a request.

It costs an interface with one class behind it until the second rule arrives. And the limit is still one number for everybody. Wren needs more.

## Step 6: Look the limit up on every call {#tiers}

Wren has used its 3 requests by second 9, so its next one is refused. It's the city's own app, and it was promised 5.

> Think first: Wren is in the partner tier, and Mia raises that tier from 5 to 6. Where must the limit live for Wren's next request to see 6?

It's tempting to copy the tier's limit onto the caller when it joins. {{fig:partner-tier}} shows what happens when Mia raises the tier.

{{figure: partner-tier}}

The copy still holds the old number until somebody finds every copy. So keep the limit in one place, and look it up each time.

That place is a new class, Tiers. It holds two maps: from a tier's name to its limit, and from a caller to its tier's name. It answers one question: what is this caller's limit now?

{{code: Tiers}}

The limiter asks on every call, and stores the answer nowhere. With the rule from step 5, that finishes both of its first methods.

{{code: Limiter.allow}}

{{code: Limiter.remaining}}

A limit of 0 or less refuses everything. The check comes before the rule is asked, so no rule has to think about it.

Follow Wren through second 9, after its requests at 2, 8 and 9.

| What happens | Wren's limit | Used | Left |
|---|---|---|---|
| Before Mia does anything | 3 | 3 | 0 |
| Mia puts Wren in the partner tier | 5 | 3 | 2 |
| Wren sends one more | 5 | 4 | 1 |
| Mia raises the tier | 6 | 4 | 2 |
| Mia lowers the tier | 2 | 4 | 0 |

What Wren has used never went down, because the times know nothing about limits. In the last row, 2 minus 4 would be below 0, so `remaining` says 0. Wren is refused until the next slot.

The cost is two look-ups on every request, for a limit that rarely changes. And a refused caller still hears nothing about when to come back.

## Step 7: Say how long to wait {#wait}

Kite is refused at second 9 and has no idea why. So it tries again at once, and again. Each try costs us a check, and one second of patience would have been enough.

> Think first: A refused caller asks how long to wait. What are the possible answers, and which of them needs the rule?

There are three kinds of answer, and {{fig:wait-answers}} takes them in order.

{{figure: wait-answers}}

With a limit of 0 or less, it's -1, since waiting never helps. With room left, it's 0. Both are the same under every way of counting, so the limiter settles them itself.

Otherwise it's the time until enough old requests stop counting. Only the rule knows that, so it gets a second method, `wait`.

{{code: WindowRule}}

It's called only for a caller who is full and whose limit is above 0.

{{code: Limiter.retryAfter}}

The method reads the rule once, and asks that one for both `used` and `wait`. So a switch in between can't send one question to each rule. With one call at a time that can't happen. *A lock for each caller*, in Go deeper, shows when it matters.

For slots, the wait doesn't depend on the times at all. It's the seconds until the next slot starts.

{{code: FixedWindow.wait}}

At second 9 Kite waits 1 second. At second 13, refused again, it waits 7, until the slot that starts at 20.

Every rule now has two methods to write. And the answer isn't a booking. If another of the caller's requests gets in first, or Mia lowers the limit, the one who waited can be refused again.

Every promise for the first way of counting is kept. Yet Kite has just got five requests through between second 8 and second 12.

## Step 8: Look back from each request {#look-back}

Kite's limit is 3 in 10 seconds, and it got five through in five seconds, the ones from 8 to 12. The count began again in the middle of them.

> Think first: Five requests got through between second 8 and second 12, on a limit of 3. What would you count instead, at each request?

Shorter slots don't fix it. Say the limit became 1 in every 3 seconds. A caller who sends two requests in one second, and nothing else all day, would be refused the second. It was promised more than that.

The slot's edge is the trouble, so have no edge. For each request, count the ones allowed in the ten seconds just before it.

This is the **sliding window**: a stretch of time that ends at the request and moves with it.

{{figure: span}}

{{fig:span}} slides it over three of Kite's requests. At 10 and at 11, all three earlier requests still count, so Kite is refused. At 12, the one from second 2 is exactly ten seconds old. It has left, and Kite gets through.

In code it's one new class, with the same counting method as the first rule, `used`. It counts each time that's less than one window old.

{{code: SlidingWindow.used}}

In Java, a small helper named `inside` collects those times.

Here are all eight requests again, counted both ways.

{{figure: asks@by-span}}

With this rule in use from the first request, and a limit that stays at 3, no ten seconds in a row hold more than three. Requests that slots let through before a switch can still add up to more.

Don't remember the refused requests as well, to slow down a caller who keeps trying. A caller who asked every second would fill its own last ten seconds with refusals, and never get back in.

{{figure: second-rule}}

{{fig:second-rule}} sums up what changed. The list, the trim, the tiers and the first rule stay as they are. The limiter must learn the new rule's name and a way to switch, which step 10 adds.

The cost: this rule can't do without the list. A caller with a limit of a thousand keeps up to a thousand times. Go deeper has two ways that keep less.

And the new rule can't yet say how long to wait. There's no slot to wait for.

## Step 9: Find the request that has to leave {#which-leaves}

Suppose the new rule is already in use at second 10, and Mia moves Kite to a trial tier with a limit of 2. A wait that looks only at the oldest request says 2 seconds. Kite comes back at 12, and it's refused again.

> Think first: It's second 10, the list is 2, 8, 9, and the limit has just become 2. How many requests must leave before one more fits, and when does the last of those go?

Waiting for the oldest is right only when the caller is exactly at its limit. Here it holds one more than that. One more fits only when the count is down to 1, so two must leave.

{{figure: must-leave}}

Times leave oldest first. In the second row of {{fig:must-leave}}, the second one to leave is the request from 8. It goes ten seconds after it was made, at 18. So Kite waits 8 seconds.

So which time decides? Count the times in the look-back, the ten seconds before now, and take away the limit. That's its position in the list, counting from 0.

| Times in the look-back | Limit | Position | That time | It leaves at | Wait |
|---|---|---|---|---|---|
| 2, 8, 9 | 3 | 0 | 2 | 12 | 2 |
| 2, 8, 9 | 2 | 1 | 8 | 18 | 8 |

{{code: SlidingWindow.wait}}

That one line looks wrong at first sight, so it earns a comment in the code, and a test with a lowered limit.

Kite goes back to no tier, with a limit of 3. Both rules are ready, but nothing yet lets Mia change from one to the other.

## Step 10: Switch the rule at second 10 {#switch}

This is the problem from the start. Kite got through at 2, 8 and 9. The slot has just ended, and Mia switches to the sliding window. Then Kite asks.

> Think first: Mia switches at second 10, and then Kite asks. What does the new rule see, and what does it answer?

The limiter keeps its rules in a map from name to rule, and one of them is the rule in use. Switching looks the name up and changes that one field. A name that isn't there answers false, and the old rule stays.

{{code: Limiter.setAlgorithm}}

Nothing is converted, because the rules hold nothing. Run it by hand, one call at a time.

{{figure: handover}}

Watch the first row of {{fig:handover}}. The list is the same before the switch and after it, since the oldest time is only eight seconds old. So the new rule counts three, Kite is refused, and it waits 2 seconds.

That's the list from step 3 paying for itself.

Now try a harder moment. Mia switches at 13 instead, when slots have already let five requests through in a row. That's two over the limit, so position 2 decides. It holds the request from 10, which leaves at 20.

Clearing the lists at a switch may look fairer. But Kite would get three more from second 10, and the five in five seconds would be back.

This shape is the **strategy pattern**: rules with the same methods in classes of their own, so one can be swapped for another. Say the name now that there are two of them.

A switch has a price for callers. The old rule told Kite to wait 1 second, and after that second the new rule refuses it. A switch can't take back an answer.

So far, every call has finished before the next began. Kite's two requests at second 9 might not wait their turn.

## Step 11: Two requests in the same moment {#same-second}

Go back to second 9. Kite has used two of its three, and it sends two requests at once. Both get through.

> Think first: Kite has used 2 of 3, and two of its requests arrive at the same moment. What does our code do, and what would you change?

The service handles each request on its own thread. A thread is one line of work, and two can run at the same time.

{{figure: both-yes}}

In {{fig:both-yes}}, both requests read the list before either adds to it. Both hear that two are used, and both see room for one more. So both add a time.

That's a **race condition**: a result that depends on which of two callers gets there first. Python may run one thread at a time, but it can switch between the count and the add. That gap is all it takes.

Checking and adding must be one step that nothing can come between. For that we use a lock: something only one thread can hold, while the others wait for it.

| Option | Verdict |
|---|---|
| A map and lists that are safe for many threads | Breaks: each look and each add is safe alone, and the other request still fits in between |
| A lock on only the line that adds the time | Breaks: both have already read the old count by then |
| A lock for each caller | Works at a cost: callers stop waiting for each other, but the map, the tiers and the rule are still shared |
| One lock on the limiter, held for the whole call | Our pick |

In Java, `synchronized` takes the limiter's own lock. In Python, the limiter makes one when it's built.

```java
synchronized boolean allow(String key, long at) {
    int limit = tiers.limitFor(key);
    List<Long> times = timesOf(key, at);
    if (limit <= 0 || rule.used(times, at, window) >= limit) {
        return false;
    }
    times.add(at);
    return true;
}
```

```python
def allow(self, key, at):
    with self.lock:  # threading.Lock(), made in __init__
        limit = self.tiers.limit_for(key)
        times = self._times_of(key, at)
        if limit <= 0 or self.rule.used(times, at, self.window) >= limit:
            return False
        times.append(at)
        return True
```

Every other method the front calls takes the lock the same way. The ones that only look trim the same lists, and the rest change a tier or the rule.

The helper that trims is called with the lock already held. It must not take it again: Python's plain lock would wait for itself for ever. The rules hold nothing, and Tiers is reached only through the limiter, so neither needs a lock.

{{figure: one-waits}}

In {{fig:one-waits}}, the first request locks, counts, adds and unlocks. The second waits, then finds three used, and is refused.

The limiter also relies on calls that arrive in time order, and the time comes in with the call. With threads, a request from second 10 can get in before one from 9, and the list is no longer oldest first.

So the service must take the time while it holds a lock. A small wrapper can do it: take its own lock, read the clock, and call the limiter.

The price is that calls go one at a time, for all callers. Each is a few steps in memory, so that's cheap for a long while.

The whole code at the end of this page has no lock, because the tests make one call at a time.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Start at RateLimiter, which the service calls. Limiter does the remembering. It asks Tiers for the limit and a WindowRule for the count. The lock is step 11's, and the tested code leaves it out.

Here's one request, with the sliding window in use.

{{figure: one-request}}

Each class has its own reason to change. A new kind of limit opens Tiers. A new way to count a list of times is a new class, and one line in Limiter to name it.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what the window is, what counts, what may change |
| 8 | Steps 1 and 2: one count, and slots |
| 10 | Steps 3 to 5: the list, the trim, and the rule |
| 5 | Step 6: a limit for each kind of caller |
| 4 | Step 7: how long to wait |
| 8 | Steps 8 to 10: looking back, who must leave, the switch |
| 5 | Step 11: two requests at once |

Ask early whether the way of counting will change, because the answer decides what you store. If it never will, say that two numbers for each caller are enough.

Write `allow` and both counting methods in full. If time runs short, speak the wait under the sliding window: which request has to leave, and when. But do run the switch at second 10 by hand.

Then expect a push or two, all answered in Go deeper: a token bucket, a limit for each endpoint, or many machines.

What each level should show:

{{levels}}

## Recap {#recap}

Each step began with something that broke:

1. A bug that asks for ever: count what gets through, and check before you add.
2. A count that only goes up: slots that start at set times.
3. Two equal counts with different pasts: keep the times.
4. A list that only grows: drop what is one window old.
5. One sum in two methods: a rule that is handed the times and only counts.
6. An app that was promised more: a limit looked up on every call.
7. A refused caller left guessing: -1, 0, or ask the rule.
8. Five requests in five seconds: look back from each request.
9. A wait that was too short: find the one that has to leave.
10. A switch at second 10: change one field, and convert nothing.
11. Two requests at once: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

When an interviewer asks for a change, first name the classes that change, and the ones that don't.

### A bucket that refills steadily {#bucket}

"Add a token bucket that lets a caller burst a little and then refills steadily. What changes?"

A token bucket holds a few tokens, and each request takes one. It refills at a steady pace and never holds more than it's made for. Kite's holds 3, and refills 3 in every 10 seconds.

{{figure: eight-looks}}

Count in parts of a token, as many parts as the window has seconds. Ours has ten, so we count in tenths, and each second adds three of them. The level is then always a whole number, and nothing is rounded. {{fig:eight-looks}} shows the level before each request, and the dashed line is what one request needs.

Five get through: the three in the bucket, and two more as it refills. So this rule allows a short burst above 3 in 10 seconds, on purpose.

{{figure: third-rule}}

It's tempting to say "just add a class", but WindowRule doesn't fit. A bucket needs a level and the time of its last refill, for each caller. And it must be told when a request was allowed, to take a token.

So the limiter keeps a small record for each caller, with the times and the bucket's two numbers. It hands a rule that record, and tells it of each yes. Both old rules change a little, to read their times from the record. RateLimiter and Tiers stay the same.

A switch needs a decision too. A bucket that starts full gives a caller its whole burst again. Start it with the limit minus what the sliding window counts, or empty if that's below 0. To switch back later, go on writing the times down.

### A sliding answer from two counts {#two-counts}

When a limit is in the thousands, a list of times is long. Two counts can give nearly the same answer.

{{figure: last-slot}}

Keep the count of this slot and of the last one. {{fig:last-slot}} shows second 11. The look-back still covers nine tenths of the last slot, so count nine tenths of its requests, and add this slot's.

It's a guess, because it assumes that the last slot's requests were spread evenly. Kite's weren't. At 11 the guess says yes where the list says no, since most of Kite's came late in the slot. (Kite was refused at 10, so this slot's count is still 0.) At 12 it's the other way round: the guess comes to 3.4, so it says no.

With steady traffic, the guess is close. Ask if that's good enough.

You can start the two counts from the list, though the trim has already dropped part of the last slot. You can't go back without a gap, because two counts can't say when.

### A limit for each part of the service {#per-endpoint}

"Each endpoint needs its own limit as well as each caller. How would you do that?" An endpoint is one address of the service, such as the one for the next bus or the one that plans a trip.

{{figure: two-parts}}

Every call now names the endpoint, so RateLimiter and Limiter change. The limiter keeps a list for each pair of caller and endpoint. Tiers holds a limit for each pair of tier and endpoint, as data that Mia can edit. Both rules stay the same, since they only ever see one list.

It looks enough to join the caller and the endpoint into one key. But then Tiers is asked about "Kite, next bus", a key nobody ever put in a tier, and everyone quietly gets the default limit.

The other way is one whole limiter for each endpoint. No class changes, but every change to a tier must be sent to all of them.

### One limit across many machines {#many-servers}

"The service runs on many machines, and the limit must hold across all of them. What now?"

Each machine has its own lists. So with three machines, Kite can get three requests through on each of them.

{{figure: three-machines}}

Move the lists and the tiers to a store that all machines share, such as an in-memory database. A lock in one program can't stop another machine. So trimming, counting and adding must be one step inside the store. Most such stores can run a short script that way, and each rule is written again as one.

RateLimiter stays the same, and so do its callers. The machines' clocks won't quite agree, so the script should read the store's clock, and not the time in the call.

There are two prices. Each request now makes a trip over the network. And when the store is down, the service must let everyone in with no limit, or refuse everyone. Ask which they want.

Giving each machine a share of the limit needs no trip. But a caller whose requests all land on one machine is refused early.

### A lock for each caller {#lock-per-caller}

When you measure that one lock is too slow, give each caller's list a lock of its own.

{{figure: caller-locks}}

Wren then never waits for Kite. But {{fig:caller-locks}} shows three things every call still reads, and each needs care.

- **The map of callers.** Two first requests from one caller must not make two lists. Use a map that is safe for many threads, and its one-step "get it, or make it".
- **The tiers.** A change must be seen whole. Safe maps do here too, since each call reads one limit once.
- **The rule in use.** Make the field visible to all threads at once (`volatile` in Java), and read it once in each call.

That last one is why `retryAfter` reads the rule once. Say the sliding window finds Kite full at second 11, and Mia switches to slots before the second question. Slots answer 9 seconds. But the sliding window would have said 1, and slots alone would have said 0.

### Callers who never come back {#gone-callers}

Only a call trims. So a caller who leaves keeps its last times for ever. A key that was only asked about keeps an empty list. Anyone can send made-up keys, so this can fill the memory.

{{figure: sweep}}

A sweep walks the map and drops each caller whose newest time is one window old or more, and each empty list. It changes no answer, since a caller who isn't in the map starts with an empty list anyway.

Run it from a timer, about once a window. It takes the same lock as every call, so clear the map a part at a time, and let callers in between.

A restart forgets everything, since it's all in memory. Each caller gets its limit again, and the tiers must be set up again. For a window of seconds the lost times hardly matter. For a window of a day, save them too.

### In a machine coding round {#coding-round}

Give each class its own file. In Python the rules fit in one.

{{timeplan}}

Put the list and the rule in from the first stage, even while a count would do. Then the last stage is one new class, one name in a map and one method to switch.

Write a small demo that sends Kite's eight requests under both rules, and prints two rows.

Then expect these.

- "Where would I add a new way to count?" Open SlidingWindow, and show the line that names it.
- "Why a list and not a count?" Run the switch at second 10.
- "How would you test a rule alone?" Hand it a list and a time. It needs no limiter.

### In an implementation round {#stage-by-stage}

The work comes in four parts. The steps show the finished code, so leave out what a later part adds until you get there.

**Slots** are steps 1 to 5. A call trims, then reads one short list. These tests catch people:

- a refused request that must not count
- slots that start at 0, not at the caller's first request
- a limit of 0 and below, and a window of one second
- an empty key, and times too big for a 32-bit number

**Tiers** are step 6, two look-ups a call. These tests catch people:

- a tier that was never defined, which must change nothing
- a limit raised or lowered in the middle of a slot
- two callers in one tier, who still count apart

**The wait** is step 7, one sum. These tests catch people:

- -1 for a limit of 0, even for a caller never seen
- 0 for a caller with room

**Sliding** is steps 8 to 10. These tests catch people:

- a request exactly one window after an earlier one, which must get through
- a wait after the limit was lowered
- an unknown name, and switching back to slots
