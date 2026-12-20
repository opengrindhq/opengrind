## The question {#question}

A shop's order service keeps an audit trail. Every step of every order is an event. Its payload, the text of the event, is short, such as "paid 40". None may be lost once the service has said it is saved.

One writer keeps the events in a log: a record of events only ever added to at its end. Memory is where a program works: fast, but emptied when the power goes. The disk is slower storage that keeps its contents, and the log lives there. A crash is the power going all at once.

{{figure: audit-trail}}

{{fig:audit-trail}} shows the writer's promise. Look at the last two arrows: the disk first, then the yes.

Ana's order makes three events: paid 40, packed, and her gift note. The note is two lines, "note: Hi" and "Bo", so it holds a newline. Then the warehouse hands in sent, and the power goes.

Later two threads, T1 the checkout and T2 the warehouse, hand events in at once. A thread is one line of work running beside others in the same program. Cy's paid 15 gets caught in a crash, and another team wants its own format.

Here's one problem to keep in mind. A sync is the call that copies waiting events onto the disk. Ana's three events fill 49 characters there, as step 3 works out. A sync starts writing sent, 12 characters, and the power goes after 5. The writer restarts and writes sent again, after what is there.

Is sent in the log? Step 6 answers it.

Your code is checked by tests: short programs that call one class, EventWriter, one method at a time, and compare each answer with the expected one. The reference is our own working solution, in Java and Python.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| When is an event safe, and when may the caller hear yes? | Only once it is on the disk, where the log is kept, and only a sync puts it there. A caller is told after that, never before. |
| Is the disk a real file? | No: text in memory stands for the file, and the tests read it back. Be ready to say what a real file needs. |
| What does a sync cost? | About a millisecond on a typical server disk to make written bytes safe, about the same for one record or fifty. |
| How are events numbered? | From 1, in call order; the number is the event's place in the log. An empty payload is refused with -1 and uses no number. |
| What does a record look like, and where does the log end? | Its length, a colon, a check number, a colon, the payload and a newline. A reader trusts the disk up to the first bad record. |
| What can go wrong on the disk? | A crash, the power going, loses everything not synced, and the first waiting record may leave part of itself, never all. The writer is down until recover. damage changes one character. |
| How do threads show up, and how is a caller told? | A thread is a name on submit, and the tests call one method at a time. take_acks lists thread:number for each event a sync has written. set_batch makes the writer sync by itself once that many wait. |
| How big does it get? | A few hundred events of short ASCII text, plain English letters, digits and symbols. A scan of the whole disk is fine. |

These are the calls the tests make, written the Python way; Java spells them in camelCase, such as readLog. Each is explained at its step.

| Call, and what it takes | Returns; when refused |
|---|---|
| EventWriter() | a writer with an empty disk, up, and no batch |
| append(payload) | the event's number; -1 for an empty payload, or while down |
| sync() | how many waiting events it wrote; 0 if none, or while down |
| durable_count() | how many events sync has written, or recover found |
| read_log() | the payloads of the good records, up to the first bad one |
| crash(torn_chars) | nothing; torn_chars is how much of a waiting record reaches the disk |
| recover() | the payloads that survived |
| damage(index) | true; false for a position off the disk |
| submit(thread, payload) | the same as append; -1, and no wait, when refused |
| take_acks() | thread:number for each event made safe since the last call |
| set_batch(size) | nothing; a size below 1 turns it off |

A refused call changes nothing and never throws. With no clock and no chance, Java and Python agree.

The tested code starts no thread, and a crash is a call; step 11 shows what real threads need. So every promise here holds while calls come one at a time.

Several log files, readers that follow the log, and repairing damage are in Go deeper. An event is its payload and its number.

## Step 1: Number each event and keep it in a buffer {#numbering}

The order service hands in Ana's events one at a time: paid 40, then packed. Each needs its place in the log, and an empty one must use up nothing.

> Think first: Two events arrive, and then an empty one. What does each call return, and what is on the disk?

