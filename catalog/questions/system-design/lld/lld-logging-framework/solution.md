## The question {#question}

Design a logging library that many programs share. A program writes a message at a level, such as debug or error, and the library decides where it goes: a screen, a file, or several places. The program never knows. A message nobody wants should cost almost nothing.

{{figure: shop}}

We'll follow one message. An online shop has two busy parts: shop.cart takes the orders, and shop.db talks to the database. Omar looks after the shop, and reads its messages on a screen, which programmers call the console.

Tonight the shop is slow, and the database says why: "query took 900 ms". Our library has to get that line to the right places, and keep out the small talk around it.

Here's one problem to keep in mind. Later the shop will have a file too. To save trips to the disk, it will hold lines in a list of up to five, and write them together.

One evening the list is empty. Order 61 joins it, and then the database says "disk full". An error can't wait, so both are written at once.

In that same second, the cart says "order 62 placed". The library answers that two places took it. The console shows it. The file never does, not even later, as {{fig:two-records}} shows.

{{figure: two-records}}

Where did the line go? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| What levels are there, and which messages get through? | Debug, info, warning and error, lowest first. A message at or above the level in force is written. It starts at info. |
| Can the level change while the program runs? | Yes, and the very next call must see it. |
| Can one message go to several places? | Yes. Each keeps its own lines, and a call says how many places took the message. |
| Does every part of a program share one level? | No. Each part has a named logger, with a name like app.db. One without a level uses the nearest one above it. |
| Do all places show the same line? | No. Each has its own format, and its own lowest level. |
| What about a level or a place that doesn't exist? | Nothing throws. A call that changes something says false, log says 0, and an unknown place has no lines. |
| Where does the time come from, and where do the lines go? | The caller passes the time, a whole number. In the tests each place keeps its lines in memory. |
| Will several threads log at once? | Design for one call at a time. Then be ready to say what breaks with two. |

So we build four things.

- A message has a level, and is written only if it's wanted.
- It goes once to every place that should have it.
- The level can change while the program runs, for all of it or for one part.
- A new place or a new format can be added beside the old ones.

We leave out real screens, files and networks, reading the levels from a settings file, removing a place, and searching the lines.

## Step 1: Give every message a level {#rank}

The shop prints everything. "cart 41 has 3 items" goes by all evening, and Omar misses the one line that matters. A print can't say that it matters less, and nothing can turn it off.

> Think first: How does the code know that error is above info?

Let every part of the shop call one object instead of print. We'll call it LogHub. Its log method takes a level, a message and a time. This first version makes the line, then compares the level, and keeps the line if it's wanted.

To compare, the hub has a level too, info at first. It takes only messages at or above that. But "above" needs an order, and the words don't bring the right one.

{{figure: by-name}}

Compare them as text, and "error" comes before "info". At level info, every error would be dropped. So put the four names in a list, lowest first. A level's **rank** is its place in that list, and "at or above" is one comparison of whole numbers.

{{code: Level}}

Now "cart 41 has 3 items" is debug, below info, so log returns 0 and keeps nothing. Then "query took 900 ms" arrives, a warning. That returns 1, and this line is kept:

`9 WARNING root: query took 900 ms`

The line starts with the time the caller passed. Every line says root for now, the name of the one voice we have.

A level that isn't one of the four, even one in capitals, has rank -1. Then log returns 0, and a call to change the level returns false.

Omar can change the hub's level at any time, and the next call sees it. The small talk is gone from the screen. But the shop is no faster, because a dropped call still does all the work of a kept one.

## Step 2: Decide before you build anything {#check-first}

We were asked that a dropped message cost almost nothing, and ours pays full price. For every debug call, log joins the time, the level, the name and the text into a line. Then it compares, and throws the line away.

> Think first: A debug message arrives while the level is info. What should have been built by the time log returns?

Nothing should. Turn the order round, and ask first whether the message is wanted.

{{figure: dropped}}

In code, only the place of one line changes.

```java
int log(String level, String message, long at) {
    int rank = Level.rank(level);
    if (rank < 0 || rank < hubLevel) return 0;   // the first thing we do
    lines.add(at + " " + level.toUpperCase() + " root: " + message);
    return 1;
}
```

