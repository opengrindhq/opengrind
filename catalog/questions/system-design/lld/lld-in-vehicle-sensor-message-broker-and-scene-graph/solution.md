## The question {#question}

A car carries sensors and the parts that act on what they see. Design the classes that move each sensor reading to the parts that want it, and keep a shared picture of what is around the car.

We'll follow one test car. It drives up behind a truck, with a cyclist, the bike, at the kerb. Its radar, lidar and camera send readings. A radar reading's value is metres to the truck.

Three parts listen, in this order. Dash, the dashboard screen, hears the camera and reads slowly. Brake, the emergency brake, hears the radar and lidar. Planner, which plans the path, hears all three.

{{figure: test-car}}

{{fig:test-car}} shows who sends and who listens. Look at the chips: every queue, the line where one part's readings wait, holds 3, and the truck is 40 metres ahead.

One problem to keep in mind. Dash stops reading while the camera keeps sending. Dash's slowness must cost Brake nothing, and Dash may lose only its own oldest frames, counted. Steps 1 and 2 answer it.

The car also keeps a scene of the objects around it. Planner reads it while updates arrive, and must never see a mix of two moments.

Your code is checked by a fixed set of tests. They call one class, VehicleBus, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What is a reading, and is a sensor a class? | A reading is one measurement: a topic, the name of what was measured, such as radar; a number that goes up with each reading, its sequence number; and a whole number value. A sensor is whoever calls publish, which sends a reading to the bus. |
| Do the parts run on their own threads, and is there a clock? | The tests call one method at a time, and nothing reads a clock. Be ready to say what threads would break. |
| Who gets a reading, and where does it wait? | A subscriber is a part that asks for some topics' readings. Each has its own queue, and every queue holds the same number, given when the bus is made. When one is full the oldest goes, counted as dropped. |
| What about a reading that arrives late or twice? | Its number must be higher than the last one on its topic, or publish returns -1. Topics count separately, and a reading nobody hears still counts. |
| When there's time for only a few readings, whose go first? | Each subscriber has a level: a whole number, 0 at first, higher more urgent. deliver hands out up to a budget, a count of readings that stands for the time one slice has, most urgent first. A tie goes to whoever subscribed first. |
| What is the scene, and what does a reader see? | Objects by id, each with a value and a time. An update counts only if it is newer than that object's time. A reader opens a view, the scene as it was then, and holds one until it closes. |
| How big, and what survives a restart? | A few dozen subscribers, topics and objects, so a scan over them is fine. Everything lives in memory, and a restart loses it. |

A thread is a line of work that runs alongside others in one program. A lock is something only one thread can hold at a time.

These are the calls the tests make, written the Python way; Java spells them in camelCase, such as setPriority. Each is built in the step that needs it. A refused call changes nothing, and nothing throws.

| Call | Takes | Returns; when refused |
|---|---|---|
| subscribe, unsubscribe | a subscriber, a topic | true when it changed something; false |
| publish | a topic, a number, a value | how many queues it reached; -1 when stale |
| poll | a subscriber | the oldest reading as topic:seq:value; the empty string |
| pending, dropped | a subscriber | readings waiting, readings lost; 0 for an unknown name |
| set_priority | a subscriber, a level | true; false for an unknown name |
| deliver | a budget | up to that many lines, each a name and a reading |
| update_object | an object, a value, a time | true when newer; false |
| scene_version | nothing | how many updates were applied |
| open_snapshot, close_snapshot | a reader | the version it now holds, or -1; true, or false |
| read; read_latest | a reader and an object; an object | the value, or -1 |
| objects | a reader | id=value for each object in its view, sorted by id |
| set_latest_only | a subscriber, on or off | true; false for an unknown name |

The reference is our working solution, in Java and in Python, and every value here comes from running it. Code is shown in both languages. Where we try a design we didn't pick, we ran a changed copy of the code, a side run, and say so.

