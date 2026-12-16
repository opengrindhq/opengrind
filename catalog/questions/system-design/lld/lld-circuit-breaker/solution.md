## The question {#question}

A shop's checkout page needs a price for delivery. It asks a delivery service, a separate program on another machine. That's a remote call: it goes over the network, and it may never be answered.

Design the part that sits between the pages and the service. When the service keeps failing, it turns calls away at once, so that nobody waits for nothing. This is a circuit breaker, named after the switch on a wall that cuts the current.

{{figure: checkout}}

We'll follow one evening. A good answer takes 50 milliseconds. Then the service stops answering, and each page waits 1,000 milliseconds before it gives up. Our clock counts milliseconds and starts at 0.

Asha, Ben, Cara, Dev and Ella each begin a call in the first second. Asha, Ben and Cara fail, so the breaker starts to turn people away, Finn first.

The service is mended a little later. After a pause, the breaker lets one call through to find out. It's Gita's.

Here's the problem to keep in mind. Gita's call is out, and at 1,800 Dev's page gives up. His call began at 800, before any of this. {{fig:late}} shows the two calls.

{{figure: late}}

At 1,850 Gita gets her price. What should Dev's failure do to the breaker? Step 5 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| Does the breaker make the remote call itself? | No. The caller tells it when a call begins and when it finishes, and how it went. It never waits for anything. |
| When does it stop letting calls through? | After a set number of failures in a row, 3 in our example. A success starts the count again. |
| What does a caller get then? | False, at once. A call turned away never reached the service, so it counts for nothing. |
| How does it start again? | After a pause it lets one trial call through. A success ends the trouble. A failure starts another full pause. |
| Where does the time come from? | Every call carries it, in whole milliseconds, and times never go backwards. There's no timer. |
| How do I tell one call from another? | By its name. A name can't begin again until its call has finished. |
| Will the rule for stopping change? | Yes. Expect slow calls to count as failures, and a rule on the share of failures. |
| Do many callers share one breaker? | Yes. Design for one call at a time, then be ready to say what breaks when two arrive together. |

So we build four things.

- Failures in a row stop the calls, at once.
- After a pause, the breaker tries the service again, and goes back to normal only when that works.
- The program hears about every change, with its time.
- What counts as a failure, and the rule for stopping, can each change alone.

Two promises sit above the rest. Nothing throws: a report about a call that isn't out returns false and changes nothing. And a result counts only if the breaker hasn't changed since its call began.

We leave out the remote call itself, what the page shows instead of a price, and real clocks. One breaker guards one service.

## Step 1: Stop asking a service that is down {#fail-fast}

Asha waits a whole second for a price that never comes. Ben does too, and Cara. Finn arrives at 1,300 and is about to do the same, because no page knows what happened to the others.

{{figure: waits@alone}}

> Think first: Three shoppers have each waited a second for nothing. What should happen to the next one, and who knows enough to decide it?

Could each page count its own failures? Each has seen one call, so nobody ever counts to three. Somebody must see them all.

So put one object between the pages and the service, shared by every page: Breaker. A page talks to it twice for each call. It calls `begin` before, and gets true or false: may this call go? It calls `finish` after, and says how the call went.

The breaker counts failures in a row. A success puts the count back to 0, so one bad call on a good day means little. At three, it opens.

{{figure: count}}

The words come from the switch on the wall. *Closed*, the current flows, and calls go through. *Open*, nothing does. They're easy to hear the wrong way round.

While the breaker is open, `begin` says false and the page moves on. Saying no at once, when a wait would be wasted, is called **failing fast**.

{{figure: waits}}

Cara's failure at 1,200 is the third, so the breaker opens then. Finn gets his false at 1,300, and doesn't wait at all.

It isn't free. A page that forgets to report hides a failure. And three shoppers still pay in full before the fourth is spared.

There's a bigger hole. While the breaker is open, no call goes out. With no calls there's no success, so nothing will ever close it.

## Step 2: End the pause without a timer {#pause}

The delivery service is mended at 1,600, and nobody finds out. The breaker opened at 1,200, and it says no to everyone, for good.

It needs a pause, often called a cooldown: 500 milliseconds here.