```python
def log(self, level, message, at):
    rank = Level.rank(level)
    if rank < 0 or rank < self.hub_level:
        return 0                                  # the first thing we do
    self.lines.append(f"{at} {level.upper()} root: {message}")
    return 1
```

In most programs, most messages are small talk, so this check is all that most calls do. From here on, we put work in front of the check only if the check itself needs it.

The caller has already made the message's text by the time log runs. *A debug message that is slow to make*, in Go deeper, puts that off too.

So dropping is cheap, and the warning is kept. But it's on one screen, and Omar goes home at six.

## Step 3: Give each place to write its own part {#places}

"query took 900 ms" scrolls off the screen, and by morning it's gone. Omar wants every line in a file as well, and our hub knows one place only.

> Think first: Omar wants each line on the screen and in a file. What should the code that calls log have to know about that?

Nothing: it should go on calling log. So the choice of places belongs behind that call.

| Option | Verdict |
|---|---|
| A class for each place, ConsoleWriter and FileWriter, called by the shop | Breaks: the shop must choose one, so it knows where its messages go, and wanting both needs a third class |
| An `if` for each kind of place, inside log | Works at a cost: each new place opens the method every call goes through |
| One class for a place, with the part that writes behind it | Our pick |

{{figure: kinds}}

A Destination is one place, with a name such as console or file. Behind it stands a Sink, the part that takes a finished line and puts it somewhere. Sink is an interface: a type that names the methods a class must have, and says nothing of how they work. Here it's one method, write.

That's the only thing that differs between a screen and a file. In the tests a sink keeps its lines in memory, so they can be read back.

{{code: MemorySink}}

Python needs no Sink type: any object with a write method will do.

Logging libraries often call such a place an **appender**. Say that word in an interview. We'll stay with destination, the name in our code.

The hub keeps its destinations by name. Its addDestination(name) call, shown whole in step 6, makes one, and refuses an empty name or one already in use. It gives each wanted message to all of them, and counts how many took it.

{{figure: one-call}}

In {{fig:one-call}} the shop makes the same call as before and gets 2 back.

It costs two more classes, and in Java an interface with one class behind it. A new kind of place is a new sink, plus a change in the hub, which makes the places.

Both places now hold the line. But it still says root, as every line does, so Omar can't tell the cart from the database.

## Step 4: Name the part that is speaking {#names}

Omar wants to see each query, so he sets the level to debug. The cart starts whispering too, and the queries drown in "cart 41 has 4 items". There's one level for the whole shop, and no line says who wrote it.

> Think first: Omar wants debug lines from the database and not from the cart. What must each message now say about itself?

{{figure: one-level}}

It must say which part is speaking. So give each part a named Logger, which can have a level of its own. Names are joined by dots, like folders inside folders. shop.db belongs to shop, and shop belongs to the one at the top, root.

{{figure: tree}}

A Logger holds its name, its parent and its level, if it has one. The hub keeps one logger for each name. It makes it, and any missing parents, the first time the name is used.

{{code: LogHub.logger}}

Why doesn't each part make its own? Two files that both say shop.db would then hold two loggers. Set the level of one, and the other stays as it was. A name with an empty part, such as `shop..db`, is refused.

Setting a level takes a logger's name now.

{{code: LogHub.setLevel}}

Omar sets shop.db to debug. "orders read in 12 ms", debug from shop.db, returns 2. "cart 41 has 4 items", debug from shop.cart, returns 0.

Programs don't call the hub themselves. They call LoggingFramework, a thin class in front that passes everything on. It turns a plain log into "root says", so the shop's old calls still work.

Now every call pays for a look-up by name, dropped ones too. And the hub never forgets a logger, so name the parts of the program, never a shopper.

The program makes one LoggingFramework when it starts, and hands it to its parts. A global one is easier to reach, but then two tests share its levels.

We set a level on shop.db. Nobody set one on shop.cart, and we haven't said which level it used.

## Step 5: Look upwards for a level {#climb}

