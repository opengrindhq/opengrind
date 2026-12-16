## The question {#question}

Design a publish-subscribe system inside one program. A publisher sends a message to a named topic. Everyone who follows that topic gets a copy, and takes it when they're ready. A slow follower must never hold anyone else up.

{{figure: match-day}}

We'll follow one football app. Omar, the commentator, publishes short messages to a topic called match. Ben follows it, and so does Ann.

Ann's phone is fast. Ben is on a train, and the part of the app that sends to his phone is stuck for seconds at a time. Cara joins later, just before half-time.

Here's one problem to keep in mind. In the break, Omar publishes "second half" to Ben, Ann and Cara. The program has picked Ben's name from the list, and hasn't given him his copy yet.

At that moment Ben leaves match, and is told it's done. Then his copy arrives, as {{fig:half-left}} shows.

{{figure: half-left}}

What does Ben read next, and do Ann and Cara get theirs? Step 10 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| Do topics and subscribers have to be created first? | No, a name is enough. Following the same topic twice is refused. |
| Does somebody who joins late see older messages? | No, only what's published after they joined. A message to a topic nobody follows is lost. |
| Does a subscriber get called, or does it come and ask? | It asks. `poll` hands out the oldest waiting message at once, as `match:goal`, or the empty string. |
| Somebody follows two topics. In what order do messages come? | In the order they were published, across all their topics. |
| What if a subscriber is slow, and messages pile up? | Each may have a fixed number waiting. When that's full, the oldest is thrown away. |
| Somebody leaves a topic. What about its messages still waiting for them? | They go too. After leaving, nothing of that topic reaches them. |
| Will every subscriber want every message? | Not always. Expect one who wants only the newest of a topic. |
| Can two calls arrive at once? | The tests make one call at a time. Be ready to say what breaks with two. |

A **subscriber** is anyone who gets messages. We call the subscribers of one topic its followers.

So we build five things.

- Follow and leave a topic by name.
- Give every follower its own copy of each new message.
- Let a subscriber take its messages when it's ready, oldest first.
- Say how many of its messages were thrown away.
- Keep only the newest message of a topic, for those who ask.

Two promises sit above the rest. A slow subscriber never holds up a publisher or another subscriber. And nothing throws: a name nobody has used gets an empty answer.

We leave out messages kept on disk, so a restart loses followers and messages alike. We also leave out more than one machine, patterns in topic names, and checking that a message was dealt with after it was taken.

## Step 1: Let a topic keep the list {#one-topic}

Omar types "kick-off", and nothing in the program knows that Ben and Ann want it. Omar shouldn't have to know either.

> Think first: Publisher, subscriber, topic, message. Which one needs a class first, and what does it remember?

Omar's code could keep the list itself. But then every publisher must know every follower, and a second commentator needs a copy of the same list.

So put something between the two sides: a topic. It has a name and a list of followers. Omar hands it a message, and the topic goes down its list and gives each follower a copy.

{{figure: nouns}}

Give a class only to a noun with something to remember. A publisher is whoever calls `publish`, so Omar gets no class. Ben and Ann are names on a list. For now, a message is only a piece of text.

What does the topic do with each name? For now, the simplest thing: beside the name it keeps a **callback**, a piece of code to run when something happens. Ben's callback sends the message to Ben's phone.

{{figure: map@one-topic}}

So the first design is one class, Topic. Its `publish` runs each follower's callback, one after another, and then returns.

It's small, and it works while every phone is quick. But Ben is first on the list, and his train has just gone into a tunnel.

## Step 2: Give each follower a mailbox {#own-mailbox}

Ann's phone is fast, and she still waits for Ben. Sending to his phone takes ten seconds in the tunnel. For those ten seconds Ann has no kick-off, and Omar's `publish` hasn't returned.

{{figure: waiting@inside}}

> Think first: Sending to Ben takes ten seconds. How can publish return, and Ann get her copy, without waiting for him?

Putting the fast phones first doesn't help Omar, whose call still ends when Ben is done. You could start a thread for each message, a separate line of work that runs beside the others. Then Omar is free, but a hundred messages into the tunnel are a hundred stuck threads, and they may finish in any order.

The trouble is that publishing runs Ben's code. So split the work in two. Publish only puts a copy somewhere, and the follower takes it when ready.