A class named Journal keeps each payload in a buffer: a list in memory, for events accepted but not yet on the disk. It also keeps a count of the events already on the disk, 0 for now.

An event's number is that count plus its place in the buffer, so paid 40 is 1 and packed is 2. That's its **sequence number**: its place in the order the writer was given events. It is worked out, never kept on its own, so it can't drift from the counts it comes from.

| Option | Verdict |
|---|---|
| A plain counter that also counts the refused call | Breaks: the empty payload would use number 3, and a refused call must use none |
| Write each event to the disk inside append | Works at a cost: every event pays the disk on its own; step 2 weighs that |
| The count on the disk plus the place in the buffer | Our pick |

{{figure: first-calls}}

{{fig:first-calls}} runs the three calls on a fresh writer, a row a call. Look at the disk column: it stays empty.

The empty payload returns -1, and the next event would still be 3. durable_count, the events on the disk, is 0. The tests call EventWriter, a thin class that passes every call to Journal.

{{figure: map@numbering}}

The cost: both events live only in memory. If the power went now, both would be gone.

## Step 2: Make the buffer durable with one sync {#sync}

A confirmed event must survive a crash. Right now paid 40 and packed are only in the buffer, and a crash would take both.

> Think first: When does an event stop being lost in a crash, and which call makes that happen?

Durable means on the disk, where a crash can't reach. The writer keeps two piles, the buffer and the disk, and one call moves events between them.

sync writes every buffered event's record to the disk in one step. Then it adds their count to the durable count and empties the buffer. durable_count counts only what sync wrote, and read_log reads only the disk.

| Option | Verdict |
|---|---|
| Write and make safe inside every append | Works at a cost: every event pays a whole millisecond to itself, where one sync could have covered many |
| Write in append, and make it safe later | Breaks: a reader of the file sees the event before it is safe, and a crash can still take it |
| Buffer in append, and let sync write and make safe the lot | Our pick |

On a real machine a write first lands in the cache of the operating system, the program that runs the machine: memory it keeps for files. **fsync** forces it onto the device and waits until it is there. The reference has no real disk: Disk is text in memory, and one Disk.write stands for a write and its fsync.

{{code: Disk.write}}

{{code: Disk.read}}

{{code: Journal.durableCount}}

{{figure: two-piles}}

{{fig:two-piles}} shows the two piles before and after one sync. Look at the durable count under each disk.

sync returns 2. durable_count is 2, read_log gives paid 40 and packed, and the disk holds 29 characters. A second sync returns 0.

{{figure: map@sync}}

The cost: each sync costs about a millisecond, a thousandth of a second, on a real disk, whatever it holds. And what exactly is written? Ana's note has two lines, and a colon.

## Step 3: Write each event with its length first {#record}

Ana's gift note has two lines, "note: Hi" and "Bo". Written one event a line, the three events read back as four: paid 40, packed, note: Hi, and Bo.

> Think first: A payload holds a newline and a colon. How does a reader know where its record ends?

{{figure: one-line}}

{{fig:one-line}} writes the three one a line, on a changed design, and reads them back. Look at the last strip: the note has come apart.

| Option | Verdict |
|---|---|
| One event a line | Breaks: the note is read as two events, note: Hi and Bo |
| Refuse payloads with a newline or a colon | Breaks: a payload is any non-empty ASCII text, and the note is one |
| The length first, then exactly that many characters | Our pick |

So write each event as a record, its form on the disk: its length, a colon, a check number, a colon, the payload and a newline. A reader takes the length up to the first colon and the check number up to the next, then exactly that many characters and a newline.

It never looks for a separator inside the payload, so a payload may hold colons and newlines. That's a **length prefix**: the payload's length written before it, so a reader counts instead of searching.

The check number is a sum over the payload's characters. Step 7 works it out for packed only, as the sample; take the others as given. One method writes a record, and nothing else knows the layout.