"3 links free" comes from shop.db.pool, the part that looks after the open connections to the database. Omar never set a level there. He shouldn't have to, with dozens of parts in the shop. But with no level there's nothing to compare with.

> Think first: shop.db.pool has no level of its own. Which level should apply to it, and when do we find out?

Use the nearest logger above it that has one. Climb from parent to parent, and stop at the first level found. Root always has a level, so the climb always ends.

{{figure: up-for-level}}

In {{fig:up-for-level}}, shop.db.pool finds debug one step up, so "3 links free" is written. shop.cart climbs past shop, which has none, and finds info at root.

{{code: Logger.effectiveLevel}}

It's tempting to copy the level down when a logger is made, and save the climb.

{{figure: copied-level}}

An hour later Omar sets shop.db back to info, and shop.db.pool whispers on with its old copy. So we climb on each call, and a change above is seen at once by every logger below that has no level of its own.

Omar sets root to warning. "order 51 placed", info from shop.cart, now returns 0. "2 links free" still returns 2, because its climb stops at shop.db and never reaches root. Then he sets root back to info.

The message is checked once, against that one level. Loggers further up aren't asked again.

The price is a few steps up on every call, dropped ones included. Names are three or four parts deep, so that's cheap. One limit: our calls can set a level, and can't take it away again.

We now know which messages are wanted. But each one still goes to every place, whoever wrote it.

## Step 6: Climb again, and collect the places {#all-the-way}

The people who run the database want a file of their own, dbfile, with only their lines. Our hub gives every message to every place, so dbfile would fill up with orders.

> Think first: A message from shop.db should reach dbfile, and the console too. How does it find its places?

Attach a place to a logger, not to the hub. The console and the file hang on root, and dbfile on shop.db. A message goes to the places of the logger that wrote it, and to those of every logger above it.

{{figure: up-for-places}}

So we climb the same tree again, and this time we don't stop at the first find. If we did, dbfile would be all that shop.db reaches, and the console would get no database lines at all.

| | The climb for the level | The climb for the places |
|---|---|---|
| Stops | at the first level it finds | at root |
| Gives | one level | every place on the way |
| Runs | on every call | only when the message is wanted |

"query took 900 ms" from shop.db now returns 3. "order 52 placed" from shop.cart finds only the two at root, and returns 2.

{{figure: met-twice}}

A place can hang on two loggers of one climb, as the console does in {{fig:met-twice}}. It must count once, or one message makes two lines there. The code calls this climb the route.

{{code: Logger.route}}

Attaching makes the place if its name is new. It refuses an empty name, and a place this logger already has.

{{code: LogHub.attach}}

Adding a destination, the call from step 3, now means hanging a new one on root. It still refuses any name in use, even one that attach has made.

{{code: LogHub.addDestination}}

You can't see from one logger where its messages go: you have to look at every logger above it. And each wanted message makes a small list.

There's a surprise, too. shop.db is at debug, for the sake of dbfile. But its whispers climb on to the console and the file, so "orders read in 12 ms" returns 3.

## Step 7: Let a place refuse a message {#refuse}

Omar adds alerts, his phone, to root. It buzzes for "order 53 placed", and for every order after it. He wants to be woken for errors alone. And he'd like the database's whispers off his console.

> Think first: The phone should get only errors, and the console everything from info up. Whose setting is that, the logger's or the place's?

The logger's level can't do it. It's one answer for all places: raise it to error, and the console and the file go silent too.

So give each destination a lowest level of its own, its **threshold**, debug at first. A message now passes two checks. Its logger's level comes first, once. Then each place on the route compares it with its own threshold, and says whether it takes it.

{{figure: two-checks}}

{{fig:two-checks}} sends four messages through. The console and the file take info and up, and alerts takes only errors. The log call returns the number of places that took the message, not the number it visited.

The second check can only refuse more. If the logger drops a debug message, a place that takes everything still never sees it. Otherwise no message could be dropped before every place had been asked, and the cheap first check would be gone.

The refusal is the first line of the destination's own code, which step 10 shows whole. Setting a threshold looks like every other change: a bad level or an unknown place returns false, and nothing changes.