That somewhere is a queue: a line where the oldest comes out first. How many queues do we need?

| Option | Verdict |
|---|---|
| One queue for the topic, and everybody takes from it | Breaks: a message Ann has taken is gone, so Ben never sees it |
| One queue for the topic, and a bookmark for each follower | Works at a cost: nothing can go until the slowest bookmark has passed it, so Ben decides how much is kept |
| A queue for each follower | Our pick |

So each follower gets a Mailbox. Publish adds one copy to each, and returns. The follower comes and asks with a call, `poll`. Inside the mailbox that's the method `take`, which hands out the oldest, or says at once that there's none.

{{code: Mailbox.take}}

{{figure: waiting}}

{{fig:waiting}} shows both ways of spending those ten seconds. Ben is still slow. But he's slow after his poll has returned, when nobody is waiting on him.

The cost is a line of waiting messages for each follower. And a message no longer arrives by itself, since the follower must come and ask.

Ben isn't asking. His tunnel is long, and his mailbox keeps growing.

## Step 3: Decide what a full mailbox does {#full-mailbox}

Ben never polls, so his mailbox grows without limit, until the program runs out of memory. One match won't do that. But enough quiet followers, over enough matches, stop the app for everybody.

So give a mailbox a fixed number of places. Ours has three. That makes it a **bounded queue**: a queue with a fixed number of places, and a rule for when they're full.

{{figure: full@arrives}}

> Think first: Ben's mailbox is full and "penalty" arrives. What should happen, and to whom?

| Option | Verdict |
|---|---|
| Make the publisher wait for a free place | Breaks: Omar waits for Ben again, and Ann waits behind Omar |
| Refuse the new message | Works at a cost: nobody waits, but Ben reads "kick-off" in the second half and never hears of the penalty |
| Throw away the oldest | Our pick, and the rule we were given |

Kick-off goes, and penalty takes the place at the back. Ben missed the start, but what he reads is recent.

{{figure: full}}

The rule lives inside the mailbox, so `publish` looks the same whether a mailbox is full or not.

{{code: Mailbox.offer}}

The method also counts what it throws away. Step 8 is about that number.

What does Omar notice? Nothing. `publish` returns how many followers the message was queued for. That's 2 here, Ben and Ann. Kick-off being thrown away doesn't change it, since penalty did go into Ben's mailbox.

Messages are now lost on purpose. That suits a commentary. It would be wrong for payments, where the publisher should be told no instead. And if somebody asks for fewer than one place, we give them one.

So far Ben follows one topic. He's about to follow a second.

## Step 4: One mailbox for all his topics {#one-mailbox}

Ben reads "new coach" before the goal, though the goal came first. He now follows news as well, and each topic made him a mailbox of his own. When he polls, nothing says which of the two holds the older message.

{{figure: two-topics@apart}}

> Think first: Ben follows match and news, and wants everything in the order it was published. How many mailboxes does he need, and who keeps them?

You could number every message, and let poll take the lowest. The order comes out right. But poll then looks through every topic Ben follows, and his three places become three for each topic.

Order across topics needs one line. So a mailbox belongs to a subscriber, not to a topic. Then somebody above the topics must own the mailboxes.

That's the **broker**: the class in the middle that knows every topic and every mailbox. It keeps two maps. A map finds a value by its key, and here the keys are names. One map leads from a topic's name to its Topic, the other from a subscriber's name to their Mailbox. When Ben follows news, the broker finds the mailbox he already has, and hands that one to the topic.

{{figure: two-topics}}

Run it. Ben has corner, goal and penalty waiting. He polls once and gets `match:corner`. Then news publishes "new coach", which returns 1, and {{fig:two-topics}} shows what he holds: goal, penalty, new coach.

One mailbox now mixes topics, so a message must say where it came from. It becomes a small class.

{{code: Message}}

It never changes once it's made, so all the followers can share one. "A copy for each" means a place in each mailbox.

The three places are shared too. A busy topic can push out the only message of a quiet one.

The broker knows every name now. But we haven't said exactly when a name gets on a topic's list, or how often.

## Step 5: Let the list decide who gets it {#who-gets-it}