The question also asks about threads, registered publishers, a scene graph and latency under bursts. The reference has no threads, no lock and no clock, and any caller may publish on any topic. Our scene graph is just a table from each object to its value and time, with no edges.

Nothing is timed: what is bounded is each queue's length and the work of one deliver.

Not now, and in Go deeper: readings too old to use, a queue size per subscriber, two writers at once, and objects within 50 metres. Out: sensors as classes, turning readings into scene updates, and saving anything.

## Step 1: Put each reading in every listener's own queue {#fan-out}

The radar sends its first reading: the truck is 40 metres ahead. Brake and Planner both hear radar, and each must get it. Dash hears only the camera and must not.

> Think first: One radar reading, two listeners. Where does it wait, and what does publish return?

> Know first: A class diagram draws each class as a box, with lines for which class holds which. A map is the language's lookup table, from a key to a value. A queue is a line where the first in is the first out.

A Broker, the class in the middle that routes readings, keeps every subscriber in a map by name, in the order they first subscribed. Java uses a LinkedHashMap and Python a dict, and both keep that order. Step 4 needs it to break ties.

A Subscriber keeps its name, its topics and its own queue. subscribe makes the Subscriber on its first call, then adds the topic. It refuses an empty name or topic, or a topic already there.

{{code: Broker.subscribe}}

The capacity it hands each Subscriber is step 2's limit; for now the queue has none. Java's `topics.add` answers false for a known topic, and Python checks first. unsubscribe removes a topic, or answers false.

A reading is stored as a Message: a topic, a number and a value. It is never changed once made, so one Message can sit in every queue that wants it, with no copy. In Python it is a frozen dataclass.

{{code: Message}}

publish walks the subscribers. It puts the reading in the queue of each one that hears its topic, and returns how many. Step 3 adds a check before the walk and shows the whole method. That's **publish-subscribe**: the radar names a topic and never knows who listens.

poll takes the oldest reading from one queue, or answers the empty string.

{{code: Subscriber.take}}

{{code: Broker.poll}}

The tests call VehicleBus. It holds a Broker and passes each call on, with no rule of its own.

{{figure: first-radar}}

{{fig:first-radar}} follows radar 1. Look at Dash's queue: it stays empty, and publish returns 2.

| Option | Verdict |
|---|---|
| One list for the whole bus, each subscriber reading its topics from it | Works at a cost: every subscriber needs its own read cursor into the list, and the list needs a rule for when a reading may be deleted |
| The radar keeps its own list of listeners and calls each | Works at a cost: every sensor repeats the same loop, and a new listener means changing the sensor |
| A Broker that walks the subscribers, and a queue in each | Our pick |

{{figure: one-list}}

{{fig:one-list}} puts the first three readings in one shared list. Look at Dash: it has read nothing, so the list must keep everything Dash might want.

Every subscribe so far answered true. Brake to radar again is false, and so is the empty name. Brake polls radar:1:40, then the empty string, and Planner polls the same reading from its own queue.

camera 1 reaches 2. Planner unsubscribes from camera, so camera 2 reaches only Dash, but Planner still polls camera:1:2: what was queued stays. Planner subscribes to camera again. Ghost, a name nobody subscribed, polls the empty string.

So far: Dash holds camera 1 and camera 2. Brake and Planner hold nothing. This is the class diagram; it grows with each step.

{{figure: map@fan-out}}

The cost: the queues have no limit. Dash reads slowly, and the camera keeps sending.

## Step 2: Give each queue a limit and drop its oldest {#bounded}

Dash holds two camera frames, and the camera sends three more. With no limit its queue grows for as long as the car drives, and nothing tells anyone Dash has fallen behind.

> Think first: Dash's queue of 3 is full and a frame arrives. What leaves, who knows, and what happens to Planner?

Each queue holds at most the capacity given when the bus is made, here 3. A **bounded queue** is a queue with such a limit. The Broker keeps the capacity, and a capacity below 1 counts as 1.