> Think first: The breaker opened at 1,200 and the pause is 500. Nobody calls until 1,750. Who ends the pause, and when did it end?

| Option | Verdict |
|---|---|
| A timer that closes the breaker when the pause ends | Works at a cost: something else now changes the state behind every caller, and a test must wait for a real clock |
| Work it out from the time on the next call | Our pick |

The breaker remembers when it opened. The pause is over at the opening time plus the pause: 1,700.

Nothing has to ring at 1,700. Every call to the breaker carries its time. So the first thing each call does is bring the breaker up to date: is it open, and has the pause run out? If nobody calls until 1,750, nobody could have noticed.

{{figure: clock}}

For now, let the breaker simply close again when the pause ends.

The cost: even asking for the state can now change it. So every method that carries a time must bring the breaker up to date first, and one that forgets answers with an old state.

And the pause is a guess. It may end too early.

## Step 3: Send one trial call first {#half-open}

Suppose the service is still down when the pause ends. The breaker closes and lets everyone in, so the next three shoppers pay for a pause that was too short. Gita, Hugo and Iris each wait a second for nothing.

{{figure: after-pause@everyone}}

> Think first: The pause is over, but we can't be sure the service is back. How do we find out without risking everyone?

Let one shopper find out for everybody. After the pause the breaker is neither closed nor open. It's **half-open**, a third state: one call goes through, the trial, and the rest are turned away while it's out.

The trial decides. If it succeeds, the breaker closes. If it fails, the breaker opens again for another full pause, counted from the moment it failed.

{{figure: after-pause}}

Now Gita alone waits, and her failure at 2,750 starts another full pause. In our real evening the service is back: she succeeds at 1,850, and the breaker closes.

{{figure: states}}

{{fig:states}} is the whole life of a breaker. How should the code hold it?

| Option | Verdict |
|---|---|
| A flag for open, and a flag for trying | Works at a cost: two flags make four pairs, and "not open, but trying" means nothing |
| A class for each state | Works at a cost: each holds a line or two, yet every one needs the same count, the same pause and a way to name the next state |
| One state value in Breaker, and an if where the states differ | Our pick |

Here's the method that brings the breaker up to date. `moveTo` changes the state, and step 10 shows it whole.

{{code: Breaker.advance}}

It dates the move at 1,700, when the pause ended, not when a call noticed. Step 6 shows why.

One shopper is now the test, and may wait a second for nothing. While she's out, everyone else is turned away, even if the service is already well.

But the breaker believes any result it's handed while half-open. It never asks whose it is.

## Step 4: Know which calls are out {#in-flight}

Finn was turned away, and his page still reports to the breaker. He tried again at 1,760, with Gita's trial out, and got false. His page's clean-up code still ran, and said "failed" at 1,770. The breaker took that for the trial's result, and opened.

{{figure: turned-away@unlisted}}

> Think first: Finn was turned away, and his page reports a failure anyway. How can the breaker tell that this isn't the trial's result?

We could ask every page not to report a call that was turned away. That holds until one page forgets.

So the breaker keeps the names of the calls **in flight**: let through, and not yet finished.

- A `begin` that gets true puts its name in the list.
- A `finish` takes the name out.
- A `finish` for a name that isn't there returns false and changes nothing.

{{figure: turned-away}}

Finn's name isn't in the list, so his report at 1,770 gets false, and Gita's trial goes on.

The list answers a second question too. Say Dev presses again at 1,740, just before Gita. His first call, from 800, is still out, so `begin` refuses the name.

That check must come before a trial is handed out. The other way round, Dev would use up the only trial and still be refused. Gita would then be turned away, with no trial out to end it.

The price: a call that never finishes stays in the list for good, and its name can't begin again. If it's the trial, the breaker stays half-open and turns everyone away. So every page must give up at some point and say so. *A call that never comes back*, in Go deeper, gives the breaker a limit of its own.

Dev's first call belongs in that list, because it did go out.

## Step 5: Ignore a result from an earlier state {#late-result}

This is the problem from the start. Gita's trial is out, and at 1,800 Dev's page gives up. His name is in the list, so his failure counts as the trial's, and the breaker opens.

Gita has her price at 1,850. Yet when Finn tries again at 2,000, he's still turned away from a service that works.