Ann taps Follow a second time, and each message now reaches her twice, because a plain list holds her twice. And Cara, who joins just before half-time, was promised nothing old. Both depend on one thing: who is on the list.

> Think first: Cara joins just before half-time and must get nothing old. What does the topic have to remember to make sure of that?

The topic could keep every message with its time, and send Cara the ones after she joined. She'd get the right ones. But it would store a whole match that nobody will ask for.

Start with Ann. Make the list a map keyed by the subscriber's name, so a name is on it once or not at all. What the name leads to is a **Subscription**: one subscriber following one topic, with the mailbox their copies go to.

A second follow finds the name, changes nothing, and returns false. The code for that comes in step 9, when following takes one thing more.

Now one rule covers everybody. A message goes to the subscriptions on the list when it's published, and to no one else.

{{code: Topic.publish}}

`deliver` means "put it in that follower's mailbox". The broker only finds the topic.

{{code: Broker.publish}}

{{figure: late}}

Cara wasn't on the list at the goal, so there's nothing old to hold back from her. When Omar publishes half-time it returns 3, and it's the only thing she has. Ben's mailbox was full, so his goal goes to make room.

The topic keeps followers and never messages. So a message is gone once it's handed out, and one published to an empty topic returns 0 and is lost.

All of these names had been used before. Now Dana polls, and nobody has ever heard of Dana.

## Step 6: Answer for a name nobody has used {#unknown-names}

Dana's phone polls before Dana has followed anything, and the call throws, because there's no mailbox under that name. We were told that nothing throws.

{{figure: front@asked}}

> Think first: Dana has never followed anything, and polls. What comes back, and should Dana have a mailbox afterwards?

We could make a mailbox on the spot and poll that. The answer would be right, but every misspelt name would leave an empty mailbox behind for good.

Let "nothing" be a normal answer instead. The broker looks the name up. If there's no mailbox it hands back nothing, just as it does for an empty one.

{{code: Broker.poll}}

Callers meet a thin class in front, PubSub, with the methods we were asked for. Its `poll` calls the broker's, which calls the mailbox's `take`. On the way back, PubSub turns nothing into each method's own answer. For `poll`, that's the empty string.

{{code: PubSub.poll}}

{{figure: front}}

How many are waiting for Dana? `pending` says 0, and no mailbox is made. Publishing "rain" to weather, which nobody follows, returns 0 and makes no topic.

Only `subscribe` makes a topic or a mailbox. So that's also where an empty name is refused, before anything is made.

An empty message is different from no message. Published to match, it comes out as `match:`, so nobody can take it for an empty mailbox.

The price is that a misspelt name looks just like a quiet one, since both give the empty string.

Everybody can join now. But Ben has had enough of the match, and nobody can leave.

## Step 7: Leave, and take the waiting ones too {#leave}

Ben leaves match, and his next poll still says `match:penalty`. We took his name off the list, but two match messages were already waiting in his mailbox.

{{figure: leaving@before}}

> Think first: Ben leaves match while two of its messages wait in his mailbox. What has to change, and in which classes?

Leaving makes a promise: once it returns, no poll gives Ben a message of that topic. The list only governs messages still to come.

Could poll skip topics he no longer follows? That fails if he follows match again before he polls, because the old messages come back to life. Until then they also fill places that new messages need. And we can't empty the whole mailbox, since "new coach" came from news, which he still follows.

So leaving does two things, in this order.

1. Take the subscription off the topic's list.
2. Take that topic's messages out of its mailbox. The others keep their order.

{{figure: leaving}}

Only the topic knows the subscription, and only the mailbox touches what's waiting. So the topic asks the mailbox.

{{code: Topic.remove}}

{{code: Mailbox.removeTopic}}

Leaving a topic he doesn't follow returns false, and changes nothing. After Ben leaves, Omar publishes "second half", and it returns 2, for Ann and Cara. If Ben comes back later, he gets only what's published after that.

Leaving looks at every message waiting for Ben, which is three at most. It can't take back a message he has already polled. And his mailbox stays in the broker's map after his last topic, so the maps only ever grow.

Ben is out of the tunnel. He can tell that he missed something, but not how much.

## Step 8: Count what was thrown away {#lost-count}

Ben asks how many messages he lost in the tunnel, and we can't say. We threw them away on purpose, so we owe him a number.