When a reading arrives at a full queue, the oldest in that queue goes, and that subscriber's dropped count goes up by one. The oldest goes because the newest says most about the road now. These are the last lines of Subscriber.offer, copied from the reference; step 8 shows the whole method.

```java
if (queue.size() >= capacity) {
    queue.pollFirst();
    dropped++;
}
queue.addLast(message);
```

```python
if len(self.queue) >= self.capacity:
    self.queue.popleft()
    self.dropped += 1
self.queue.append(message)
```

The rule sits in Subscriber, which owns the queue, so a full queue touches no other queue. dropped answers 0 for an unknown name, as pending does.

{{figure: camera-burst}}

{{fig:camera-burst}} runs camera 3, 4 and 5. Look at Dash's last row: it holds 3, 4 and 5, and has dropped 2, frames 1 and 2. Planner holds the same three and has dropped none, since its queue had room.

| Option | Verdict |
|---|---|
| Make the camera wait until Dash has room | Breaks: Planner hears the camera too, so the slowest listener would set the pace for every other |
| Refuse the newest when the queue is full | Breaks: in a side run, Dash keeps frames 1, 2 and 3 and shows camera:1:2, the oldest view of the road |
| One list of 3 for the whole bus, dropping its oldest | Breaks: in a side run on a fresh bus, the list holds radar 2, camera 3 and 4; then camera 5 pushes radar 2 out before Brake reads it |
| Drop the oldest from that subscriber's own queue, and count it | Our pick |

Each camera publish reaches 2, and Planner polls all three. Then radar 2 38 reaches 2. Brake and Planner poll it, and Dash polls camera:3:3. A side run on VehicleBus(0), then VehicleBus(-5), with camera 1 and 2 to one subscriber: pending 1, dropped 1.

So far: Dash holds camera 4 and 5 and has dropped 2. Brake and Planner hold nothing. Subscriber's note changes.

{{figure: map@bounded}}

The cost: Dash loses frames, and dropped is the only sign. Every subscriber gets the same limit; Go deeper says what a limit for each would change.

Then, after a glitch, the radar sends reading 2 a second time. Both listeners would queue it again.

## Step 3: Refuse a reading that is late or repeated {#stale}

The radar sends reading 2 again, then 4, then a late 3. Brake would act on the truck's distance twice, and then on an older one after a newer.

> Think first: Radar reading 3 arrives after 4. What does publish return, and what has changed when it does?

The Broker remembers the highest number published on each topic, in a map from topic to number, starting at 0. That's a **high-water mark**: the highest seen so far, which never goes down.

A reading at or below it is stale. publish returns -1 before it touches any queue, so nothing changes. Otherwise the mark moves, even when nobody hears the topic. An empty topic is stale too.

{{code: Broker.publish}}

The check is made once, in the Broker, so two listeners can never disagree about what is stale.

{{figure: radar-numbers}}

{{fig:radar-numbers}} runs six publishes. Look at radar 3: the mark is already 4, so it returns -1 and the mark stays 4.

sonar 1 reaches 0, since nobody hears sonar, but its mark moves to 1, so sonar 1 again is -1. The empty topic is -1. lidar 1 35 reaches 2.

| Option | Verdict |
|---|---|
| Each subscriber remembers the last number it got | Breaks: in a side run, sonar 5 reaches nobody, Brake subscribes to sonar, and a late sonar 3 reaches 1; the reference answers -1 |
| Hold readings back and put them in order | Works at a cost: every reading waits for the missing one, and the newest is what a car needs |
| Refuse only an exact repeat of the last number | Breaks: a late 3 after 4 is accepted, and Brake sees the truck farther away than it was |
| One mark per topic in the Broker, checked first | Our pick |

So far: Dash holds camera 4 and 5, dropped 2. Brake and Planner each hold radar 4 and lidar 1. Broker's note changes.

{{figure: map@stale}}