> Think first: Dev's call began before the breaker opened, and fails while Gita's trial is out. What should his failure do, and how can the breaker tell?

Dev's call tells us how the service was at 800, not how it is now. So a result should count only if nothing has changed since its call began.

| Option | Verdict |
|---|---|
| Forget every call in flight when the state changes | Breaks: Dev's call was let through, so his `finish` must say true, and now it says false |
| Stamp each call with the name of the state | Breaks: Ella began while closed and fails at 1,900, when it's closed again, so her old failure is counted |
| Stamp each call with a number that only goes up | Our pick |

Give the breaker a number that goes up by one at every change of state, the **epoch**. It's 0 at the start, then 1 open, 2 half-open and 3 closed again.

Each call now gets a small object of its own, Call, stamped with the epoch as it begins. So the list of names becomes a map, a table that finds a Call by its name. When a call finishes, compare the two numbers.

1. Equal: the state is the one the call began in, so the result counts.
2. Different: the name is freed, `finish` returns true, and it stops there.

{{figure: stamps}}

The stamp is one line in `begin`, and the comparison one line in `finish`. Here are those lines, copied from the finished methods.

```java
inFlight.put(name, new Call(name, at, epoch));  // in begin

Call call = inFlight.remove(name);              // in finish
if (call == null) return false;
if (call.epoch != epoch) return true;
```

```python
self.in_flight[name] = Call(name, at, self.epoch)  # in begin

call = self.in_flight.pop(name, None)              # in finish
if call is None:
    return False
if call.epoch != self.epoch:
    return True
```

The Call also keeps the time it began, for step 7. Now run the whole evening.

{{figure: outage}}

Every change of state starts the count afresh, so Cara's row in {{fig:outage}} says 0, not 3.

Slow down at two more rows. At 1,800 Dev's stamp is 0 and the epoch is 2, so nothing moves. At 1,900 Ella's stamp is 0 and the epoch is 3. The state has the same name as when she began, and her failure still isn't counted.

The cost is one number in each call. We also throw away a late success.

The outage now ends as it should, but the people who run the shop can't see any of it.

## Step 6: Tell others about each change {#tell-changes}

"When were prices off last night?" The shop asks, and the breaker can only say what it is now. It opened, tried and closed, and kept no word of it.

> Think first: The shop wants a record of every change, and later perhaps an alarm. Where does that code go?

Every change of state already happens in one method, so there's one place to speak from. Writing the log right there is fine for one log. An alarm would be a second job in there, and each new wish would open the state machine again.

Instead, let anything that wants to hear register with the breaker, as a StateListener. That's an interface: a type that only names the methods a class must have. This one has a single method, `changed`, which gets the time, the state before and the state after.

The breaker tells each listener in its list, and never learns what they do. This is the **observer pattern**. Python needs no such type: any object with a `changed` method will do.

TransitionLog is the first listener. It writes a line for each change.

{{code: TransitionLog.changed}}

Something must now build the breaker and its log, and join them. So add a thin class in front, CircuitBreaker, the only one the pages see. It passes each call along, and it hands out the log.

{{code: CircuitBreaker.transitions}}

{{figure: told}}

Follow Gita's `begin` in {{fig:told}}. Her call comes at 1,750, finds that the pause is over, and so causes the move to half-open. The log's line says 1,700.

{{figure: lines}}

That's on purpose. 1,700 is when the pause ended. 1,750 only says when somebody next looked, and on a quiet night that could be an hour later.

A listener runs inside the breaker's own call, so a slow one makes a shopper wait. And the log only grows, so a program that runs for months needs a limit on it.

The shop trusts its log. Then comes an evening of slow pages, and the log is empty.

## Step 7: Ask whether a call failed, apart from the count {#slow-calls}

Prices come back, but each takes 900 milliseconds. Hugo, Iris and Jay all wait nearly a second, and each page reports a success. The breaker sees a perfect evening and stays closed.

{{figure: slow@calls}}

> Think first: Three calls succeed, and each takes 900 milliseconds. Who should say that's a failure, and what does it need to know?

Two questions were hiding in one. Did this call fail? And have enough of them failed? So far the page has answered the first.