{{code: TextCodec.encode}}

{{figure: record}}

{{fig:record}} names the parts of paid 40's record. Look at the length: 7 characters of payload, in a record of 15.

`\n` is the newline. A record's characters are its parts added up:

| Event | Length | Check number | Record | Characters |
|---|---|---|---|---|
| paid 40 | 7 | 1829 | `7:1829:paid 40\n` | 1 + 1 + 4 + 1 + 7 + 1 = 15 |
| packed | 6 | 2136 | `6:2136:packed\n` | 1 + 1 + 4 + 1 + 6 + 1 = 14 |
| the note | 11, its newline among them | 4881 | `11:4881:note: Hi\nBo\n` | 2 + 1 + 4 + 1 + 11 + 1 = 20 |

The three records fill 15 + 14 + 20 = 49 characters.

{{figure: map@record}}

The cost: a few characters a record, and the reader must count rather than look. And something must read the records back, the same way.

## Step 4: Read the log back from the start {#scan}

read_log must give back the payloads in order, and stop at the first record that is incomplete or fails its check. Nothing yet reads a record.

> Think first: The disk holds 49 characters. How does the reader find the second record, and how does it know to stop?

TextCodec.decode reads the record that starts at a given position. It gives back a Frame: the payload and the position just after the record. If the record is incomplete or fails its check, it gives back nothing. A length or a check number must be 1 to 9 digits.

{{code: TextCodec.decode}}

{{code: Frame}}

Encode and decode sit in one class, so writing and reading can't disagree about the layout. That's a **codec**: the code that writes a record and reads it back, with the same layout both ways.

| Option | Verdict |
|---|---|
| Parse the records inside read_log | Works at a cost: the layout is then written in one class and read in another, and a change to one breaks the other |
| Encode and decode in one class, and a scan that calls decode | Our pick |

LogScan starts at 0 and decodes record after record until one fails. It keeps the payloads, and the position where the good log ends. Step 6 needs that end.

{{code: LogScan}}

{{code: Journal.readLog}}

read_log returns the scan's payloads and changes nothing.

{{figure: scan}}

{{fig:scan}} scans Ana's disk, after append the note returns 3 and a sync returns 1. Look at each next position: it is where the next record starts.

read_log gives the three, and the good log ends at 49.

{{figure: map@scan}}

The cost: read_log reads the whole disk every time, fine for a few hundred short events. And so far every record is whole.

## Step 5: Lose the buffer in a crash, and stay down {#down}

The warehouse hands in sent, number 4 (three are on the disk), and the power goes before any sync. The writer must not carry on as if nothing happened. Steps 5, 6 and 7 each start from Ana's three records, 49 characters.

> Think first: The power goes with sent buffered. What is lost, what is kept, and what may the writer do until it restarts?

crash stands for that power loss: the buffer is gone, and the disk is kept. The writer is down until recover, which stands for the restart.

| Option | Verdict |
|---|---|
| Carry on taking events after a crash | Breaks: a real crash wipes the count from memory, so it must be read back from the disk before the next number |
| Refuse writes until recover, and keep answering reads | Our pick |

While down, append and sync refuse, and a second crash does nothing. Reads still answer from the disk.

recover reads the disk, keeps the good part of it, empties the buffer, brings the writer up, and numbers on from the survivors. On a writer that never crashed, recover is a plain restart: the buffer is lost and the disk kept.

{{figure: up-down}}

{{fig:up-down}} shows the writer's two states. Look at the loop on Down: what it refuses.

| Call, from the three records | Gives |
|---|---|
| append sent | 4 |
| crash(0) | the buffer is lost; no characters written |
| append x, then sync | -1, then 0 |
| durable_count, then read_log | 3, then the three |
| crash(7), while down | nothing; the disk is still 49 characters |
| recover | the three; durable_count 3 |
| append sent | 4 again |

Journal gains a field, down; its crash and recover are shown at step 8.

{{figure: map@down}}