With one call at a time, nothing comes between the check and the move of the mark. The cost: a late reading is thrown away, not used. And the mark never goes down, so a sensor that restarts its count at 1 is refused for ever; Go deeper.

Routing is done. Now a short time slice comes, with room for four readings. Dash subscribed first, so with nothing else to go on its old frames go before Brake's radar.

## Step 4: Hand out the most urgent readings first {#urgent-first}

Queues now: Dash holds camera 4 and 5, and Brake and Planner each hold radar 4 and lidar 1. deliver 4, with every level at 0, gives Dash's two old frames first, then Brake's radar and lidar. Planner gets nothing. The brake waited behind the dashboard.

> Think first: Room for four readings, and three subscribers waiting. Whose go first, and how is a tie decided?

set_priority gives a subscriber any whole number as its level, negative too, and answers false for an unknown name. deliver hands out readings one at a time, up to the budget.

For each reading, deliver scans the subscribers in the order they subscribed. It keeps the one with the highest level that has a reading waiting, and takes that one's oldest. Only a strictly higher level replaces the one found, so a tie goes to whoever subscribed first.

{{code: Broker.deliver}}

That's **strict priority**: a level is served only when every higher level has nothing waiting. deliver stops early when nothing waits. It takes from the same queues as poll, so Planner polls radar 4 and lidar 1 itself.

Then Brake is set to 10 and Planner to 5: true. Ghost: false. radar 5 32, camera 6 4 and lidar 2 31 reach 2 each.

{{figure: four-lines}}

{{fig:four-lines}} sets the two delivers side by side. Look at the first two lines with every level at 0: Dash goes first, only because it subscribed first. With Brake at 10, Brake empties first, then Planner.

deliver 0 and deliver -1 give nothing. deliver 5 gives Planner lidar:2:31, then Dash camera:6:4, and stops, with nothing left.

| Option | Verdict |
|---|---|
| Take turns, one reading from each subscriber | Breaks: in a side run, turns in level order give Brake radar 5, Planner radar 5, Dash camera 6, and only then Brake lidar 2 |
| Break ties by name, so the answer is always the same | Breaks: we were told a tie goes to who subscribed first; Brake would beat Dash only because B comes before D |
| Keep the subscribers in a heap by level | Works at a cost: it must change whenever a queue empties or a level moves; a scan over a few dozen is simpler |
| Scan for the highest level with a reading, for every reading | Our pick |

So far: every queue is empty, and Dash has dropped 2. Brake is at 10, Planner at 5, Dash at 0. Two notes change.

{{figure: map@urgent-first}}

The cost: Dash waits while anyone above it has a reading. If Brake always has one, Dash is never served; Go deeper runs it.

Now the truck is seen by radar and lidar at different moments. Planner needs one picture of what is out there.

## Step 5: Keep each object's newest reading by its time {#scene-time}

Lidar sees the truck at 38 metres at time 120. Then a camera reading of 45 metres, taken at time 110, arrives late. Kept in arrival order, the scene would move the truck back to 45.

> Think first: A truck reading taken at 110 arrives after one taken at 120. What happens, and why doesn't it block the bike?

SceneGraph keeps the scene: each object's value and the time of the reading behind it. An update counts only if the object is new, or its time is strictly higher than the one held.

That's **last writer wins**: the latest time decides, not the latest arrival. At a tie, the one already held stays. Each object keeps its own time, so a reading of the bike at 105 counts though the truck holds 120.

A version is one state of the scene. For now it is only a counter of the updates applied, up by one with each. A time, not a topic's number, orders the scene, because several sensors report one object.

{{code: SceneGraph.update}}

Its last line makes a new version; step 6 says why. A value must be 0 or more, since -1 means "not there".

The scene is not fed by the bus. In a car a fusion part, a subscriber like any other, would call update_object; here the caller does. VehicleBus holds a SceneGraph beside the Broker, and the two never meet.

{{figure: truck-times}}

{{fig:truck-times}} runs five updates. Look at the bike: nothing is held for it, so 105 counts, though the truck holds 120.