> Think first: Four of Ben's messages left his mailbox without being read. Which of them should count as lost?

A message leaves a mailbox in three ways. Ben polled it, the mailbox threw it away to make room, or he left its topic. The first he has read, and the third he asked for. Only the second is a loss.

{{figure: ways-out}}

{{fig:ways-out}} goes through all five that have left so far. Kick-off went when penalty came, and goal went when half-time came. Penalty and half-time went because he left. So `dropped` says 2, not 4.

That makes the place for the count easy to find. It's the one line in `offer`, from step 3, that throws a message away. Nothing else adds to it.

Subtracting looks simpler: published minus polled. But six messages went into his mailbox and he polled one, so that says five. It counts the two he gave up by leaving, and "new coach", which is still waiting.

The count is kept in the mailbox, not in the subscription. Leaving a topic removes the subscription, and the count would go with it.

{{code: Broker.dropped}}

It's one number for all his topics. It says how many he lost, and not which, or from where.

Ben knows he lost two. Now he's about to follow a topic where he'd rather lose most of them.

## Step 9: Keep only the newest score {#newest-only}

Ben follows a topic called score, and a stale score pushes out real news. His mailbox holds "new coach", 1-0 and "late trains". Then 2-0 arrives. "New coach" is thrown away, while 1-0, which is no longer true, stays.

{{figure: scores@arrives}}

> Think first: On score, Ben wants only the newest, and on news he wants everything. Where do you put that difference?

For score, a new message should replace the one still waiting. Take the old one out, and put the new one at the back, so messages still come in the order they were published.

{{code: Mailbox.replace}}

The order inside matters. Add 2-0 first, and the full mailbox throws out "new coach" before 1-0 is removed. Replacing first needs no room, so nothing is thrown away and nothing is counted. With no score waiting, the message is queued as usual.

{{figure: scores}}

Now a message can enter a mailbox in two ways. Who knows which one to use?

| Option | Verdict |
|---|---|
| A flag on the subscription, and an `if` in `publish` | Works at a cost: fine for two ways, but each further one opens the method every message goes through |
| A second kind of mailbox that keeps only the newest | Breaks: Ben has one mailbox for all his topics, and he wants every news item in it |
| A way to deliver, held by each subscription | Our pick |

Each way is a small class with one method, `deliver`. EveryMessage queues the message, and LatestOnly replaces.

{{code: LatestOnly}}

In Java both sit behind an interface, DeliveryMode: a type that names the methods a class must have, and says nothing of how they work. Python needs no such type, since any object with a `deliver` method will do.

A subscription now holds a mailbox and a mode.

{{code: Subscription}}

`Topic.publish` stays exactly as it was. It tells each subscription to deliver, and doesn't know how. This shape is the **strategy pattern**: ways of doing one job in classes of their own, so one can be swapped for another.

To make room for the mode, following a topic passes it along. Here is also the line that refuses a second follow.

{{code: Topic.add}}

{{code: Broker.subscribe}}

{{figure: twist-latest-only}}

{{fig:twist-latest-only}} is what to say when you're asked what changed. PubSub has one more call, `subscribeLatest`, which passes the other mode.

Replacing looks through the waiting messages, three at most here. A third way to deliver needs a new class and one more call in PubSub, plus a method in Mailbox if it handles waiting messages in a new way.

Every call so far has waited for the one before it to finish. Ben won't always.

## Step 10: Leave while a message is on its way {#halfway-out}

This is the problem from the start. Omar's "second half" is halfway out: `publish` has picked Ben's subscription, and hasn't put his copy in. Ben leaves match now, and is told it's done. Then his copy goes in.

Go back to the break, before anyone left. Ben holds penalty, new coach and half-time.

> Think first: publish has picked Ben's subscription, and then Ben leaves. What can go wrong, and for whom?

Omar's call runs on one thread and Ben's on another, so they're two callers running at the same time.

{{figure: ghost}}

{{fig:ghost}} shows two things going wrong. Leaving did both its jobs, and the copy still came after. So Ben reads a topic he has left.

Then `publish` goes back to its list, finds that it changed underneath, and throws. Ben was first on the list, so in this example Ann and Cara get nothing. With another order, some of them would have had theirs already.