The cost: sent is lost, and only its sender can hand it in again; nobody was told it was safe. And the power can also go while sync is writing.

## Step 6: Cut the half record off when the writer restarts {#torn-tail}

The power goes while sync is writing sent's record. Five of its 12 characters reach the end of the disk. If recover keeps them, the next sync writes sent behind them, and sent is never read.

| | Characters | Positions |
|---|---|---|
| sent's record, `4:1111:sent\n` | 1 + 1 + 4 + 1 + 4 + 1 = 12 | 49 to 60 |
| What reaches the disk, `4:111` | 5 | 49 to 53 |

> Think first: Five characters of sent's record reached the disk. What must recover do before the writer takes another event?

That's a **torn write**: part of a record on the disk, not all of it. In crash(torn_chars), the first torn_chars characters of the first buffered record reach the disk. The fake writes at most one less than the whole record, so it never leaves a whole record nobody was told about. A real disk can; see Go deeper.

{{figure: tail-kept}}

{{fig:tail-kept}} keeps the tail, on a changed reference whose recover doesn't cut. Look at where the reader stops: at 49, before sent.

The next sync writes sent's record behind it, so from 49 the disk reads `4:1114:1111:sent\n`. decode at 49 reads a length of 4 and a check number of 1114. It counts 4 characters, 1111, and finds a colon where the newline must be. sync said 1 and the count is 4, yet read_log shows three.

| Option | Verdict |
|---|---|
| Keep everything on the disk and write after it | Breaks: sent is synced but never read, and a later recover cuts it: the count falls from 4 to 3 |
| Cut the disk just after the last whole record | Our pick |

A torn record is short: the disk ends before its length, check number or payload is complete. `4:111` ends before its second colon. So decode finds no whole record, and LogScan stops. recover cuts the disk at LogScan's end, just after the last whole record, so the next record starts on a clean edge.

{{code: Disk.truncate}}

{{figure: cut-record}}

{{fig:cut-record}} shows the disk after the crash, then after recover. Look at the cut: just after the third record.

| Call, from the three records | Gives |
|---|---|
| append sent | 4 |
| crash(5) | the disk is 49 + 5 = 54 characters, ending `4:111` |
| read_log | the three; durable_count 3 |
| recover | the three; the disk is 49 characters again |
| append sent, then sync | 4, then 1 |
| read_log | all four |

A crash(1000) is capped at 11 characters, one less than the record: `4:1111:sent`, so 49 + 11 = 60 in all, not read, and cut back to 49. With sent and paid 15 buffered, crash(5) still writes only `4:111`.

{{figure: map@torn-tail}}

The cost: recover reads the whole disk once. And a short record is all this finds; a whole record with one changed character is left to step 7.

## Step 7: Catch a changed character with a check number {#check-number}

A bad spot on the disk changes one character: damage(22) turns the p of packed into X. The length still fits, so a design with the length alone would hold Xacked, an event nobody wrote.

> Think first: One character of packed's record changed. What tells the reader, and what happens to the records after it?

damage(index) turns that character into X, or Y if it was X, and returns true. Position 22 is the p: packed's record starts at 15, and `6:2136:` is 7 characters.

{{code: Disk.damage}}

{{code: Journal.damage}}

The check number is each character's code, its number in ASCII, times its position from 1, summed, then the remainder after dividing by 65521. decode works it out again and compares, and a mismatch makes the record bad. That's a **checksum**: a number worked out from the data, kept beside it, and worked out again to compare.

| Letter of packed | Code | Position | Code x position |
|---|---|---|---|
| p | 112 | 1 | 112 |
| a | 97 | 2 | 194 |
| c | 99 | 3 | 297 |
| k | 107 | 4 | 428 |
| e | 101 | 5 | 505 |
| d | 100 | 6 | 600 |

They add to 2136, the check number. X's code is 88, so Xacked gives 88 x 1 + 194 + 297 + 428 + 505 + 600 = 2112, and the record is bad.