| Option | Verdict |
|---|---|
| Apply every update in the order it arrives | Breaks: in a side run, the truck ends at 45, the late camera reading |
| One time for the whole scene | Breaks: in a side run, bike at 105 is refused, because the truck holds 120 |
| Use the radar topic's number to order scene updates | Breaks: lidar and camera count separately, so their numbers can't be compared with radar's |
| A time per object, strictly newer wins | Our pick |

An empty id, a value of -1 or a time of -1 answers false. scene_version is 3. read_latest gives truck 38, bike 12, and cone -1.

So far: version 3, truck 38 at 120 and bike 12 at 105. SceneGraph joins the class diagram.

{{figure: map@scene-time}}

The cost: two readings of one object with the same time keep the first, whatever the second's value. A side run of truck 39 at 120 after truck 38 at 120 answers false, and the truck stays 38. A coarse clock makes such ties common.

And Planner reads the bike, then the truck, while two updates land between its reads.

## Step 6: Build a new version for every update {#versions}

Planner reads the bike, 12. Then bike 10 at 130 and truck 36 at 140 land. Planner reads the truck: 36. Bike 12 with truck 36 was never the scene at any moment.

> Think first: Planner reads twice while updates land. How do both reads come from the same moment?

{{figure: two-reads}}

{{fig:two-reads}} reads the live scene twice, in a side run with read_latest. Look at the first strip: bike 12 and truck 36, a pair no version held.

Never edit what someone may be reading. A Snapshot is one version: the values, the times and its number. It is never changed once made. That holds by agreement: neither language stops code from editing its maps.

An update copies the current Snapshot's two maps, changes the copy, and makes it current. That's **copy-on-write**. Each version stands alone: it holds full copies and knows no other version.

{{code: Snapshot.withObject}}

A reader's view is the Snapshot it holds. Here is open in a first form, written for this step: it puts the current Snapshot in a table from reader to the version it holds.

```java
int open(String reader) {
    pinned.put(reader, current);
    return current.version;
}
```

```python
def open(self, reader):
    self.pinned[reader] = self.current
    return self.current.version
```

read looks only in the reader's Snapshot. A missing object, or a reader with none, gives -1.

{{code: SceneGraph.read}}

{{code: Snapshot.valueOf}}

{{figure: three-scenes}}

{{fig:three-scenes}} builds versions 4 and 5 while Planner holds 3. Look at the last strip: Planner stays on version 3.

| Option | Verdict |
|---|---|
| One map, and a lock that readers hold while they read | Breaks: Planner holds it across a whole planning cycle, and the lidar's update waits for it, so a reader delays a sensor |
| Copy the scene for each reader when it opens | Works at a cost: a copy per open, and every reader that opens at once pays it |
| Copy only the object that changed into the old map | Breaks: that is an edit of the map Planner holds; a side run gives truck 36 on its second read |
| Copy once per update, and let readers share the versions | Our pick |

open_snapshot Planner gives 3, and Planner reads bike 12. The two updates make version 5. Planner reads truck 38, from version 3, while read_latest gives truck 36. objects lists Planner's view by id: bike=12, truck=38.

So far: version 5, truck 36 and bike 10. Planner holds version 3. Snapshot joins the diagram, and SceneGraph's note changes.

{{figure: map@versions}}

The cost: each update copies both maps. A few dozen objects make that small; Go deeper says what a large scene needs.

And Planner opens again in the middle of its cycle. This open replaces its view, so its next read jumps to a newer version.

## Step 7: Let each reader hold one view until it lets go {#one-view}

Planner opens again in the middle of its cycle. With step 6's open, the second open replaces its view. In a side run its next read of the bike gives 10, not 12: the reader jumped to a newer version mid-cycle.

Brake wants the truck as it is now, and has no use for a view.

> Think first: Planner opens twice, and Brake reads with no view. What does each call answer?