Could the page report false when its call was slow? The limit would then live in every page, and changing it would mean changing them all.

Give the question a small class of its own, FailureCheck. A call failed if the page said so, or if it took longer than a limit. The time it took is the finish less the begin, which Call kept.

{{code: FailureCheck.failed}}

The count hears "failed" and never learns why. A trial is asked the same question, so a slow trial is a failed trial.

{{figure: slow}}

With a limit of 300, the same three calls are three failures in a row, and the breaker opens at 11,100. A call that takes exactly 300 isn't slow. The check starts switched off, and a limit of 0 switches it off again.

Set too low, the limit turns shoppers away from a service that works.

Each failure is now judged well. They are still only counted in a row.

## Step 8: Judge the last few results {#failure-share}

One of the delivery service's two machines breaks, and every second call fails. Kim fails, Leo succeeds, Maya fails, Noor succeeds. Half the shoppers get no price, and the count never gets past 1.

{{figure: share@in-a-row}}

> Think first: Every second call fails, and three in a row never comes. What should the breaker look at?

"In a row" is the wrong question here. Ask what share of the calls failed. Not of every call since the start: after a thousand good ones, it would take a thousand bad ones to reach half.

So keep the last few results, 4 here, and open when at least half of them are failures. When a new result comes in, the oldest drops out. That's a **sliding window**. The rule is a class of its own, FailureRate.

{{figure: share}}

Decide nothing until the window is full. Kim's failure is one out of one, which is 100 percent and means little. Noor's result fills the window: two of the four failed, so the breaker opens at 350. It opens on a success, which looks odd, but her result only completed the count.

{{code: FailureRate.record}}

A running count of failures saves adding the window up again. The last line compares whole numbers, so nothing is rounded.

The rule remembers a whole window, not one number. It's also slower to start, since a full window must come in after every change of state. And four is only for following by hand. A real shop would use far more, because four results prove little.

We now have two ways to decide, and the breaker calls only one of them.

## Step 9: Put both rules behind one question {#swap-rule}

The shop wants to change from one rule to the other while the program runs. The breaker would have to ask "which rule?" when a result comes in. It would ask again each time the state changes, to start the right count afresh.

{{figure: swap@asking}}

> Think first: Two rules, and the shop wants to change between them while it runs. What does the breaker need from a rule?

Look at what it needs from either rule, and it's the same two things. Here's a result: should we open now? And: start afresh.

Put those two methods, `record` and `reset`, in an interface, TripRule. Then move the count in a row out of the breaker into a class beside FailureRate, ConsecutiveFailures.

{{code: ConsecutiveFailures.record}}

The breaker holds one TripRule and never asks which. Rules with the same methods in classes of their own, so one can be swapped for another, are the **strategy pattern**.

{{figure: swap}}

Choosing a rule takes one method in the breaker, and one on the front class that builds the new rule.

{{code: Breaker.useRule}}

{{code: CircuitBreaker.useRate}}

`FailureRate.of` returns null, or `None` in Python, for a rule that makes no sense, such as a window of 0. The breaker then says false, and the old rule stays.

A new rule starts with no memory. Say Asha and Ben have failed when the rule is changed. Cara's failure is then the first result in an empty window, and the breaker stays closed.

A third rule that judges results one by one is a new class, plus one more method on the front class to choose it.

Opening is in good shape. Closing still hangs on one trial.

## Step 10: Ask for several good trials {#more-trials}

The delivery service comes back weak. One trial gets lucky, the breaker closes, and the waiting crowd knocks the service over again. The shop wants three good trials before it closes.

> Think first: We want three good trials before the breaker closes. What must it count, and what if the second one fails?

Half-open needs two small counts: how many trials have started, and how many succeeded. Give them a class of their own, Trials. It answers two questions.

May one more trial start?

{{code: Trials.tryStart}}

Was that the last success we needed?

{{code: Trials.succeed}}

All of them must succeed, and the first failure opens the breaker again.

{{figure: trials}}

{{fig:trials}} gives the three trials to Gita, Hugo and Iris, and runs both endings. In the second, Hugo fails at 1,860, so the breaker opens until 2,360. Iris's success at 1,870 has an old stamp by then, and step 5 already ignores it.