```java
private static int checksum(String text) {
    long sum = 0;
    for (int i = 0; i < text.length(); i++) {
        sum += (long) text.charAt(i) * (i + 1);
    }
    return (int) (sum % 65521);
}
```

```python
def checksum(text):
    return sum(ord(c) * (i + 1) for i, c in enumerate(text)) % 65521
```

| Option | Verdict |
|---|---|
| A design with the length alone | Breaks: Xacked has the right length, so it is read as an event |
| A plain sum of the codes | Breaks: it misses two swapped characters; packed and pcaked both sum to 616 |
| Each code times its position, modulo 65521 | Our pick |

{{figure: two-sums}}

{{fig:two-sums}} puts five short texts under both sums. Look at packed and pcaked, a and c swapped: the weights tell them apart, 2136 against 2134.

The log is trusted only up to the first bad record. A changed reader that skips a bad record and reads on gives paid 40 and the note: the note takes packed's place.

{{figure: damaged}}

{{fig:damaged}} follows damage(22) through the check and recover. Look at what recover keeps: one record.

| Call, from the three records | Gives |
|---|---|
| damage(22) | true |
| read_log | paid 40; durable_count still 3 |
| append sent, then sync | 4, then 1; read_log still paid 40 |
| recover | paid 40; the disk is 15 characters; durable_count 1, next event 2 |

We ran all 49 single damages of these three records, and every one is caught. damage(-1) and damage(49) return false.

{{figure: map@check-number}}

The cost: a check finds damage, but can't undo it: recover cut packed and the note, though both were synced. Go deeper, on damage, says what can. Two changes can cancel: ab and ca both give 293. And a change at position 65521 adds nothing: 65521 a's with the last made X read back as good, and the requirements set no limit on length.

## Step 8: Tell each caller only after its sync {#acks}

Two threads now hand events in: T1, the checkout, and T2, the warehouse. T1 must not tell Ana she has paid until paid 40 is durable, and nothing yet tells it when that is.

> Think first: T1 hands in paid 40. At what moment may it tell Ana she has paid, and what tells it so?

A thread is only a name on the call here. submit(thread, payload) is append with a name, and Journal puts the name in AckQueue's waiting list, under the event's number. So T1's submit of paid 40 gets 1, and the list notes t1 waiting for 1. sync writes, raises the durable count, and only then releases every waiting name up to it, in order, written t1:1.

That line is an **acknowledgement**, an ack for short: the message that tells a caller its event is safe. take_acks hands the ready acks over and empties the list. The app calls it whenever it wants to tell its callers.

{{code: AckQueue}}

{{code: Journal.sync}}

| Option | Verdict |
|---|---|
| Tell the caller inside submit | Breaks: paid 40 is only in the buffer; a crash, and Ana was told something false |
| Let the caller compare its number with durable_count | Breaks: numbers are given again after a crash: T1's lost 5 goes to T2's packed 15, and the count reaches 5 |
| Release the waiting names inside sync, after the write | Our pick |

append is a submit with the empty name, never listed. A crash drops the waiting names, since their events are gone; so does recover. Acks already released stay until taken, and are still true.

{{code: Journal.crash}}

{{code: Journal.recover}}

{{code: Journal.takeAcks}}

{{figure: acks}}

{{fig:acks}} runs two submits, a sync and take_acks on a fresh writer. Look at when AckQueue's release comes: after the disk's write.

{{figure: waiting}}

{{fig:waiting}} carries on from there: the disk holds paid 40 and packed, and both acks were taken. It goes a row a call, through a crash. Look at T1's paid 15: it waits under 5, and the crash drops it.

T2's packed 15 then takes number 5. T1 is never told about paid 15, so it hands it in again: number 6, and t1:6 after the next sync.

So nothing is acknowledged before it is on the disk, while calls come one at a time.

{{figure: map@acks}}

The cost: every caller waits for a whole sync, about a millisecond. And the number is a place, not a name: after a crash it can mean another event.