SceneGraph keeps, for each reader, the version it holds. A second open is refused with -1 until the reader closes, and an empty name is refused too. So a reader holds at most one version.

{{code: SceneGraph.open}}

close lets go, or answers false if there was no view. The reader may then open again, at the newest version.

{{code: SceneGraph.close}}

read_latest reads the current version, with no view.

{{code: SceneGraph.readLatest}}

Inside one view every read sees the same moment. That's **snapshot isolation**, here only its read half: a read-only view, with no transactions or write conflicts. objects lists a view's objects sorted by id.

{{figure: planner-view}}

{{fig:planner-view}} runs the calls on Planner's view. Look at the first row: the second open answers -1, and Planner keeps version 3.

| Option | Verdict |
|---|---|
| A second open moves the reader to the newest version | Breaks: Planner, mid-cycle, reads bike 10 after bike 12 from what it takes as one view; we were told a second open leaves the first |
| Many views per reader, each with an id | Works at a cost: every read must name its view, and nothing bounds how many old versions a forgetful reader keeps alive |
| Close the old view when a new update lands | Breaks: Planner's next read would answer -1 in the middle of its cycle |
| One view per reader; a second open is refused | Our pick |

Brake reads the truck with no view: -1, and its objects list is empty; read_latest gives 36. Then Planner's calls: close, true; close again, false; open, 5. It reads truck 36 and cone -1.

So far: version 5. Planner holds version 5; nobody else holds one. SceneGraph's note changes.

{{figure: map@one-view}}

The cost: a reader that never closes keeps its version alive for ever. That is at most one held version per reader, shared when readers hold the same one, and a few dozen readers bound it.

The scene is done. Back on the bus, a burst of radar fills Planner's queue of 3 and pushes out the one lidar reading it still needed.

## Step 8: Keep only the newest reading of each topic {#newest-only}

Each tick is one publish, then deliver 1, from lidar 3 to radar 10. deliver 1 hands out one reading, and Brake, at level 10, takes it each tick. Planner never gets a turn, so it falls behind.

> Think first: Planner's queue holds radar 6, 7 and 8. Then lidar 4, radar 9 and radar 10 arrive. Which readings should Planner be left with?

lidar 3 29, radar 6 30, radar 7 28 and radar 8 27 each reach Brake and Planner. Planner's queue of 3 fills with lidar 3, radar 6 and 7. Then radar 8 pushes out lidar 3, the oldest: Planner's dropped is 1.

Planner only cares about each topic's newest reading. set_latest_only turns that on for one subscriber, and answers false for an unknown name. It removes nothing by itself.

With it on, an arriving reading first removes any reading of its topic already in that queue. Each one removed counts as dropped. Then the new one joins the end, and the oldest still goes if the queue is full. That's **conflation**: many readings of one thing folded into the newest.

It is a rule of how a reading enters one queue, so it lives in Subscriber.offer, now in full.

{{code: Subscriber.offer}}

{{figure: radar-burst}}

{{fig:radar-burst}} follows Planner's queue tick by tick. Look at radar 10: without the rule Planner would read lidar 4, then radar 9 and 10; with it, lidar 4 and radar 10 only.

The two runs, from radar 6, 7 and 8 queued and dropped 1:

- Off: lidar 4 pushes out radar 6, leaving radar 7, 8, lidar 4. radar 9 and 10 push out radar 7 and 8. Planner's dropped goes 2, 3, 4.
- On: lidar 4 pushes out radar 6, the oldest: dropped 2. radar 9 removes radar 7 and 8, leaving lidar 4, radar 9: dropped 4. radar 10 removes radar 9, leaving lidar 4, radar 10: dropped 5. Planner polls lidar:4:26, then radar:10:24.