That was the last part, so here are the three methods of Breaker that use them all. Read `begin` as a list of checks, each from a step you know.

- Bring the breaker up to date: step 2.
- A name already out, or an open breaker: steps 4 and 1.
- Half-open, with enough successes already: close first. That happens when `setTrials` lowers the count while trials are running, and without it no call would ever get in again.
- Half-open, with no trial left: steps 3 and 10.
- Otherwise let it through, with a stamp: step 5.

{{code: Breaker.begin}}

`finish` is the same kind of list.

- A name that isn't out, then an old stamp: steps 4 and 5.
- Did the call fail? Step 7.
- Half-open, the trials decide: steps 3 and 10.
- Closed, the rule decides: step 9.

{{code: Breaker.finish}}

And one method makes every change of state. It raises the epoch, starts the rule and the trials afresh, notes when it opened, and tells the listeners.

{{code: Breaker.moveTo}}

{{figure: twist-trials}}

{{fig:twist-trials}} shows what several trials changed: one new class, two changed, and the rest untouched.

If the service is still down, three shoppers now wait, not one. On a quiet night the third may be a long time coming.

And every check in `begin` has been one caller's at a time. Two shoppers might press at the same instant.

## Step 11: Let in two callers at the same instant {#two-callers}

Set the breaker back to one trial. Say Finn's second try arrives at 1,750, the same instant as Gita's, and not at 1,760. Two trials go out when one is allowed, and Gita's good one is ignored.

Each runs on a thread of its own. A thread is one line of work inside a program, and two of them can run at once.

> Think first: Two shoppers press at 1,750, when the pause is over and one trial is allowed. What can go wrong between looking at the state and changing it?

{{figure: race}}

Each call looks, and each sees that the pause is over. Gita's moves the breaker to half-open, starts the trial and is stamped 2. Then Finn's thread moves it to half-open again. The epoch becomes 3, the count of trials goes back to 0, and he's let through too.

So the log says `1700 half-open` twice. At 1,850 Gita succeeds with stamp 2 against epoch 3, and her good trial is ignored.

Looking and then changing are two steps, and the other thread fitted in between. That's a **race condition**: a result that depends on who gets there first. Python runs one thread at a time, but it can switch between those two steps, and that's enough.

The cure is a lock: something only one thread can hold, while the others wait for it. The question is where it goes.

| Option | Verdict |
|---|---|
| A lock inside Trials, around its check and its count | Breaks: Finn's thread stands between seeing that the pause is over and moving the breaker, and Trials guards neither |
| One lock, held from `begin` until the page has its answer | Breaks: one shopper at a time may ask for a price, so in an outage each waits a second behind the one in front |
| One lock on the front class, held for one method at a time | Our pick |

Each public method takes the lock, does its few steps, and lets go. The remote call happens between `begin` and `finish`, so it runs outside the lock, and many shoppers can wait for prices side by side.

```java
public synchronized boolean begin(String call, long at) {
    return breaker.begin(call, at);
}

public synchronized boolean finish(String call, long at, boolean ok) {
    return breaker.finish(call, at, ok);
}

public synchronized List<String> transitions(long at) {
    breaker.advance(at);
    return log.snapshot();
}
```

```python
def begin(self, call, at):
    with self.lock:  # threading.Lock(), made in __init__
        return self.breaker.begin(call, at)

def finish(self, call, at, ok):
    with self.lock:
        return self.breaker.finish(call, at, ok)

def transitions(self, at):
    with self.lock:
        self.breaker.advance(at)
        return self.log.snapshot()
```

In Java, `synchronized` takes the object's own lock. The other public methods take it the same way: `state`, `setSlow`, `useRate` and `setTrials`. Asking for the state can end the pause, and `finish` reads what the other three change.

The code the tests run has no lock, because the tests make one call at a time. Where real threads call, add it as above.

{{figure: race-locked}}

{{fig:race-locked}} is the same instant again. Gita's `begin` ends the pause and starts the trial. Finn's waits its turn, finds a trial out, and gets false.

Calls on one breaker now take turns, for the few steps a method takes. *What the one lock costs*, in Go deeper, says when that starts to hurt.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Read it from the top. The pages talk to CircuitBreaker, which holds the lock. The lock is shown here because real callers need it, and the tested code leaves it out.

