## The question {#question}

A company keeps its customers' data in shards, which are slices of the data. Each shard lives on one storage node. Shard 7 is on a node called Fir, and Fir has stopped answering.

Two controllers, Kit and Lou, are programs that watch the nodes. Kit wants to move shard 7 to Oak, and Lou wants to move it to Elm. If some services hear Oak and others hear Elm, both nodes take customers' writes, and each has only some of them.

Design the service that Kit and Lou ask. It runs on five machines, M1 to M5, and it must give everyone one answer.

{{figure: question}}

Here's one problem to keep in mind. The service tells Kit "shard 7 is on Oak". A second later, two of its five machines stop, and nobody could have said which two. Then Lou asks, and must hear Oak.

How many of the five must have saved Oak before Kit was told? Step 2 answers it.

{{figure: last-seconds}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| If the machines can't agree, do we wait or make a best guess? | Wait. A wrong answer is worse than no answer. |
| How many machines may fail at once? | Two. One may be down for repairs when another breaks. Nor may losing a whole zone stop us. |
| Can a machine lie, or only fail? | Only fail. It may crash, run slowly or be cut off. What it saved on disk is there when it restarts. |
| What is stored? | Small records, such as which node holds a shard. |
| May a lookup, a question about where a shard is, return an answer that has since been replaced? | Not unless the caller says that an older answer is fine. |
| One region, or many? | One region with three zones, which are buildings close to each other. |

So the service must:

- put decisions in one order that every machine agrees on;
- never accept two different answers, even while the network is split;
- keep every decision it reported as final, whichever two machines fail;
- answer a lookup with the latest decision;
- bring back a machine that fell behind, and replace one for good, without stopping.

After losing any machine, it should decide again within about 5 seconds.

Not now: machines that lie or are taken over, one group stretched across far-away regions, and the customers' own data.

## The numbers that matter {#numbers}

This service is right because of how it counts machines, so few numbers matter. Three decide something.

- {{failures}} may fail at once. That decides how many machines we run.
- {{lookup_rate}} arrive at peak. That decides how lookups are answered.
- {{change_rate}} arrive on average. That's few enough for one machine to put in order. But they pile up, so we can't keep them all.

{{all-numbers}}

## Step 1: Put both requests in one order {#one-machine}

Kit and Lou ask in the same second. Both moves can't happen, and every service must hear the same result.

> Think first: Kit wants shard 7 on Oak, and Lou wants it on Elm. What's the simplest way to give everyone one answer?

Start with one machine, and bring in the others in step 2. M1 takes every request. It writes each one at the end of a list, and gives it the next position. That list is the **log**: a new request always goes at the end, and nothing already in it moves.

M1 carries out the requests, in the log's order, on a table of where each shard is. Each request says what must still be true:

```json
{ "if":   { "shard": 7, "node": "Fir" },
  "then": { "shard": 7, "node": "Oak" } }
```

{{figure: two-requests}}

In {{fig:two-requests}}, Kit's request gets position 6. Shard 7 is on Fir, so it moves to Oak. Lou's gets position 7. It also says "if shard 7 is on Fir", which is no longer true. So nothing changes, and Lou is told "Oak".

The first request in the log wins. Clocks don't matter. A table alone, where the last write wins, would tell Kit "Oak" and then put Elm over it.

M1 saves each request to disk before it answers. After a restart, it rebuilds the table by reading the log from the start. The same requests in the same order always give the same table.

The cost is that every request waits for one machine and its disk. If M1 stops, nobody can decide anything. If its disk dies, every decision is lost.

## Step 2: Keep a decision when machines die {#majority}

M1 tells Kit "Oak", and then its disk dies. The only copy of position 6 dies with it. This is the problem from the start.

> Think first: Any two of the five may die right after we tell Kit "Oak". How many must have saved it first, and why that many?

Run {{machines}}, each with its own copy of the log. M1 still picks the order, and the machine that does is called the **leader**. It sends each new entry to the other four, the **followers**. When may it answer Kit?

| M1 answers once the entry is on | Verdict |
|---|---|
| M1 alone, and copies it a moment later | Breaks: M1 can die in that moment, after Kit was told |
| All five | Breaks: nothing is lost, but one stopped machine stops every decision |
| Two of the five | Breaks: those two may be the two that die |
| Three of the five | Our pick |

Why is three enough? Pick any three of the five, then pick three again. Three and three is six, and there are only five machines. So the two picks share at least one.

{{figure: two-picks}}

In {{fig:two-picks}}, the first pick is the three that saved Kit's move. The second is the three still running after two have died. Whichever three those are, one of them has the move. Every other rule in this design rests on this one fact.

Three of five is a majority. A group big enough to decide is a **quorum**.

An entry that the leader has just added is **committed** once {{quorum}} of the {{machines}} have it on disk, the leader included. That means it's final. Entries left by an earlier leader need more care, and step 8 covers them.

{{figure: third-save}}

Kit waits only for the two fastest followers. The leader also tells the followers how far is committed. Each one carries out those entries, in order, on its own table.

To lose {{failures}} and still have a majority, we need one more machine than twice that: {{machines}}. A sixth adds nothing: four of six must save, so six also survive only two failures. Two zones get two machines each and the third gets one, so losing a zone leaves at least three.

One leader is enough for the changes. We get {{change_rate}}, and we assume one leader can get about {{save_rate}} saved, because many entries share one disk write.

The cost is that each decision waits for a disk in another machine. And with three machines down, the service stops deciding.

The move survives M1. But M1 picked the order. Who does that now?

## Step 3: Choose a new leader when M1 dies {#vote}

M1 stops. M2 and M5 hear nothing from it, and each thinks it should lead. Two leaders would put two different requests at position 7.

> Think first: M1 has gone quiet, and M2 and M5 both want to lead. How do the machines make sure that only one does?

"The living machine with the lowest number leads" sounds simple. But when the network splits, each side sees different machines alive, and each side has a lowest.

So leading takes a majority too. A machine that wants to lead starts an election with a number one higher than the last it knew. That number is the **term**. It votes for itself, and asks the others.

A machine gives one vote in a term, to the first that asks. It saves the term and its vote on disk before it replies. {{quorum}} votes win.

{{figure: ballots}}

In {{fig:ballots}}, M1 led term 1, and M2 and M5 both stand in term 2. M2's requests arrive first, so M3 and M4 vote for M2. That's three votes with its own, and M2 leads. M5 has one, hears from the new leader, and follows it.

Could a term have two winners? They'd need two groups of three voters. Those groups would share a machine, and that machine would have voted twice. So each term has one leader at most.

It must be three of all {{machines}}, not three of those still alive. No machine can know which ones are alive. Two that were cut off together would think they were the whole group.

The cost is one more thing to save. A machine that forgot its vote in a restart could vote twice.

M2 won because its requests arrived first. What if the votes are shared out evenly?

## Step 4: Stop two candidates from tying {#timeout}

M1 dies, and M2 and M4 stand at the same moment. M3 votes for M2, and M5 votes for M4. Each has two votes, and nobody has three.

> Think first: M2 and M4 stood at the same moment and got two votes each. How do we stop that from happening again and again?

{{figure: even-votes}}

If both try again at the same moment, they can tie again. So make the machines wait for different times.

The leader sends each follower a short message every {{heartbeat_ms}}, even when there's nothing new. That's a **heartbeat**. Each follower waits for a random time between {{wait_min_s}} and {{wait_max_s}} after the last one. This wait is its **election timeout**. The first follower to run out stands.

{{figure: four-waits}}

In {{fig:four-waits}}, M2 drew the shortest wait and stands at 1.2 seconds. The others are still waiting, so they vote for M2, and its heartbeats start their waits again. After a tie, each candidate draws a new random wait.

Inside one region, a vote takes a few hundredths of a second, so it's usually over before the next wait ends.

The shortest wait is ten heartbeats long, so a few late ones don't start an election. If the first try is a tie, two waits take at most {{two_waits_s}}. The vote adds little, so that's inside our 5 seconds. Only a third wait could take us past it, and that needs two ties in a row.

The cost is that for a second or two after a leader dies, nothing is decided. A shorter wait would notice sooner, but then one slow disk could start an election nobody needs. A wrong guess costs only time: no answer depends on these waits being right.

But the first to run out may have missed Kit's move.

## Step 5: Never elect a leader that missed a decision {#up-to-date}

Kit's move is saved on M1, M2 and M3, and Kit was told "Oak". Then M1 dies. This time, M5 drew the shortest wait, and M5 never got position 6. If M5 leads, it will give position 6 to Lou.

> Think first: M5 missed Kit's move, and its wait ends first. What should M2 and M3 say when it asks for their votes?

No. A voter compares logs before it votes, and refuses a candidate that is behind it.

The candidate sends the term and position of its last entry, and the voter compares those with its own. The later term is ahead. If the terms are the same, the higher position is ahead. A log at least as far along as the voter's is **up-to-date**, and only its owner gets the vote.

{{figure: who-votes}}

In {{fig:who-votes}}, all the entries are from term 1, so only the positions differ. M4 is no further than M5, and votes for it. M2 and M3 have position 6, and refuse. M5 has two votes, so it can't lead. Soon M2 or M3 stands, and can win.

The shared machine is at work again. A committed entry is on three machines, and a candidate needs three votes. So it must ask at least one machine that has the entry.

Why not let the longest log win? M1 could die with many entries that it never sent. It would come back with the longest log, and yet lack a decision made since.

Could a candidate lack the move, and still end on an entry with a later term? No. That entry came from a later leader, and that leader won by these same rules, so it had the move. Its followers get the move too: step 7 lets nobody take an entry without the ones before it.

The cost is that a machine that's behind may stand and lose, and the group waits for one more timeout.

So far, M1 was dead. What if it was only cut off, and still thinks it leads?

## Step 6: Shut out a leader that was only cut off {#old-leader}

Go back to the moment before Kit asked. This time the network splits, with M1, M5 and Lou on one side. On the other side, with Kit, M2, M3 and M4 elect M2 in term 2. M1 is healthy, and still thinks it leads.

> Think first: M1 is cut off from most of the group, but Lou can still reach it. What stops M1 from giving Lou an answer?

At first, counting saves is enough. Lou asks M1 for Elm. M1 puts Elm at position 6, but can only save it on itself and M5. That's two, so Lou gets no answer.

Meanwhile, Kit asks M2 for Oak. M2 saves Oak at position 6 on M2, M3 and M4, and Kit is told yes.

{{figure: two-sides}}

Now the network heals, and M1's old message about Elm reaches M3. If M3 took it, Elm would have three saves too, and position 6 two answers. Two leaders deciding at once is called **split brain**.

So every message carries its sender's term. Each machine keeps the highest term it has seen, and refuses a lower one. In {{fig:two-sides}}, M3 has voted in term 2, so it refuses M1's message from term 1.

The refusal says the new term. A leader that hears of a higher term stops leading, and follows.

A vote is therefore also a promise: M3 will take nothing more from an earlier term. So M1 can't get a third save. Any three machines include one that voted for M2.

M1 could also stop itself once it notices. But a message it sent before that can still arrive.

The cost falls on the smaller side of a split. It decides nothing until the network heals, and Lou waits.

M1 follows M2 now. But M1 and M5 still hold Elm at position 6.

## Step 7: Make every log match the leader's {#repair}

At position 6, M1 and M5 hold Elm from term 1. M2, M3 and M4 hold Oak from term 2. If M1 only adds what comes next, its log stays wrong for ever, and so does its table.

> Think first: M1 comes back with "Elm" at position 6, and the leader has "Oak" there. How do they notice, and whose entry goes?

The leader's log is the one that counts. With each new entry, and with each heartbeat, the leader sends the position and term of the entry just before. A follower that doesn't hold that same entry says no. This is the **consistency check**.

After a no, the leader goes back one entry and tries again. Once the two logs agree, the follower drops what differs after that point, and takes the leader's entries. A leader never drops an entry of its own.

{{figure: step-back}}

In {{fig:step-back}}:

1. M2's next heartbeat says "after position 6 of term 2".
2. M1's position 6 is from term 1, so it says no.
3. M2 goes back: "after position 5 of term 1, here is position 6: Oak".
4. M1 has that position 5. It drops Elm and takes Oak.

M1 breaks no promise by dropping Elm, since Lou was never told yes.

One matching entry is enough to know that everything before it matches too. Each entry was checked against the one before it on the way in.

The cost is that a follower far behind needs many tries. So its "no" also says which term it has there, and where that term starts in its log. The leader then goes back past the whole term in one try.

Lou got no answer, and Elm was dropped. Could an entry with no answer also survive?

## Step 8: Finish what the old leader left {#settle}

Run M1's death again, but earlier. M1 puts Kit's move at position 6, saves it on itself and M2, and dies. Kit hears nothing.

M2 now leads term 2, and holds the move. Was it committed? M1 could have reached M3 as well, and told Kit yes. M2 can't know.

> Think first: M2 leads, and holds a move that M1 may or may not have confirmed to Kit. Should M2 keep it or drop it?

| M2 could | Verdict |
|---|---|
| Drop the move, since it can't prove it was committed | Breaks: M1 may have told Kit yes before it died |
| Count the move's copies, and call it committed at three | Breaks in a longer run, traced in Go deeper: a machine that led a later term, and saved one entry only on itself, can still win and overwrite it |
| Keep it, and commit it behind a blank entry of its own term | Our pick |

So M2 keeps every entry it holds. Before anything else, it adds one blank entry of its own term, and sends both on. This is the **no-op entry**: it changes nothing in the table. Once it's on three machines, it's committed, and so is everything before it.

{{figure: half-done}}

In {{fig:half-done}}, M4 is down for repairs. M3 and M5 take positions 6 and 7 from M2, and that makes three. Now shard 7 is on Oak.

So a leader counts copies only for entries of its own term. Older entries are committed along with them. Go deeper shows why.

Kit got no answer, so Kit asks again. That's safe, because the request says "if shard 7 is on Fir". The first one took effect, so the second changes nothing, and Kit is told "Oak". If M1 had died before it reached M2, the move would be gone, and Kit's second request would make it.

M2 should have added one in step 6 too. We left it out there, to show one new thing at a time. It would have taken position 6, and Oak position 7. From now on, a new leader always starts with one.

The cost is one round of saves before a new leader can answer anyone.

Changes are now safe through every failure we listed. Lookups aren't, yet.

## Step 9: Never answer a lookup from an old table {#reads}

The network splits again, with M1 leading and only M5 on its side. The others elect M2, and move shard 7 to Oak. Lou asks M1 where shard 7 is. M1's own table says Fir, and M1 thinks it leads.

> Think first: Lou asks M1 where shard 7 is. M1 thinks it leads, and its table says Fir. What must M1 do before it answers?

It can't trust its own table alone.

| Option | Verdict |
|---|---|
| Any machine answers from its own table | Breaks: it may be behind or cut off, and can't tell |
| Put each lookup in the log, like a change | Breaks: {{lookup_rate}}, against the {{save_rate}} one leader can get saved |
| The leader answers with no question for a fixed time after it last heard from a majority | Works at a cost: the others must wait out the same time before they elect anyone, so it's safe only while all clocks run at nearly the same speed |
| The leader asks a majority once, for all waiting lookups | Our pick |

Before it answers, the leader asks the others "am I still your leader?" It needs {{quorum}} yeses, its own included.

{{figure: old-table}}

In {{fig:old-table}}, M1 gets two, so it gives Lou no answer. Lou tries another machine, which points to M2.

Why do three yeses settle it? Say a new leader had been elected before the question. Any three machines include one that voted for it, and that one says no. So with three yeses, no other leader had committed anything when the lookup came in.

The leader also notes how far the log was committed when the lookup came, and answers once its table has reached that point. A new leader first waits for its blank entry to be committed. Until then, some entries it holds may be committed without its knowing, and its table would be behind.

A lookup that always sees every decision made before it was asked is a **linearizable read**. One question covers every lookup waiting at that moment, so asking is cheap. The leader still answers them all. We assume it can take about {{leader_reads}} from memory, so ours fit with room to spare. Past that, Go deeper has cheaper lookups, and many groups.

The cost is that each lookup waits for one trip to the other machines. A caller that can take an older answer says so, and may ask any machine.

One thing still grows without end: every machine keeps every entry since the first day.

## Step 10: Cut the log, and still catch machines up {#snapshot}

M4 was away for a week. It would have to take {{log_week_bytes}} of log, to rebuild a table of {{table_bytes}}.

> Think first: M4 was away for a week. What's the least the leader can send to bring it up to date?

{{figure: log-against-table}}

Most of that log is about records that have changed again since. But we can't just delete entries older than a day. A shard that last moved a month ago would vanish from the table after a restart.

So each machine now and then writes its whole table to disk, with the position and term of the last entry in it. That's a **snapshot**. Only committed entries go in. A machine that restarts loads its snapshot, and reads the rest of the log.

After a snapshot, a machine deletes old log, but keeps a tail: the last {{table_bytes}} of entries. Our changes take about {{tail_minutes}} to fill that much, so a follower that was away for less finds everything it missed there.

One that was away longer needs entries the leader has deleted. The leader sends it the snapshot, then the entries after it. The snapshot's position and term let the check from step 7 carry on from there.

{{figure: table-then-tail}}

In {{fig:table-then-tail}}, M2 leads. Its snapshot goes up to position 9, and its log still holds 8, 9 and 10. M5 was away for a moment and stopped at 7, so it takes those three.

M4 stopped at 5, and M2 no longer has 6. So M4 takes the snapshot, then 10. It never sees 6 to 9, and its table comes out the same.

We take a snapshot each time the log since the last one has grown as big as the table. Sooner would write the whole table again for a few changes. Later would keep more log. This way the disk never holds more than a few times the table.

The cost is a burst of work. A whole table written in one go would hold up the heartbeats, and start an election. So it goes in small pieces, beside them.

But changes keep landing meanwhile, and pieces from different moments don't make one table. So the machine first freezes a view of the table at one position. A change after that goes to a new copy of its record, and the frozen view stays as it was. This is called copy-on-write.

M4 and M5 are back. But M5 is old, and we want to retire it for good.

## Step 11: Swap a machine, one change at a time {#membership}

A new machine, M6, is to take M5's place. Say we change the list of members in a file on each machine. For a while, M1, M2 and M6 have the new list, while M3, M4 and M5 still have the old one.

> Think first: M6 is to replace M5. What goes wrong if each machine simply gets the new list when we reach it?

Each list has five members, so each needs three. M1, M2 and M6 can elect one leader, while M3, M4 and M5 elect another. For the first time, two majorities share no machine, as the first stage of {{fig:two-lists}} shows.

{{figure: two-lists}}

We can't switch every machine at the same moment, and stopping all five would make the whole company wait. So keep the overlap that every rule rests on. Add one machine, or remove one, never both at once.

The last stage shows why adding one is safe. The old five need three, and the new six need four. Three and four is seven, and there are only six machines, so they still share one. Removing one works out the same way.

The member list is itself an entry in the log, and each machine goes by the newest list in its log. Since step 10 deletes old log, a snapshot also carries the newest list up to its position. Without it, a machine that restarts wouldn't know who is in the group.

Two rules keep changes apart. The next change starts only when the last one is committed. And a new leader changes nothing until its blank entry is committed.

The swap takes four steps.

1. M6 joins as a **learner**: it copies the snapshot and the log, but has no vote.
2. Once it has caught up, the leader adds an entry: "the group is M1 to M6". Four of the six save it.
3. The leader adds another: "the group is M1, M2, M3, M4 and M6". Three of those five save it.
4. M5 is switched off.

M6 goes in the zone that has one machine. Then the six are two to a zone, and losing a zone still leaves the four we need.

If M5 is the leader, it hands over before line 3: it brings one follower fully up to date, and tells it to stand at once.

If M5 is dead already, remove it first, then add M6. Otherwise, if M6 turns out broken too, the group is six with two of them down, and one more failure stops it.

The cost is two changes for one swap, and a short time when four must save each decision. Somebody also has to ask for it. Our service never removes a quiet machine by itself, because quiet isn't dead.

## The final design {#final}

Here's the whole system. Any of the five machines can lead. The log, the table and the snapshot are drawn once, but every machine keeps its own. The new machine is there only during a swap.

{{figure: map}}

Three flows run through it. The first is Kit's move.

{{figure: flow-move}}

The second is a change of leader.

{{figure: flow-leader}}

The third is a lookup.

{{figure: flow-lookup}}

Here's what each machine keeps, and what it can lose in a restart.

{{figure: stores}}

## In the interview {#interview}

Spend your time on what happens to one entry when a leader dies at a bad moment. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: wait or guess, how many failures, can machines lie |
| 8 | Steps 1 and 2: one log, saved on three of five |
| 14 | Steps 3 to 6: votes, waits, who may lead, and an old leader |
| 10 | Steps 7 to 9: repair, what an old leader left, lookups |
| 8 | Steps 10 and 11: snapshots, and swapping a machine |

Draw five machines, and follow one entry. For each rule, name the machine that the two majorities share.

Expect one of these pushes. Go deeper answers each.

- An entry is on three machines. Is it always safe?
- A request arrives twice. What happens?
- A machine that was cut off comes back. Does it disturb a healthy leader?
- The answer is Oak, but Fir wakes up and takes writes. Now what?

What each level should show:

{{levels}}

## Recap {#recap}

1. Two requests at once: one log.
2. Machines that die: save on three of five.
3. A dead leader: one vote each in a term.
4. A tie: random waits.
5. A candidate that's behind: voters refuse it.
6. An old leader: refuse lower terms.
7. Logs that differ: step back, then take the leader's.
8. An entry nobody can vouch for: commit a blank entry after it.
9. Old answers: ask three "do I still lead?"
10. A log that grows: save the table, and keep the tail.
11. A new machine: change the group by one.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Why three copies are sometimes not enough {#old-entries}

Step 8 said that a leader must not count copies of an older leader's entry. {{fig:replaced-entry}} shows why.

{{figure: replaced-entry}}

1. M1 leads term 1. It saves Kit's move on itself and M2, and dies.
2. M5 leads term 2, with votes from M3 and M4. It adds its blank entry at position 6, saves it only on itself, and dies.
3. M1 is back and leads term 3. It copies Kit's old move to M3. The move is now on three machines.
4. M1 dies again. M5 is back and stands in term 4. Its last entry is from term 2, which is later than term 1. So M2, M3 and M4 all vote for it. M5 then writes its own entry over Kit's move.

If M1 had told Kit yes in line 3, that promise would now be broken.

The last stage shows our rule. In term 3, M1 also saves its own blank entry on M1, M2 and M3. Their last entry is now from term 3, so all three refuse M5. Kit's move is safe, and only now would M1 tell Kit yes.

### When a request can't be repeated safely {#retries}

"Add one to this counter" has no "if" to guard it. Even Kit's request has a gap. Say it's delayed, so Kit sends it again, and that copy moves shard 7 to Oak. Later, someone moves it back to Fir. Then the first copy arrives, and moves it to Oak again.

So each caller gets an id, numbers its requests, and sends one at a time. The table keeps, for each caller, the last number it carried out and the answer it gave. The same number again gets that saved answer, and a lower one is refused. This record is part of the table, so every machine builds it from the same log, and snapshots carry it.

Records of callers that have gone away are dropped after a while, by an entry in the log. A caller that returns later gets an error, and takes a new id.

### What must be on disk, and a disk that is lost {#disk}

A machine saves three things before it replies: its term, its vote, and its log. Losing any of them breaks a promise. The table can be worked out again, so it may live in memory.

"Saved" means on the disk itself, not in memory on its way there. That wait is slow. So the entries that arrive during one disk write are saved together in the next.

What if a machine comes back with an empty or damaged disk? It has forgotten its votes and its entries. If it had held Kit's move, it could now vote for a candidate without it. So it comes back as a new member, under a new name, and the old one is removed.

### A machine that keeps calling elections {#rejoin}

M5 is cut off, alone. It hears no leader, so it stands again and again, and each time its term goes up by one. When the network heals, that high term makes a healthy leader step down, for an election nobody needed.

{{figure: climbing-number}}

The fix is a **pre-vote**. Before it raises its term, a machine asks the others whether it could win. A machine says no if it has heard from a leader in the last {{wait_min_s}}, or if the asker's log is behind. Without {{quorum}} yeses, the term stays as it was. That also quiets a machine that was removed and never told.

The opposite case is worse: a leader that can't commit. If it can't reach a majority, it steps down after one election timeout, so its callers go elsewhere.

Its own disk may also hang while its heartbeats still go out. Then nobody stands, and nothing new gets saved. So a leader also steps down when one of its own saves takes longer than {{wait_max_s}}. It doesn't stand again while its disk is stuck, or it could win and hang the group once more.

### Changing several machines at once {#many-changes}

Moving a whole group to new machines one at a time takes many steps. **Joint consensus** changes them together. The leader first adds an entry that holds both lists. From then on, every election and decision needs a majority of each list. Once that entry is committed, a second one names the new list alone. It's harder to build.

Step 11 had a second rule: a new leader changes nothing until its blank entry is committed. Here's why.

The swap is halfway, and the group is M1 to M6. M1 leads, adds "remove M5", saves that only on itself, and is cut off. M2, M4 and M5 help elect M3, which is told to drop M6 instead. It needs three of its five, and M3, M4 and M5 save that.

Now M1 comes back and stands. By its own newest list, M1, M2 and M6 are enough. The two threes share nobody, as at the start of {{fig:two-lists}}. If M3's blank entry had been committed first, four of the six would hold it, so M2 or M6 would refuse M1.

What if three of the five are gone for good? Nothing can be committed any more, a new member list included. An operator can force one of the last two, the one whose log is further along, to start a new group. It may lack decisions that were reported as final, so everyone must check where their shards really are.

### Answering more lookups {#cheap-reads}

A **lease** removes the question. Followers promise not to elect anyone else for a set time after each heartbeat they answer. Within that time, the leader answers lookups at once. It stops a little early, since clocks run at slightly different speeds. If the leader's clock runs far too slowly, a lookup can be out of date.

A follower that restarts has forgotten what it promised, so it waits one full lease before it votes.

A follower can answer too. It asks the leader how far is committed, and the leader checks that it still leads. The follower waits until its own table has reached that point, and answers.

Callers can also keep a copy, and be told of changes. Each change carries its position in the log, so a late message never replaces a newer answer. The copy can still be a moment old.

### When Fir wakes up {#old-owner}

Our service says Oak. But Fir was only cut off, and still takes customers' writes. One agreed answer doesn't stop a machine that hasn't heard it.

So Fir holds shard 7 under a lease that it must renew with our service. If it can't, it stops taking writes by itself.

But Fir may be cut off from Kit, and not from us. Then it could renew for ever. So Kit first asks for an entry in the log: "no more renewals for Fir". Then Kit waits until the last lease has run out, and moves the shard.

A new leader can't tell when Fir last renewed, so it counts a full lease from its own start. And a leader renews a lease only after it checks that it still leads, as for a lookup.

That relies on Fir's clock, and on Fir not pausing halfway through a write. A second guard covers both.

Each move has a position in the log, and a later move has a higher one. Fir and Oak send that position with every write to the disks behind them. The disks refuse a position lower than the highest they have seen. Oak shows them its position before it takes its first customer, so a late write from Fir can't slip in ahead.

A number used like this is a **fencing token**.

### Other ways {#other-ways}

**Three or seven machines.** Three survive one failure, and wait for one other machine. Seven survive three, and wait for three others.

**More changes than one leader can save.** Run many groups, each with its own leader and its own part of the shards. What you lose is one order across groups.

**The names.** This design follows Raft. Paxos came earlier, and rests on the same overlap of majorities. Zab, used inside ZooKeeper, also has one leader and numbered terms. Running one log on every machine to get one table is called state machine replication.

**Why no promise about time?** A slow machine looks just like a dead one. It's been proved that no fixed set of rules can then be always right and also sure to decide. Ours gives up time: with bad luck, elections could fail for a while. It never gives up being right.