| Option | Verdict |
|---|---|
| Give Planner a bigger queue | Works at a cost: in a side run with a queue of 6, after radar 10 it holds radar 6, 7, 8, lidar 4, 9, 10 and has still dropped lidar 3 |
| Replace the queued reading where it stands | Breaks: in a side run on the same calls, radar 9 takes radar 7's place ahead of lidar 4, so Planner polls radar 10 before lidar 4; we were told it joins the end |
| Add a check in publish for subscribers that want the newest only | Breaks: the Broker would reach into a queue it doesn't own, and every new queue rule would edit routing |
| Remove the topic's queued reading, count it, and add the new one at the end | Our pick |

The limit still holds. A side run on a fresh bus put Planner on four topics, newest only. After radar, lidar and camera, a sonar reading pushes out radar: dropped 1, and the queue is lidar, camera, sonar.

What changed: a field and a branch in Subscriber, a setter in Broker, a pass-through in VehicleBus. What didn't: the stale check, the fan-out, deliver and the scene.

So far: every queue is empty. Planner has dropped 5 and Dash 2. The scene is version 5, and Planner holds it. Subscriber's note changes.

{{figure: map@newest-only}}

The cost: every reading that arrives scans the whole queue. With 3 to scan that is nothing; a long queue would want a map from topic to its place.

This is the final design.

## The final design {#final}

{{figure: map}}

Read it from the top. VehicleBus passes every call on. The Broker owns the subscribers and the marks: it refuses stale readings, fans readings out and picks whose goes next. Each Subscriber decides how a reading enters its own queue, and SceneGraph keeps the current version and each reader's.

{{figure: last-lidar}}

{{fig:last-lidar}} follows a normal reading and a normal update. Look at messages 5 and 6: deliver 1 serves Brake first, at level 10. Then the truck is seen at 34 at time 150: version 6. Planner still reads 36 from version 5, and read_latest gives 34.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: who owns a queue, what a late reading does, one call at a time |
| 12 | Steps 1 to 3: the fan-out, the limit, the stale check |
| 6 | Step 4: the most urgent first, and ties |
| 12 | Steps 5 to 7: times per object, versions, one view per reader |
| 5 | Step 8: newest only |
| 5 | A change from Go deeper, or threads |

Write Broker.publish, Subscriber.offer, Broker.deliver and SceneGraph.update in full. If time runs short, speak the rest, but trace Dash's queue through the camera burst and Planner's two reads.

What each level should show:

{{levels}}

## Recap {#recap}