Breaker holds the state and the calls in flight. It asks FailureCheck whether a call failed, its TripRule whether to open, and Trials whether a trial may start and whether it may close. It tells every StateListener about each change, and TransitionLog is the one we have.

Here's an ordinary call through all of it, after the outage.

{{figure: good-call}}

Each class has its own reason to change. A new sign of failure opens FailureCheck. A new rule is a new class, and a method to choose it. Breaker opens when the life of a call or of a state changes.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who calls what, when it opens, what's left out |
| 10 | Steps 1 to 3: the count, the pause, the trial |
| 10 | Steps 4 and 5: who is out, and the late result |
| 4 | Step 6: telling the program |
| 8 | Steps 7 to 9: slow calls, a share of failures, one question for both |
| 4 | Step 10: several trials |
| 4 | Step 11: two callers at once |

Draw a line of time early and put real calls on it. It shows the late result, which a drawing of the states hides. Then write `begin` and `finish` in full, since those are the two people get wrong.

If time runs short, speak the second rule and the trials instead of writing them. Keep the late result and the two callers.

Then expect a push or two. The usual ones are a call that never returns, a pause that grows, many endpoints, and a count of refusals. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one outage on one clock, and let each moment break the design.

1. Three waits for nothing: one shared count that opens.
2. Nothing closes it: a pause, worked out from the next call's time.
3. A pause that was too short: one trial goes first.
4. A report from a page that was turned away: a list of calls in flight.
5. An old failure during the trial: a stamp on every call.
6. A shop that couldn't see it: listeners, and a log.
7. Three slow successes: a check of its own for what failed.
8. Every second call failing: the share of the last few results.
9. Two rules: one question for both.
10. A service that came back weak: several trials, counted apart.
11. Two callers at one instant: one lock, with the remote call outside it.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Name the classes that change, and the ones that don't, before any detail.

### A call that never comes back {#never-returns}

"Some calls never return, and their callers hang. How would you treat a call that has been in flight too long?"

{{figure: twist-timeouts}}

Give the breaker a limit on how long a call may be out. Call already knows when it began. So when the breaker is brought up to date, it first looks for calls past the limit, oldest first. Each leaves the list as a failure, dated at its start plus the limit. Then it checks the pause, as before.

With a limit of 1,500, Gita's lost trial fails at 3,250, and the breaker opens for another pause. Hugo, the next shopper, becomes the trial at 3,800. If her page does report in the end, her name isn't in flight, so it gets false.

An expired call goes through the same stamp check as any other. One from an older state only frees its name, and its failure is ignored.

In the code, the second half of `finish` becomes a method of its own, shared by expired calls and reported ones. CircuitBreaker gets one setter. The rules, Call and the log stay as they are. Cancelling the remote call is still the page's job.

### A pause that grows {#longer-pause}

"Each time a trial fails, wait twice as long before the next try, up to a cap. Where does that go?"

{{figure: twist-backoff}}

A service that's down for an hour gets a lot of trials, and each costs a shopper a wait. So a small new part answers one question: how long is the next pause? It remembers the last one and doubles it, up to the cap.

Breaker asks it each time it opens, and resets it when it closes. In the evening where Gita's trial fails at 2,750, the breaker stays open until 3,750, not 3,250. The next failed trial brings a pause of 2,000.

The constructor takes the cap. The rules, FailureCheck, Trials and the log don't change.

### Twenty endpoints, twenty breakers {#many-endpoints}

"One client talks to twenty endpoints of the service, and one bad endpoint must not block the others. What changes?"

An endpoint is one thing you can ask a service for, such as prices or tracking.

{{figure: twist-endpoints}}

Only one class is new: a map from an endpoint's name to its CircuitBreaker, which makes a breaker the first time a name is used. Each page now says which endpoint it wants. The breaker itself doesn't change, because it never kept anything that all breakers share.

Two callers may ask for a new name at once. If both look and both make one, they hold two different breakers and neither sees all the failures. So looking up and making is one step, under the map's own lock.

Use names from a short fixed list. A raw address such as `/orders/62` is a new name for each order. The map would grow without end, and hardly any breaker would count to three.