That's a **race condition**: a result that depends on which of two callers gets there first. The cure is a lock, something only one thread can hold while the others wait for it. The question is where it goes.

| Option | Verdict |
|---|---|
| No lock: copy the list of followers, and publish to the copy | Breaks: nothing throws and Ann and Cara get theirs, but Ben is on the copy, so he still reads "second half" after leaving |
| A lock on each mailbox, and nothing else | Breaks: clearing Ben's mailbox and adding to it are each safe, but the adding still comes second, and the list still changes under `publish` |
| One lock in the broker, held for the whole call | Our pick |

The first is a common answer, because it stops the crash. The late message makes no noise.

So every public method of the broker holds one lock from its first line to its last. Here are the two that met.

```java
synchronized int publish(String topic, String body) {
    Topic found = topics.get(topic);
    return found == null ? 0 : found.publish(body);
}

synchronized boolean unsubscribe(String subscriber, String topic) {
    Topic found = topics.get(topic);
    return found != null && found.remove(subscriber);
}
```

```python
def publish(self, topic, body):
    with self.lock:  # threading.Lock(), made in __init__
        found = self.topics.get(topic)
        return 0 if found is None else found.publish(body)

def unsubscribe(self, subscriber, topic):
    with self.lock:
        found = self.topics.get(topic)
        return found is not None and found.remove(subscriber)
```

In Java, `synchronized` takes the broker's own lock. In Python a plain `Lock` is enough, because no public method of the broker calls another. `subscribe`, `poll`, `pending` and `dropped` take it the same way. Lock only `publish`, and Ben could still leave in the middle of it.

{{figure: ghost-locked}}

In {{fig:ghost-locked}}, `publish` is first. Ben's copy goes in, and it returns 3. Then Ben leaves, and all his match messages go.

Had Ben's leave got the lock first, `publish` would have found two names and returned 2. Either way he ends with only "new coach", and Ann and Cara have "second half".

So the promise of step 7 now holds with two callers. Once `unsubscribe` returns, his mailbox holds nothing of that topic, and nothing of it arrives later. A message he has already polled is still his.

Does Ben's slowness come back with the lock? No. Delivering is only an add to a mailbox, and a poll is only a take. He's slow after his poll has let go of the lock.

That's why the callback of step 1 must never run inside it. A callback that takes a second in there holds everybody up for a second.

The price is that all calls take turns, even on topics that have nothing to do with each other. A topic with very many followers holds everybody up while its list is walked. *When one lock is too slow*, in Go deeper, says what to do then.

The code at the end of this page is what the tests run. They make one call at a time, so it leaves the lock out on purpose. Where callers overlap, add it as above.

## The final design {#final}

Here's the whole system. The broker's `lock` is the one from step 10, which the tested code leaves out.

{{figure: map}}

Callers talk to PubSub. Broker finds the topic or the mailbox by name, and holds the lock. A Topic knows who follows it now, and a Subscription knows how one of them wants their messages.

Mailbox holds what's waiting, and decides what goes when it's full. A DeliveryMode says how a message enters it.

Here's one message through all of it, from Omar to Ann.

{{figure: one-message}}

Ben's copy of it waits in his mailbox until he asks.

Each rule has one home. What a full mailbox does is in Mailbox, who gets a message is in Topic, and what "nothing" looks like to a caller is in PubSub.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who waits for whom, late joiners, what a full queue does |
| 11 | Steps 1 to 3: the topic, the mailbox, a full mailbox |
| 8 | Steps 4 to 6: one mailbox each, the list, unknown names |
| 6 | Steps 7 and 8: leaving, and the count |
| 6 | Step 9: only the newest, and another change or two |
| 9 | Step 10: leaving while a message is on its way |

Say early why the publisher gets no class. Write `offer`, `publish` and `remove` in full, since each carries a rule. The rest can be a name and a line of talk.

If time runs short, speak step 9 instead of writing it. Keep the time for step 10. It's easy to skip, and the first answer that comes to mind is wrong.

Then expect a push or two. The usual ones are a thread for each subscriber, the last message for a new follower, messages that mustn't be lost, and patterns of topics. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one topic that called everyone in turn, and let Ben's train break it.