## Step 9: Let one sync cover a batch of callers {#batch}

A sync costs about a millisecond, whatever it holds. Synced one by one, T1 and T2 each pay it alone. The writer should sync by itself, once, for everyone waiting.

> Think first: Two callers are waiting and the disk costs a millisecond a sync. How many syncs should they cost, and who starts one?

set_batch(size) makes Journal sync by itself right after an accepted event that leaves at least size buffered. One sync then makes them all durable and releases them all, in event order. That's **group commit**: one write to the disk for many callers. Here the call that fills the batch runs it; with real threads, the waiting callers share that one sync.

| Option | Verdict |
|---|---|
| A sync for every event | Works at a cost: a millisecond for each caller, though the disk could have taken them all at once |
| Sync once a set number are waiting | Our pick |

A size below 1 turns it off, and it starts off. Nothing is accepted while down, so nothing triggers then.

{{code: Journal.append}}

{{code: Journal.setBatch}}

EventWriter is finished here.

{{code: EventWriter}}

{{figure: shared-sync}}

{{fig:shared-sync}} sets a sync for each caller beside batches. Look at the last row: 4 syncs for 200 callers. At about a millisecond a sync, 200 callers one by one cost about 200 ms; in batches of 50, 200 / 50 = 4 syncs, about 4 ms.

| Call, on a fresh writer | Gives | Durable count |
|---|---|---|
| set_batch(2), then submit t1 paid 40 | 1; take_acks none | 0 |
| submit t2 packed | 2; two are buffered, so sync runs; take_acks t1:1, t2:2 | 2 |
| append, empty payload | -1, and no sync | 2 |
| set_batch(3), submit t2 sent, submit t1 paid 15 | 3 and 4; take_acks none | 2 |
| sync | 2; take_acks t2:3, t1:4 | 4 |

{{figure: map@batch}}

The cost: a caller waits until the batch fills or someone calls sync. The reference has no clock, so a batch has no time limit; Go deeper adds one.

## Step 10: Make the record format a part you can swap {#new-format}

Another team wants the log in its own format: the check number first, then the length, with bars between. No caller should change, and recovery must still find the end of the log.

> Think first: A second record format arrives. Which classes change, which don't, and what happens to the log already written?

Journal and LogScan already ask one object to encode and decode. In Java that becomes a promise, the RecordCodec interface: a list of methods a class promises to have. TextCodec keeps it.

```java
/** Turns a payload into a record and reads a record back. */
interface RecordCodec {
    String encode(String payload);

    /** The record that starts at this position, or null if it is incomplete or fails its check. */
    Frame decode(String data, int start);
}
```

```python
"""Python needs no interface. TextCodec, or any object with
encode(payload) and decode(data, start), will do."""
```

A new format is a class beside TextCodec. One line changes, where EventWriter builds its Journal with a TextCodec. In Java, Journal and LogScan hold the codec as a RecordCodec. Disk, AckQueue and every caller stay as they are, and recover reads through the same two methods.

Formats behind one interface, picked when the writer is made: that's the **Strategy pattern**.

| Option | Verdict |
|---|---|
| A branch on the format's name inside encode and decode | Works at a cost: every new format edits the code every record goes through |
| An interface, and a class for each format | Our pick |

{{figure: twist-new-format}}

{{fig:twist-new-format}} sorts the classes by what the new format does to them. Look at the last row: what stays the same.

We ran a changed reference with a bar format. It writes paid 40 as `1829|7|paid 40\n`, and reads its own log back.

{{figure: old-disk}}

{{fig:old-disk}} hands it Ana's disk as the text format wrote it. Look at the last strip: read_log and recover give nothing, and the disk is cut to 0 characters.

{{figure: map@new-format}}

The cost: a log must be read in the format that wrote it, and nothing on the disk says which. A new format needs a new, empty log, or a first line naming the format.