{{code: LogHub.setThreshold}}

Two settings now decide what a place shows, so "why isn't my line there?" has two answers to check.

The phone buzzes only for errors. But its small screen fills up with the time and the name before the message starts.

## Step 8: Hand over the message, not the line {#own-line}

Omar wants "ERROR: disk full" on his phone. The hub has already made `31 ERROR shop.db: disk full`, one line for every place. To shorten it, the phone's part would have to cut it up again, and guess where the name ends.

> Think first: The phone wants "ERROR: disk full" and the file wants the time and the name as well. What should the hub give each of them?

{{figure: cut-up}}

It should give them the message before it's a line. Once a message is wanted, the hub makes one small record of it, a LogEvent, with four fields.

{{code: LogEvent}}

Every place on the route gets that same record. So it's **immutable**: its fields can't be changed once it's made, and no place can spoil it for the next.

{{code: LogHub.log}}

That's the finished method, in the order of our story: look up, check, build, climb, ask each place.

Turning the record into a line is now each destination's business. It has a Layout, an interface with one method, format. Ours is PatternLayout. It's given a pattern such as `{level}: {message}`, where each word in braces is a token that stands for a field.

{{figure: one-record}}

A new pattern changes only lines made after it, and setting one on an unknown place returns false.

The line is now made once for each place, even when two places share a pattern. With a handful of places, that's a fair price for keeping them apart.

The layout still has to put the fields into the pattern, and the obvious way can print the wrong text.

## Step 9: Read the pattern once, left to right {#read-once}

A shopper types {level} into the coupon box. The cart logs "unknown coupon {level}", a warning, and the file says "unknown coupon WARNING". The log now shows something nobody typed.

> Think first: A message contains the text {level}. What should the line show, and what would replacing the tokens one by one do to it?

That comes from the obvious way to fill a pattern: replace the tokens one after another, over the whole line.

{{figure: coupon}}

In {{fig:coupon}} the message goes in first. Then the search for {level} finds two, and one of them is the shopper's.

| Option | Verdict |
|---|---|
| Replace each token in turn, the message first | Breaks: the shopper's {level} becomes WARNING |
| Replace each token in turn, the message last | Works at a cost: the coupon is safe, but a logger named {message} isn't |
| Read the pattern once, and only add to the output | Our pick |

So read the pattern, not the line. Move a finger along it from the left. If a token starts there, add that field's value to the output and jump past the token. If not, copy one letter.

{{figure: reading}}

{{code: PatternLayout.format}}

{{code: PatternLayout.tokenAt}}

What we add is never read again, so no message and no name can act as a token. A brace that starts no token is copied like any other letter.

This reads the pattern again for every line. Cutting it into pieces once, when it's set, would save that. We keep the shorter code.

Each place now gets the line it wants. But each one still writes it at once, with one trip to the disk for every line.

## Step 10: Hold lines back, but never an error {#hold}

It's sale night, and the cart places orders far faster than usual. A trip to the disk costs about the same for one line as for many, and the file makes one for each. Omar asks for lines to be written in batches.

> Think first: Lines should be written in batches, but an error must never wait. Which part holds them, and what happens when an error arrives?

Let a destination hold its finished lines in a list, a **buffer**, and write them all when the list is full.

| Option | Verdict |
|---|---|
| One buffer in the hub, for all places | Works at a cost: the console must wait as long as the file |
| A buffer in each place, and an error is written alone | Breaks: the file shows the error before the orders that led to it |
| A buffer in each place, and an error takes everything held along | Our pick |

{{figure: batches}}

In {{fig:batches}} the file writes three at a time, to keep the picture small. Step 11 uses five, and a list that starts empty. The third order fills the list, and all three go out. Order 59 waits, until "disk full" takes it along, in order.

{{code: Destination.accept}}

Read `accept` from the top. It refuses, or makes the line and adds it. Then it asks whether the list must go out now. A size of 0 means no holding, so every line goes out at once.

The line is made when the message arrives, not when it's written. So a new pattern never changes a line that waits.

{{code: Destination.flush}}