### Counting the calls turned away {#count-refusals}

"Operations want to count how many calls were turned away, per state. How would you add that?"

{{figure: twist-rejections}}

StateListener can't help as it is. It hears only changes, and a refusal changes nothing. So a refusal is a second kind of event, with its own small interface, RefusalListener: the time, and the state the breaker was in. RefusalCount listens and keeps a number for each state.

Breaker tells it at each place where `begin` says no. CircuitBreaker gets a call to read the counts. The rules and TransitionLog stay the same, and a listener only hears, so it can't change an answer.

In our evening Finn is refused twice: once while open, at 1,300, and once while half-open, at 1,760. Keep a second press like Dev's in step 4 out of those numbers: it's refused for its name, not for the state.

### A window of time, not of calls {#last-ten-seconds}

{{figure: time-window}}

On a quiet night, the last four results may reach back an hour. In {{fig:time-window}} two of them failed, so our rule opens the breaker, though the last two calls were fine.

A rule over the last ten seconds would say nothing here, since one result proves nothing. So it needs two settings: how far back to look, and the least number of calls before it decides.

This isn't just a new class. A rule gets only a yes or no from the breaker, and this one needs the time of each result. So `record` gains a time, which changes TripRule, both old rules and one line in `finish`.

A busy service would fill ten seconds with thousands of results. Keep one pair of counts for each second instead, the calls and the failures, and drop the oldest second as time moves on.

### What the one lock costs {#lock-limit}

{{figure: lock}}

Each method does a few steps in memory, so the turns in {{fig:lock}} are short, and the long waits for prices overlap freely. Three things can spoil that.

- **A slow listener.** An alarm that sends a message does it while the lock is held, so every caller waits. Let the listener only put the change in a line, under the lock. A thread of its own sends them, in order.
- **A listener that calls back in.** If it asks CircuitBreaker for the state, it waits for a lock its own thread already holds. Python's plain `Lock` then waits for ever. Java's `synchronized` lets the same thread in again.
- **The clock.** Our calls bring their times in, and times must not go backwards. If each thread reads the clock and then waits for the lock, a later time can get in first. With a real clock, read it inside the lock.

Each server has its own breaker, in its own memory. So with ten servers, each must see its own three failures before it opens. A restart starts closed, with an empty log, and learns again from its first failures.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Give each job a file, named after the job.

- The class the pages use: `solution.py`, or `CircuitBreaker.java`.
- The states and the calls in flight: `breaker.py`, or `Breaker.java`.
- One call, and whether it failed: `calls.py`, or `Call.java` and `FailureCheck.java`.
- The rules: `rules.py`, or `TripRule.java`, `ConsecutiveFailures.java` and `FailureRate.java`.
- The trials: `trials.py`, or `Trials.java`.
- The log: `reporting.py`, or `StateListener.java` and `TransitionLog.java`.

{{timeplan}}

Get the three states and the late result right before anything else. Then add the log, since it shows you what the breaker did. The rules come next, and the trials last. Keep time for a demo that runs the evening, prints the log, and then changes the rule.

Then expect these.

- "Why is there no class for each state?" Each would hold a line or two, as step 3 says.
- "Why is there no timer?" Every call brings its time, from step 2. A test needs no waiting.
- "Where does a new rule go?" Open FailureRate, the class step 8 added, and show the two methods.

### In an implementation round {#stage-by-stage}

The work comes in four parts. The code in the steps is the finished version: leave out what a later part adds until you get there.

**Open, fail fast, try again** is steps 1 to 5. These tests catch people:

- a late failure and a late success, both from an older state
- a `finish` for a call that was refused, which returns false
- a name that's still out after the state has changed
- a pause of 0, where the breaker opens and turns half-open at the same time

**Report every change** is step 6. The half-open line must carry the time the pause ended, not the time of the call that noticed.

**Other ways to fail** is steps 7 to 9. These tests catch people:

- a call that takes exactly the slow limit, which isn't slow
- a window that isn't full yet
- a window of 0, or a percent above 100, which return false and change nothing

**Several trial calls** is step 10. These tests catch people:

- one trial failing while others are still out
- a number of trials below 1, which returns false