## Step 11: Take a number and buffer it in one step {#many-writers}

On real threads, T1 and T2 submit at the same instant. Both add to the buffer, then both work out their number: both get 2. T2's name replaces T1's in the waiting list, and T1 is never told.

> Think first: T1 and T2 submit at the same instant while a sync is writing. What must happen as one step, and what may run outside it?

That's a race: two threads' steps interleave, so the result depends on timing. The smallest one: T1 reads a count of 1 and T2 reads a count of 1; both write 2, and one addition is lost.

No test can make two calls overlap, so the reference has no lock, and an implementation round may skip this step. We made each race below by splitting a reference method in two and running a call between the halves.

{{figure: two-appends}}

{{fig:two-appends}} runs append's two halves: buffer, then take a number and wait. Look at the two numbers: both 2. sync then gives take_acks t2:2 alone.

Buffering an event and taking its number must be one step no other thread can split. A **lock** gives that: a guard only one thread can hold at a time, while the others wait.

{{figure: write-then-count}}

sync has a race of its own: it writes, then counts the buffer. {{fig:write-then-count}} puts T2's submit between. Look at the last release: t2:3, for sent, which was never written. read_log shows paid 40 and packed, and recover sets the count to 2.

| Option | Verdict |
|---|---|
| No lock, since each call is quick | Breaks: T1 and T2 both get 2, and T1 is never told |
| One lock around every call, the disk write included | Works at a cost: every submit waits for each millisecond-long sync |
| The lock around the buffer and the counts; the write outside it | Our pick |

append takes the lock, buffers, takes the next number from a counter, and lets go. If its event fills a batch, it runs sync only after letting go, since sync takes the lock itself.

sync takes the lock only to take the whole buffer, leave an empty one in its place, and note the last number. With the buffer taken away, its length no longer gives the next number: that's why append keeps a counter. sync writes with the lock let go, then takes it again to raise the count and release. A second lock, the sync lock, is held by one sync at a time, so the log stays in number order.

```java
// Real threads, code to read: lock guards pending, next, durable, down, acks; syncLock the disk.
int sync() {
    syncLock.lock();
    try {
        List<String> taken;
        long last;
        lock.lock();
        try {
            if (down || pending.isEmpty()) return 0;
            taken = pending;
            pending = new ArrayList<>();
            last = next - 1;
        } finally {
            lock.unlock();
        }
        StringBuilder out = new StringBuilder();
        for (String payload : taken) out.append(codec.encode(payload));
        disk.write(out.toString());   // write and fsync; appends go on meanwhile
        lock.lock();
        try {
            durable = (int) last;
            acks.release(durable);
        } finally {
            lock.unlock();
        }
        return taken.size();
    } finally {
        syncLock.unlock();
    }
}
```

```python
def sync(self):
    """Real threads, code to read. self.lock guards pending, next, durable,
    down and acks; self.sync_lock guards the disk."""
    with self.sync_lock:
        with self.lock:
            if self.down or not self.pending:
                return 0
            taken, self.pending = self.pending, []
            last = self.next - 1
        self.disk.write("".join(self.codec.encode(p) for p in taken))  # write and fsync
        with self.lock:
            self.durable = last
            self.acks.release(self.durable)
        return len(taken)
```

durable_count takes the lock, and read_log the sync lock. crash and recover take both, the sync lock first, as sync does, so no two calls wait on each other for ever.

{{figure: fixed-sync}}

{{fig:fixed-sync}} runs the same calls with the locks. Look at T2's submit: it lands during the write and gets 3. This sync releases t1:1 and t2:2, and the next t2:3, as the reference does one call at a time.

{{figure: map@many-writers}}

The cost: appending threads wait for the lock only for a few moves in memory, never for the disk, except the one whose event fills a batch. read_log, crash and recover may wait for a whole sync.

## The final design {#final}

{{figure: map}}

Read it from the top. Journal alone knows the buffer, the durable count and the disk, and the order they change in. TextCodec alone knows the layout, LogScan alone reads the log, and AckQueue never knows the disk.