{{code: Destination.setBuffer}}

`flush` writes what's held now. A change of size does that first, or a change to 0 would leave old lines sitting there. A negative size is refused.

Our `flush` still hands the sink one line at a time, since memory has no trips to save. A real file's sink would take the whole list in one write, which is one more method on Sink.

{{figure: twist-buffering}}

{{fig:twist-buffering}} is what to say when you're asked what changed. No class is new.

{{figure: fates}}

There's a risk in {{fig:fates}}. If the program dies, the held lines are gone, up to one fewer than the size. Every error is already out, with all that came before it.

And log now counts a line that's only held. On a quiet night that line could wait for hours. So a real library also flushes on a timer, and when the program ends.

We've followed one call at a time. A shop on sale night makes many at once.

## Step 11: Find the line that went missing {#same-moment}

This is the problem from the start. The library said that two places took "order 62 placed", the console shows it, and the file doesn't. Tracing each call by hand won't show why, because each was right on its own.

> Think first: The file is writing its held lines because of an error, and order 62 arrives in the middle. What can our code do to it?

The cart and the database run on two threads: two lines of work in one program, running at the same time. So two calls can be inside one destination at once.

{{figure: missing}}

{{fig:missing}} follows them. Flushing does two things: it writes every held line, then it clears the list. "disk full" had written both lines and hadn't cleared yet. At that moment order 62 joined the list. Then the list was cleared, with order 62 in it.

Here the file's list holds up to five lines, not three as in step 10, and it was empty before order 61. With three, order 62 would have filled the list and been written by its own call. The fault would look different: lines written twice, not one lost.

The moment matters too. If order 62 joins while `flush` is still writing, Python writes it as well, and Java usually throws an error.

That's a **race condition**: a result that depends on which of two callers gets there first. The cure is a lock, something only one thread can hold while the others wait. The question is where it goes.

| Option | Verdict |
|---|---|
| A list that is safe for many threads | Breaks: each add and each clear is safe alone, but order 62 still lands between the writing and the clearing |
| One lock on the hub, held for the whole of log | Works at a cost: no line is lost, but the whole shop waits while one slow place writes |
| One lock on each destination | Our pick |

Writing and clearing must be one step that no other call can enter. So every call to a destination holds its lock from start to end.

```java
synchronized boolean accept(LogEvent event) {
    if (Level.rank(event.level) < threshold) return false;
    held.add(layout.format(event));
    if (bufferSize == 0 || held.size() >= bufferSize || "error".equals(event.level)) {
        flush();   // the same thread may take the lock again
    }
    return true;
}

synchronized int flush() {
    int moved = held.size();
    for (String line : held) {
        sink.write(line);
    }
    held.clear();
    return moved;
}
```

```python
def accept(self, event):
    with self.lock:  # threading.RLock(), made in __init__
        if Level.rank(event.level) < self.threshold:
            return False
        self.held.append(self.layout.format(event))
        if self.buffer_size == 0 or len(self.held) >= self.buffer_size or event.level == "error":
            self.flush()  # takes the same lock again
        return True

def flush(self):
    with self.lock:
        moved = len(self.held)
        for line in self.held:
            self.sink.write(line)
        self.held.clear()
        return moved
```

`accept` calls `flush` while it holds the lock. Java's `synchronized` lets the same thread in again. Python needs an `RLock` for that: with a plain `Lock`, the thread would wait for itself for ever.

The methods that change a setting take the lock too. So must reading the lines, which today goes straight to the sink.

{{figure: in-turn}}

In {{fig:in-turn}} order 62 waits, joins an empty list, and goes out with the next flush.

Calls that write to one place now take turns, and wait while it writes. A dropped message never reaches a destination, so it never waits for one of these locks. Two places may show two close messages in a different order.

The hub's maps and each logger's list of places are shared as well. Guard those with a small lock of their own, or two threads that use a new name first make two loggers of it. Every call takes that lock to find its logger, dropped ones too, but only for a moment. In Java, also mark a logger's level `volatile`, which lets other threads see a change straight away.

The code at the end of this page leaves the lock out on purpose, since the tests make one call at a time.