1. A publisher who shouldn't know the readers: a topic that keeps the list.
2. Ann waiting for Ben: a mailbox for each.
3. A mailbox that never stops growing: a few places, and the oldest goes.
4. Messages read out of order: one mailbox for all a subscriber's topics.
5. A double follow and a late joiner: one entry a name, and only those on the list.
6. A name nobody has used: "nothing" is a normal answer.
7. A message from a topic he had left: off the list, then out of the mailbox.
8. A question about losses: count only what was thrown away for room.
9. A stale score: a way to deliver, held by each subscription.
10. A copy that came after he left: one lock, held for the whole call.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Four of these are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A thread for each subscriber {#own-thread}

"Now each subscriber runs on its own thread and is called back with each message. How is delivery kept apart?"

{{figure: twist-real-threads}}

One thread for each subscriber, a worker, takes from their mailbox and runs their callback. The topic, the messages and the modes stay the same.

The mailbox changes most. A worker can't wait for a message while it holds the broker's lock, or nobody could publish one. So each mailbox gets its own lock, and `take` waits on a condition, which lets go of that lock and sleeps until somebody signals. Here are the mailbox's two methods, then the worker's loop.

```java
synchronized void offer(Message message) {
    if (waiting.size() >= capacity) {
        waiting.pollFirst();
        dropped++;
    }
    waiting.addLast(message);
    notify();
}

synchronized Message take() throws InterruptedException {
    while (waiting.isEmpty() && !closed) wait();
    return waiting.pollFirst();   // null once it's closed and empty
}

void deliverAll(Mailbox mailbox, Consumer<String> callback)
        throws InterruptedException {
    Message message;
    while ((message = mailbox.take()) != null) {
        try {
            callback.accept(message.text());
        } catch (RuntimeException e) {
            System.err.println("callback failed: " + e);
        }
    }
}
```

```python
def offer(self, message):
    with self.changed:  # threading.Condition(), made in __init__
        if len(self.waiting) >= self.capacity:
            self.waiting.popleft()
            self.dropped += 1
        self.waiting.append(message)
        self.changed.notify()

def take(self):
    with self.changed:
        while not self.waiting and not self.closed:
            self.changed.wait()
        return self.waiting.popleft() if self.waiting else None

def deliver_all(mailbox, callback):
    while (message := mailbox.take()) is not None:
        try:
            callback(message.text())
        except Exception as error:
            print("callback failed:", error)
```

The mailbox's other methods take its lock too. The callback runs with no lock held, so one that throws or hangs harms only its own thread. Under the broker's lock, in Python, a callback that leaves its own topic would also wait for itself for ever.

Leaving one topic leaves the worker running. Leaving the last one sets `closed` and wakes it, so it ends. A message already taken may still be handled after he has left.

If Ben comes back, he gets a new mailbox and a new worker. The new mailbox counts from 0, so the broker must copy his old count into it.

His old callback may still be running then, stuck in the tunnel. The new worker would run beside it, and two callbacks for Ben would overlap. If his code can't take that, the new worker first waits for the old one to end. It waits with no lock held, so only Ben's messages are late.

### When one lock is too slow {#more-locks}

Say one topic has a hundred thousand followers. While `publish` walks that list, nobody can even poll. Measure first, then split the lock.

{{figure: lock-order}}

Give each topic a lock, held for the whole walk, and each mailbox a lock, held for one add or one take. Publishing and leaving take the topic's lock first, then a mailbox's. A poll takes only its own mailbox's.

Everybody takes them in that order, so two calls can never each hold what the other needs. And leaving waits for a walk of the same topic to end, so nothing arrives late.

Following needs care too. Two callers may ask for a new topic at the same time, and "look, then make" must be one step. Java's `ConcurrentHashMap` does that with `computeIfAbsent`. In Python, use a small lock around the maps.

You give up one order for everybody. With a goal on match and "late trains" on news at the same moment, Ben may get the goal first, and Ann the trains.

### Give a new follower the last message {#last-message}

"A subscriber that joins should get the topic's last message straight away, if there was one. Where does that go?"

{{figure: twist-retained}}

The topic keeps one more field, its last message. A new call in PubSub follows a topic and asks for that message as well. Plain `subscribe` still gives nothing old, so the first promise holds.

It goes in through the new follower's mode, like any other message. So a full mailbox still throws away its oldest. Adding the follower and delivering the last message happen under one lock, or a message published in between could arrive first.

Broker changes as well. Publishing to a topic nobody follows must now make the topic, or there's nowhere to keep the message. The price is that every name anyone has published to leaves a topic behind.

### Keep a message until it is done {#say-done}

"A message must not be lost if the subscriber crashes after taking it. It should stay until the subscriber says it is done."

{{figure: twist-acknowledgements}}

Taking a message no longer removes it for good. The mailbox moves it to a second place, its in-flight messages, with an id and a time by which it's due. `poll` now hands out that id. A new call, `acknowledge`, takes it and removes the message.

When the time passes with no word, the next poll puts the message back at the front and hands it out again, under a new id. So the subscriber may see it twice, and must cope with that. Pass the time in as an argument, so a test needn't wait.

Some messages are still lost. One thrown away from a full mailbox is gone. If the mailbox has filled up again, a message that comes back is the oldest, so by our rule it's the one that goes. And everything is in memory, so a restart loses it all.

Leaving a topic clears its in-flight messages too. A late acknowledgement then finds nothing, and returns false.

### Follow every topic under sport {#many-topics}

"Subscribers want to follow every topic under sport, like sport.anything. How would you add that?"

{{figure: twist-wildcards}}

Let a subscriber follow a pattern, such as `sport.*`. A small new function answers one question: does this pattern cover this topic? The broker keeps who follows which patterns.

A topic and a pattern can come in either order, so the broker matches them at both moments.

- **Somebody follows a pattern.** Add them to every topic there is that it covers.
- **A topic is made,** by the first follow or the first publish. Add everyone whose pattern covers it.

Leave out the first, and Ben misses goals. Say `sport.football` exists, and then he follows `sport.*`. The next goal there returns 0, because nobody put him on its list.

A publish is still one lookup. The price is a topic for each name ever published, and following a pattern looks at every topic.

A name is on a topic's list once. So if Ben follows `sport.*` and `sport.football`, he still gets one copy of a goal.

Leaving needs more care, in both directions. The broker takes him off a topic only if nothing else he follows covers it. He leaves `sport.*`, and football stays, because he follows it by name. He leaves `sport.football` instead, and it stays too, because `sport.*` still covers it.

Ask which mode wins if his two follows disagree. And with very many patterns, keep them in a tree, one level for each part of the name, so a new topic checks only the patterns that could cover it.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job.

- The class the callers use: `solution.py`, or `PubSub.java`.
- The names and the routing: `broker.py`, or `Broker.java`.
- The followers of one topic: `topic.py`, or `Topic.java` and `Subscription.java`.
- What waits: `models.py`, or `Mailbox.java` and `Message.java`.
- The ways to deliver: `modes.py`, or `DeliveryMode.java`, `EveryMessage.java` and `LatestOnly.java`.

{{timeplan}}

Get one mailbox right before any topic: offer, take, and a full one. Then publish and poll, then leaving. The modes come last, and they should leave `Topic.publish` as it was.

Write a small demo that runs the match, and print Ben's mailbox after every call. The reviewer runs that first. Then expect these.

- "Why is there no Publisher class?" It would remember nothing, as step 1 says.
- "Where would a new way to deliver go?" Open LatestOnly, the class step 9 added.
- "How would you test a full mailbox?" With a Mailbox and four messages. It needs no topic and no broker.
- "Where does the lock go?" In Broker, around every public method. Step 10 says why the smaller answers fail.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last. Read the code in the steps as the finished version: leave out what a later part adds until you get there.

**Publish and poll** is steps 1 to 6. A publish is one add for each follower, and a poll is one lookup and one take. These tests catch people:

- a capacity of 0, which counts as 1
- an empty body, which comes out as the topic and a colon
- a message of one topic that pushes out one of another
- following the same topic twice, and publishing to a name nobody has used

**Leaving and lost messages** is steps 7 and 8. Leaving looks through one mailbox. These tests catch people:

- leaving, coming back, and finding no old message
- messages removed by leaving, which `dropped` doesn't count
- a count that stays after leaving every topic

**Only the latest** is step 9. A replacement looks through one mailbox. These tests catch people:

- a replacement in a full mailbox, which throws nothing away
- a full mailbox with nothing to replace, which does
- a mailbox with one place