{{figure: cy-order}}

{{fig:cy-order}} follows Cy as he pays again, on a healthy writer. T1, T2 and one anonymous append handed in Ana's three, one sync wrote them, and t1:1 and t2:2 were taken. Then set_batch(2). Follow his payment down to the Disk and back.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: when an event is safe, the record, what a crash does |
| 10 | Steps 1 to 4: numbers, sync, the record, the scan |
| 12 | Steps 5 to 7: down, the torn tail, the check number |
| 8 | Steps 8 and 9: acks, and one sync for many |
| 5 | Step 10: a second format |
| 5 | Step 11, or a change from Go deeper |

Write encode, decode, LogScan and sync in full, and name the rest. If time runs short, speak the batch, but trace the torn tail and the damaged record on Ana's 49 characters.

What each level should show:

{{levels}}

## Recap {#recap}

1. Ana's first events: numbered from the disk's count and the buffer.
2. A crash would take them: one sync writes the buffer.
3. The note's newline: the length first.
4. Reading back: one codec, and a scan to the first bad record.
5. sent lost: down until recover, which numbers on from the disk.
6. Five characters of sent: recover cuts after the last whole record.
7. Xacked: a check number weighted by position.
8. Ana told too early: acks released inside sync, after the write.
9. A millisecond a caller: one sync for a batch.
10. Another team's format: an interface, a class each.
11. Fifty threads: a lock around the number and the buffer, the write outside it.

Because each event is written to the log before anyone is told, this is called a write-ahead log (WAL).

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### What a real file adds {#real-file}

A failed fsync can't simply be tried again, since what was lost is unknown: stop and recover. A new file needs its folder synced too. A crash may leave junk, which the check number very likely catches; real logs use a CRC, a stronger check number. Our damage writes only X or Y, so junk in a length's digits can't be shown here.

### A crash in the middle of a sync {#mid-sync}

{{figure: mid-sync}}

Look at the last strip: paid 15 twice. A real disk can keep whole records of an unfinished sync; we ran it by writing paid 15's record, then crashing. recover keeps it, nobody was told, and T1 hands it in again. An id inside each event lets a reader drop the second.

### A batch that never fills {#batch-wait}

With set_batch(3) and two events, T2 and T1 wait until someone calls sync. Real writers sync after a size or a short wait, whichever comes first. The time would come in as a number on the calls, never from a clock.

### When damage cuts acknowledged events {#repair}

After damage(22), recover cuts packed, the note and an acked t2:4 for sent. To repair, keep a second copy of the log on another machine and read the bad record from there, or stop and ask someone. Reused numbers also break event order. Say t2:4 was released but take_acks not yet called: T1's paid 15 becomes 2, and take_acks gives t2:4, then t1:2.

### Starting a new file when the log is large {#rotation}

{{figure: twist-rotation}}

Look at the last file, the only one written. The disk becomes a list of files, called segments, and numbers run on across them. A full one is closed after a sync, so recover scans only the last; damage in an older one still needs its own check.

### A reader following the log {#reader-while-writing}

{{figure: tail-reader}}

Look at the last cell. A reader trusts records up to the durable end. It remembers the position after its last good record and decodes from there. A record still being written fails the check recovery uses, so it waits and tries again.

### In a machine coding round {#coding-round}

Plan on 110 minutes. Java has a file for each of the eight classes; Python keeps them in five, with LogScan beside Journal.

{{timeplan}}

Build append, sync and the record first, then crash, recover and damage, then acks and batches. Reviewers ask where the layout is written, when a caller is told, and where recover cuts.

### In an implementation round {#stage-by-stage}

The stages are steps 1 to 4, 5 to 7, and 8 and 9; steps 10 and 11 may be skipped. Tests that catch people: an empty payload, crash twice, recover with no crash, a capped tear, damage out of range, and acks kept through a crash.