## The final design {#final}

Here's the whole library. Destination's `lock` is the one from step 11, which the tested code leaves out.

{{figure: map}}

Read it from the shop's side. LoggingFramework is all a program sees. LogHub keeps the loggers and the destinations by name. Its map of sinks is there only so the tests can read the lines back.

A Logger answers two questions: which level applies, and which places get the message. A Destination answers the rest: do I take it, what does my line look like, and when is it written?

Here's our warning once more, with everything in place. The file has nothing waiting.

{{figure: whole-trip}}

A new format is a new layout, and a new kind of place is a new sink. Neither touches the check, the names or the code that logs. What has to learn about them is the code that makes them, as Go deeper shows.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: levels, places, names, what's left out |
| 10 | Steps 1 to 3: ranks, the check first, places |
| 10 | Steps 4 to 6: names, and the two climbs |
| 9 | Steps 7 to 9: thresholds, the record, the pattern |
| 6 | Step 10: lines that wait |
| 5 | Step 11: two calls at once |

Say early that a dropped message does almost no work, and keep pointing at that check as the design grows. Write the two climbs in full, since people mix them up.

Then expect these.

- "Why isn't the logger one global object?" Two tests would share its levels. Make one when the program starts, and hand it on.
- "Which tests would you write first?" A dropped message that writes nothing, a place met twice that writes one line, and a message with a token in it.
- "What if a place can't write?" Go deeper has the answer.

What each level should show:

{{levels}}

## Recap {#recap}

What went wrong, and what we did about it.

1. Noise on the screen: levels, compared by their place in a list.
2. Full price for a dropped message: check before building anything.
3. A line lost by morning: places to write, each with a sink behind it.
4. One voice for the whole shop: named loggers, kept by the hub.
5. A logger with no level: climb, and stop at the first one found.
6. A file for the database alone: climb again, and collect every place once.
7. A phone that buzzes all night: a lowest level for each place.
8. A line too long for the phone: one record, and a layout for each place.
9. A coupon that changed the log: read the pattern once.
10. A trip to the disk for every line: hold lines, and let an error take them all out.
11. An order missing from the file: one lock on each destination.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### Lines that a search tool can read {#records}

"One team wants each line as a record with named fields for a search tool. How do you add that?"

{{figure: twist-structured-output}}

Write one new layout, which puts each field down with its name, in JSON, a common text format for such records. The fields are already apart in the LogEvent, so nothing has to cut up a line. Escape quotes, backslashes and control characters such as line breaks, or a message could break its record or look like two.

It's nearly "just add a class", but say what else moves. Today a destination always makes a PatternLayout itself. So it needs a way to be handed a layout, and the hub and LoggingFramework need a call to choose one.

With two layouts to swap, the shape has earned its name, the **strategy pattern**: classes with the same method, so one can be swapped for another.

### A place that takes a second to answer {#slow-place}

"A network destination sometimes takes a second to answer. Callers must never wait for it. What changes?"

{{figure: twist-slow-destination}}

Put a list in front of the slow sink, and a worker thread behind the list. That pair is itself a sink, so the destination doesn't change. Its write only adds a line and returns.

{{figure: waiting-line}}

The list needs a limit, or a place that's down all night fills the memory. When it's full, the caller still mustn't wait. So drop the new line, count it, and later write how many were lost.

You may want to keep room for errors. A sink sees only text, so its write would need the level too.

Say what else is now true. The log call's count means "queued", not "written". When the program ends, let the worker empty the list, with a time limit. If the program crashes, what's queued is lost, errors included.

### A new file when the old one is full {#new-file}

"A file destination should start a new file once the current one passes a certain size. Where does that go?"

{{figure: twist-rolling-file}}

It goes in a sink that writes to a file and counts the bytes. Before each write it checks whether the line still fits. If not, it closes the file, opens the next and starts counting again.

So no line is split over two files. A line bigger than the limit gets a file of its own.

After a restart, start from the size of the file that's already there, not from zero. And ask how many old files to keep, or they fill the disk.