1. radar 1: the Broker walks the subscribers, and each has its own queue.
2. The camera burst: a full queue drops its own oldest, counted.
3. radar 3 after 4: one mark per topic, checked before any queue.
4. The short slice: the highest level goes first; a tie goes to who subscribed first.
5. truck 45 at 110: a time per object, strictly newer wins.
6. Planner's two reads: a new version per update, never edited.
7. Planner's second open: one view per reader until it closes.
8. The radar burst: a newest-only queue keeps one reading per topic.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Readings too old to use, and restarted sensors {#old-readings}

"A reading older than 100 milliseconds is useless and should never be delivered. Where does that go?"

{{figure: twist-old-readings}}

The API changes. A Message gains the time it was made, and poll and deliver take now as an argument, never from a clock. Look at the last strip: the check is made as a reading leaves its queue, since it ages while it waits. A skipped one counts as dropped.

A sensor that restarts its count at 1 is refused for ever. Send a boot count with each number, and compare the pair: a higher boot count wins.

### Room that only urgent readings may use {#safety-lane}

"Safety subscribers need a queue size of their own, and a burst on one topic must never push their other readings out. How?"

A level orders service and protects no room. Brake doesn't hear the camera, so a camera burst can't push its readings out; a radar burst can push out lidar, and the reverse.

{{figure: twist-safety-lane}}

Look at the first strip: the radar readings push lidar 6 out. Subscriber already keeps its own capacity field, so subscribe can take one per subscriber. Or a subscriber keeps a queue per topic, and a radar burst can't push out lidar. The stale check, the fan-out and deliver stay.

### When the urgent one is never empty {#starvation}

We ran ten ticks on the reference, each one radar and one camera reading, then deliver 1. Brake is at 10, Planner at 5, Dash at 0.

{{figure: ten-ticks}}

Look at the last row: Dash was served 0 times and dropped 7. With deliver 2, Brake and Planner take every slot, Planner 10 times, and Dash still gets none. Two fixes: raise a waiting subscriber's level the longer it waits, called aging, or give each level a share of the budget. Each mostly changes deliver; aging also needs a wait count on Subscriber.

### Two sensors updating the scene at once {#scene-writers}

"Radar and lidar now update the scene from two threads at the same time. What goes wrong?"

{{figure: twist-scene-writers}}

We ran the reference's own pieces in that order. Both writers copy version 5. The radar one swaps in truck 34, then the lidar one swaps in bike 9. Both built a version 6 from version 5, so the second swap erases the first. The scene is version 6, with truck 36 and bike 9: truck 34 is lost.

Copy and swap must be one step. Here is update with a lock that only writers take, as code to read; in Python `self.writers` is a `threading.Lock()` made in the constructor. A swap that checks the current version first and retries also works.

```java
private volatile Snapshot current = new Snapshot(0, new TreeMap<>(), new TreeMap<>());
private final Object writers = new Object();

boolean update(String objectId, long value, long ts) {
    if (objectId.isEmpty() || value < 0 || ts < 0) return false;
    synchronized (writers) {
        Long held = current.stamps.get(objectId);
        if (held != null && ts <= held) return false;
        current = current.withObject(objectId, value, ts);
        return true;
    }
}
```

```python
def update(self, object_id, value, ts):
    if not object_id or value < 0 or ts < 0:
        return False
    with self.writers:
        held = self.current.stamps.get(object_id)
        if held is not None and ts <= held:
            return False
        self.current = self.current.with_object(object_id, value, ts)
        return True
```

In Java, volatile, a mark that makes a field's every write seen by all threads, keeps current fresh; the reference's plain field doesn't promise that. A reader of a held version needs no lock, since it never changes. But open and close change one shared map, so it needs a ConcurrentHashMap, or the same lock.

### Every object within 50 metres, and bigger scenes {#region-queries}

"Planners want every object within 50 metres, not one object by id. How would you add that?"

{{figure: twist-region-queries}}

Objects gain a position. A version never changes, so a grid of cells built for it never goes stale. Build it with the version, or on its first range question. Look at the last strip: the question reads only the cells near the car.

A large scene can't copy every map on every update. A tree of small maps that share their unchanged parts copies only one path from the top.

### The bus with real threads, and how to test it {#threads}

The reference has no lock. Each claim so far holds one call at a time: a refused publish changes nothing, each listener gets the reading, a reader sees one version.

{{figure: threads-at-once}}

Look at the first three messages. Subscribing a new name while publish walks the subscribers raises RuntimeError in Python, dictionary changed size during iteration; a new topic on a known name doesn't. The fix: a lock per queue, taken inside offer and take, and one around the subscriber map and the marks.

To test it, check after every call that readings reached equals readings handed out plus waiting plus dropped. In the story, publish reached 41 queues: 23 in steps 1 to 4, 14 in step 8 and 4 in the final design. 7 were dropped, 2 by Dash and 5 by Planner. The other 34 were handed out by poll or deliver, and none waits: 41 = 34 + 0 + 7. Then run many threads publishing and polling at once, and check the same sum at the end.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a file for each of the six classes.

{{timeplan}}

Build routing, the limit and the stale check first, then deliver, then the scene, then newest only. Reviewers ask who owns a queue, where the stale check sits, and why a version is never edited.

### In an implementation round {#stage-by-stage}

An implementation round builds the code a stage at a time, with tests at each stage. Routing is steps 1 to 3, urgency step 4, the scene steps 5 to 7, and newest only step 8.

The tests that catch people: a number that moves with nobody listening, a capacity of 0, and readings still queued after unsubscribe. Also ties, equal times, a second open, and newest only turned on over a full queue.