Today the hub makes a memory sink for every new name. So the hub and LoggingFramework need a way to say which kind.

### A request id on every line {#request-id}

"Every line a request writes should carry its request id, without every call passing it in. How?"

{{figure: twist-request-context}}

When a request starts, the program puts its id in a RequestContext, a small store with one value for each thread. The hub copies the id into the LogEvent, after the level check, so dropped messages pay nothing. The pattern gets one more token. No caller changes.

Two things go wrong here. Threads are used again, so clear the id when the request ends, or the next request wears it. And work handed to another thread doesn't find the id there. It has to be taken along.

### A place that can't write {#failed-write}

What if the disk really is full, and the sink throws? Today the error comes back up through log, and the shop's own call fails. An order could stop because of a log line. The places after this one on the route get nothing.

`flush` clears the list only at the end. So the lines it had already written stay held, and are written again next time.

Catch it in the destination. Take each line out of the list as it's written, and keep the rest for another try, up to a limit. Then drop the oldest and count them. Say that the place is failing on the console, and never through log itself, or the failure would log about itself for ever.

If this message couldn't be written or kept, `accept` returns false. The caller sees one place fewer, and the order goes through.

### A debug message that is slow to make {#costly-text}

The check comes first inside log, but the cart may have joined a hundred items into text before it called. Then log says no, and that work was for nothing.

{{figure: late-text}}

Hand over a way to make the text, not the text. A second log method takes a function, and runs it only after the check. Both versions go in the hub.

```java
int log(String loggerName, String level, Supplier<String> message, long at) {
    int rank = Level.rank(level);
    Logger logger = logger(loggerName);
    if (rank < 0 || logger == null || rank < logger.effectiveLevel()) return 0;
    return log(loggerName, level, message.get(), at);
}
```

```python
def log_lazy(self, logger_name, level, make_message, at):
    rank = Level.rank(level)
    logger = self.logger(logger_name)
    if rank < 0 or logger is None or rank < logger.effective_level():
        return 0
    return self.log(logger_name, level, make_message(), at)
```

A wanted message is checked twice this way, which is cheap. If every place then refuses it, the text was still made for nothing.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. Use one file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `LoggingFramework.java`.
- The names, the places and the log call: `hub.py`, or `LogHub.java`.
- One logger and its two climbs: `logger.py`, or `Logger.java`.
- One place to write: `destination.py`, or `Destination.java`.
- The formats: `layout.py`, or `Layout.java` and `PatternLayout.java`.
- The sinks: `sinks.py`, or `Sink.java` and `MemorySink.java`.
- The levels and the record: `models.py`, or `Level.java` and `LogEvent.java`.

{{timeplan}}

Get levels and two places working first, and run them.

Write a small demo that runs the shop's evening: the warning, a few orders, the whispers, the error. Print what each call returns, then each place's lines. Then change a level and run it again.

Then expect these.

- "Where does a new kind of place go?" A class beside MemorySink, and the hub method that makes one. Step 3 says why.
- "Why can't the shop call a class for each place?" Ask what the shop would have to know, as step 3 does.

### In an implementation round {#stage-by-stage}

The work comes in four parts, and each adds to the last. Read the code in the steps as the finished version, and leave out what a later part adds.

**Levels and destinations** is steps 1 to 3. A dropped call is one comparison, and a kept one does a little work for each place. These tests catch people:

- a level in capitals, which is refused
- a message at exactly the level, which is written
- an empty message, and an empty or repeated name for a place

**Named loggers** is steps 4 to 6. A call now pays for a look-up and a short climb. These tests catch people:

- a name with an empty part, such as `a..b`
- a parent's level changed after the child was first used
- a place attached twice on one climb, which gets one line

**Formats and thresholds** is steps 7 to 9. Making a line reads the pattern once for each place. These tests catch people:

- a token inside a message or a logger's name
- an empty pattern, and braces that form no token
- a count that must leave out the places that refused

**Held lines** is step 10. Adding a line is one step, and a full list is written in one go. These tests catch people:

- an error while lines are held, which takes them along in order
- a pattern changed while lines wait
- a size of 1, a size of 0, and a negative one
