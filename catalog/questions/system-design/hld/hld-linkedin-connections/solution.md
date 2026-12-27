## The question {#question}

Maya and Omar meet at a conference. She finds him on a professional network and taps Connect. He accepts, and each now shows up in the other's list.

From then on, every search page tells her how far away each person is. Omar is 1st, the people he knows are 2nd, and the people they know are 3rd. Design the service behind those requests, lists and badges.

{{figure: question}}

Keep one problem in mind. Maya's request is waiting for Omar when she changes her mind. She taps Withdraw in the same second that he taps Accept, as {{fig:same-second}} shows. What should each of them see? Step 3 answers that.

{{figure: same-second@taps}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Must both people agree to connect? | Yes. One asks, the other accepts or declines. Until then, the one who asked can withdraw. |
| When Omar accepts, how soon must both see it? | On each other's profile, at once. In their lists, within a few seconds. Never on one side for good. |
| How far do we count degrees? | 1st, 2nd and 3rd. Anyone further gets no badge. |
| If two other people connect or part, how soon must my badges follow? | Within the hour. My own changes should show within seconds. |
| What does a block do? | It ends any request or connection between the two, and stops new ones, from the moment it's confirmed. |
| What limits are there? | {{weekly_limit}} sent in any seven days, and {{connection_cap}} for one member. |

So there are three jobs: requests that move from one state to the next, a list for each member, and the degree between the viewer and everyone on a page.

We're not building "people you may know", following without connecting, messages, or search itself. Search finds the ten people for a page, and we give each one a badge.

## The numbers that matter {#numbers}

There are {{members}}, with {{per_member}} each. Three numbers decide the design.

- At peak, we get {{changes_peak}}. One change writes one row, and one database takes about {{db_writes}}. So the hard part of a change is getting it right, not getting it done fast.
- Every connection, stored once, takes {{pair_bytes}}. That's too much for one database, so we split the rows over machines in step 6.
- Search and profiles show {{pages_rate}}, and each search page needs ten degrees. Steps 9 and 10 are about making that affordable.

{{all-numbers}}

## Step 1: Send a request, and answer it {#one-table}

Maya asks Omar to connect. He can accept or decline. Until he does, she can withdraw.

> Think first: What's the least we must store so that Maya can ask Omar, and he can accept?

One table, with a row for each request: who sent it, who it's for, and its state. The apps talk to our servers, and the servers change the table.

{{figure: request-states}}

{{fig:request-states}} shows the states. A request starts as pending. Omar's answer makes it accepted or declined, and Maya's change of mind makes it withdrawn. Once they're connected, either of them can remove the other, which puts the row back to none.

Each move belongs to one person. Only Omar can accept, and only Maya can withdraw. A list of states like this, with who may move it where, is a **state machine**.

An accepted row *is* the connection. There's no second record of it, so it can't show on one side only. Omar's connections are the accepted rows with his name in either column.

```sql
-- Omar's connections
SELECT * FROM requests
WHERE state = 'accepted' AND (from_member = 'Omar' OR to_member = 'Omar');
```

The cost is that every list looks in two columns. So the table needs an index on each: a sorted copy of a column, which finds its rows fast.

This works while people take turns. Maya and Omar won't.

## Step 2: Both ask at the same moment {#one-pair}

At the conference, both open the other's profile and tap Connect. Now there are two pending rows. Omar accepts Maya's. His own request still sits on Maya's screen, though they're now connected.

> Think first: Maya and Omar tap Connect on each other in the same second. How do we end up with one request, not two?

We could look for a request the other way before adding one. But both servers look at the same moment, neither finds one, and both add theirs.

So give the pair one row, not each request. Every member has an id. Maya is member 17 and Omar is member 42. Always write the smaller id first, and make the two columns the table's **unique key**: the database refuses a second row with the same two values.

```sql
CREATE TABLE pairs (
  low_id   BIGINT,   -- the smaller id: 17, Maya
  high_id  BIGINT,   -- the larger id: 42, Omar
  asked_by BIGINT,   -- who sent the request
  state    TEXT,
  PRIMARY KEY (low_id, high_id)
);
```

Maya asking Omar and Omar asking Maya now lead to the same row. The database lets one new row in and refuses the other.

{{figure: crossed}}

Say Maya's gets in, as in {{fig:crossed}}. Omar's is refused, and his server finds her pending request. He has just said he wants to connect too, so his tap counts as his accept.

Later, the row may say withdrawn, declined or none. Asking again is then an update of the same row, made only if nothing is pending or accepted there.

The cost is history. The row holds only the pair's state now. If anyone needs to know who asked whom last year, that's a separate record.

One row now settles who asked. Next, both people try to change it at once.

## Step 3: Withdraw and accept in the same second {#two-taps}

This is the problem from the start. Maya's request is pending. She taps Withdraw as Omar taps Accept, and two servers pick up the two taps.

> Think first: Maya withdraws as Omar accepts. Each server has read "pending". How do we make sure only one of them succeeds?

Each server decides its move is allowed, and each writes.

{{figure: same-second@both-told-yes}}

In {{fig:same-second}}, Omar is told they're connected, and Maya is told it's withdrawn. The row holds whichever write came last. One of them was told something false.

The state can change between a read and a write. So leave no gap. Check and change in one statement:

```sql
UPDATE pairs SET state = 'accepted'
WHERE low_id = 17 AND high_id = 42
  AND state = 'pending' AND asked_by = 17;
```

A database runs two updates of the same row one after the other. The first finds "pending" and changes the row. The second finds no pending row, so it changes nothing. This is a **compare-and-set**: change a value only if it's still what you expect.

{{figure: same-second@one-wins}}

The database tells each server how many rows it changed. A server that changed none reads the row again, and tells its person what's true now. Here, Maya sees "You're already connected", with a button to remove him. Had she won, Omar would see "Maya withdrew this request".

| Option | Verdict |
|---|---|
| Read the state, then write the new one | Breaks: the state can change in between |
| Lock the row, read it, then write it | Works at a cost: also right, but the row stays locked while the server and the database talk, or until a timeout if the server dies |
| One update that only works on a pending row | Our pick |

Going by the time on each tap wouldn't help. Two phones' clocks disagree, and the first person may already have been told it worked.

The cost is that one of them doesn't get what they tapped, and the app needs words for that.

The update asks whether the row is pending now. It doesn't ask whether it's the same request Omar saw.

## Step 4: Refuse an accept that comes too late {#old-accept}

Omar accepts from a train. His accept goes through, but the reply is lost in a tunnel, so his phone will send it again. Before it does, Maya removes him, changes her mind, and asks again.

> Think first: Omar's phone sends the same accept twice, and Maya has removed him and asked again in between. How do we tell the old accept from a new one?

The second accept finds a pending row, so step 3's update lets it through. They're connected, by a request Omar never saw.

Number the row's changes. Every change adds one, and the app always gets the number along with the state. When Omar taps Accept, his app sends back the number it was showing.

```sql
UPDATE pairs SET state = 'accepted', number = number + 1
WHERE low_id = 17 AND high_id = 42
  AND state = 'pending' AND asked_by = 17
  AND number = 1;   -- the request Omar saw
```

{{figure: tunnel}}

In {{fig:tunnel}}, his accept says 1 and the row says 4. Nothing changes, and his app shows Maya's new request. He can still accept it, with one more tap.

An ordinary double send is safe too. The second copy changes nothing. The server reads "accepted", and answers "You're connected", just as it did the first time. An action like this, safe to do twice, is **idempotent**.

Every move but a block now carries the number. That includes Connect, or an old copy of one could ask again after Maya withdrew.

So look again at the two requests that crossed. Both apps showed number 0, for no request. Maya's got in, and the row went to 1, while Omar's Connect still says 0. The one change since is Maya's own request, so his Connect should count.

A Connect counts as an accept when two things hold. The row is pending from the other person, and it's exactly one change past the number the app showed. If anything else has happened, we refuse it and show the row as it is now.

The cost is that a withdrawn or removed pair must keep its row. A deleted row would start again at 1, and an old accept could match it. "When an old pair row can go", under Go deeper, says when it's safe.

## Step 5: Block someone, whatever else is happening {#block}

Omar blocks Maya. Any request or connection between them must end, and she can't ask again, even if her tap is already on its way.

> Think first: Omar blocks Maya while her request is on its way. Where do we keep the block so that no request can slip past it?

A separate table of blocks, checked before each request, has the gap from step 3 again. Maya's server checks the table and finds nothing. The block lands. Then her request is written, and she's blocked with a request pending.

So keep the block in the pair's own row, as two marks: "17 blocks" and "42 blocks". There are two because each person can only lift their own.

```sql
INSERT INTO pairs (low_id, high_id, high_blocks, state, number)
VALUES (17, 42, true, 'none', 1)       -- no row yet: add one
ON CONFLICT (low_id, high_id) DO UPDATE -- a row: change it
SET high_blocks = true, state = 'none', number = pairs.number + 1;
```

If the pair has a row, this sets the mark, ends the request or connection, and adds one to the row's number. If Maya and Omar never had a row, it adds one with the mark on it. A plain update would find no row and change nothing, and her request would then get in.

The app sends no number with a block, because a block wins from any state. Asking, accepting and every other such move now also needs both marks to be clear.

{{figure: block-meets-ask}}

{{fig:block-meets-ask}} shows both designs. With one row, the order doesn't matter. If Maya's request lands first, the block ends it. If the block lands first, her request finds the mark and changes nothing.

There are two costs. Even two people who never met now have a row. And lifting a block doesn't bring the connection back.

One row now settles everything about a pair. But there are far too many rows for one database.

## Step 6: Open a list from one machine {#two-lists}

The pairs take {{pair_bytes}}, and one database holds about {{db_bytes}} comfortably. So we split them over many machines, each holding some of the rows. Such a machine is called a **shard**. But now Omar's connections are spread over all of them.

> Think first: The pairs have to be split over many machines. How do we split them so that Omar's list still opens with one read?

No split of the pair rows does it. Each row belongs to two people, and it can only sit in one place.

| Option | Verdict |
|---|---|
| Split the pair rows by pair, and ask every shard for a list | Works at a cost: every list costs a read on every machine, so adding machines never lets us open more lists |
| Split the pair rows by the smaller id | The same cost: only the rows where Omar's id is the smaller are together |
| Pair rows by pair, and a list for each member | Our pick |

So keep both. The pair rows are spread by a hash of the pair, a fixed calculation on the two ids that always picks the same shard. Each row still settles its own pair, on one machine.

Beside them, keep a list for each member. It has a row for each person they have a request or a connection with. The whole list sits on one shard, chosen by the member's id.

{{figure: omars-rows}}

In {{fig:omars-rows}}, Omar's two connections sit on two shards of pair rows, and together in his list. The requests waiting for him are in that list too, so one machine answers for both.

The pair row is the truth. The lists are copies, made for reading.

A list can be long, up to {{connection_cap}}. So it's sorted by the date each person connected, and read a page at a time. The app sends back a cursor, which names the last row it has, and gets the rows after it.

The cost is that each connection is now stored three times, once as a pair and once in each list. The lists alone take {{list_bytes}}, over many shards. And one accept writes to three machines, and any of them can fail between the writes.

## Step 7: Never leave a connection on one side {#both-lists}

Omar accepts. The server updates the pair row and Omar's list, then dies before it writes Maya's. Omar sees Maya in his list. Maya never sees him in hers.

> Think first: The server dies after it has updated Omar's list and before Maya's. How does Maya's list ever get fixed?

Nobody is left who knows there's work to do. Omar won't tap again, because on his side it worked.

So the server writes only the pair's shard, and leaves a note there of what else must happen: "Maya and Omar, accepted, number 2". The note and the pair row are saved in one transaction, a group of writes that all happen or none do. A note saved like this is a **transactional outbox**.

{{figure: three-writes}}

List workers do the rest, as {{fig:three-writes}} shows. These are a few small programs that look for notes not yet done.

A worker claims a note, which keeps the others off it for {{claim_s}}. It updates both lists, and only then marks the note done. If it dies halfway, its claim runs out, and another worker does both lists again.

Doing them again is safe because of the number. A list row takes a change only if its number is higher than the one it has, so a repeat does nothing.

Notes can also arrive out of order. Say Maya removes Omar, and "removed, number 3" reaches the lists before "accepted, number 2". So a removed person's row stays in the list, marked removed, with its 3. The late 2 is lower, so it can't put Omar back.

| Option | Verdict |
|---|---|
| Write the three machines one after another | Breaks: a crash in between leaves one side, and nobody finishes |
| One transaction over all three machines (two-phase commit) | Works at a cost: every accept needs all three up, and a crash at the wrong moment leaves rows locked |
| Save a note with the pair row, and let a worker fill the lists | Our pick |

The cost is a short delay. The lists run behind the pair row, normally by less than a second, and by longer if the workers stop. So the button on a profile reads the pair row, and both people see the same one at once. Omar's app also adds Maya to the list on his screen itself.

The rows marked removed also take space. Readers skip them, and a clean-up job drops them later.

Any one change is safe now. Nothing yet stops one member from making thousands.

## Step 8: Stop a script that asks everyone {#weekly-limit}

A member may send {{weekly_limit}} in any seven days. Someone runs a script that has sent all but one of them. Now it fires hundreds at once.

> Think first: A script with one request left fires hundreds in the same second. How do we let exactly one through?

If each server counts first and then sends, they all find one left, and all of them go through. It's the gap from step 3 once more.

{{figure: places}}

So give each member a **quota**: {{weekly_limit}} places, and every request uses one for seven days. A request takes its place before it's sent. All of a member's places sit on one shard, picked by their id.

Taking a place is one transaction there. It locks the member's row, counts the places taken in the last seven days, and adds one only if there's room. In {{fig:places}}, the hundreds wait in line at that row, and one gets the last place. The seven days are counted by that database's clock, not the phone's.

Only then does the server write the pair row. The place names the pair and the number the app was showing. So if Maya's phone sends the same request twice, the second finds the place it already has. Withdrawing gives nothing back, or a script could ask and withdraw all day.

The two writes are on two machines, so three things can happen:

1. The pair row changes. The request is sent, and the place is used.
2. The pair row refuses. The server reads it, and gives the place back only if the row proves this request was never made. For example, the one change since is Omar's own request, or his block.
3. No answer comes, or the row can't prove it. The server keeps the place, because the request may be live.

So a request that was made always holds its place. The cost is the third case. Maya can lose one place that week for a request that never went out.

The cap of {{connection_cap}} works the same way. But an accept needs a place from both people, so Go deeper works it through.

Requests and connections are now safe. The other half of the question is how far apart two people are.

## Step 9: Find the degree from both ends {#both-ends}

Maya opens Lena's profile. How far apart are they? The plain way is to walk out from Maya: her connections, then theirs, then theirs again.

> Think first: Maya opens Lena's profile. How do we find out whether Lena is within three steps without walking three steps out?

Count the lists that walk reads. Maya has {{per_member}}, and each of them has as many again. So there are about {{two_steps}} two steps away, and the third step reads a list for each one.

That's {{walk_lists}} for one badge. Even reading {{reads_at_once}} at a time, it takes {{walk_time}}. A page has {{badge_budget}} for its badges.

Storing the answer for every two people is worse. Each member has up to tens of millions of people within three steps, and one new connection changes a huge number of them.

So start from both people.

{{figure: small-network@from-maya}}

1. Is Lena in Maya's list? Then she's 1st.
2. Is anyone in both lists? Then she's 2nd.
3. If not, read the lists of Maya's connections. In {{fig:small-network}}, Omar's and Tess's lists give us Ivan and Noor. If any of those people is in Lena's list, she's 3rd.

{{figure: small-network@meet}}

Ivan is in Lena's list. So Lena is 3rd: Maya, Omar, Ivan, Lena.

This finds every path of three steps. On any such path, the person just before Lena is two steps from Maya and one step from Lena. So that person is in both groups. Searching from both sides until they meet is a **bidirectional search**.

We never read the lists of the people two steps out, and those were nearly all of the work. What's left is {{ends_lists}}, in about {{ends_time}}. A new service does this, and we call its machines degree servers.

A graph database, one built to follow links, would store these lists well. But if it walks from one end, it still reads all those lists.

That's fine for one profile. But a search page has ten people on it, and pages come by the thousand.

## Step 10: Put badges on a whole page {#one-set}

Search and profiles show {{pages_rate}}. If every page reads the lists of all of Maya's connections again, that adds up to {{walk_reads}}. One machine reads about {{list_rate}}, so we'd need {{walk_machines}}.

> Think first: Maya opens page after page of search results, ten new people each time. What work is the same on every page?

The people on the page change, but Maya doesn't. So work out her side once, when she arrives, and keep it: the set of everyone two steps from her.

The set stays in one degree server's memory, and all of Maya's pages go to that server. A copy of an answer kept ready like this is a **cache**.

{{figure: page-badges}}

With the set, a badge is a few quick checks, as {{fig:page-badges}} shows. Someone in Maya's list is 1st. Someone in her set is 2nd. For anyone else, read their list, and if it has a person from her set, they're 3rd.

So a page reads Maya's list, and at most one list for each person on it. {{fig:list-reads}} puts the two designs side by side.

{{figure: list-reads}}

| Option | Verdict |
|---|---|
| Add machines, and start afresh on every page | Works at a cost: {{walk_machines}} in place of {{set_machines}}, and every page waits for hundreds of lists |
| Keep each badge once it's worked out | Breaks: Maya seldom sees the same stranger twice, so almost nothing is reused |
| Build a set for every member each night | Works at a cost: {{all_sets}} of sets, and most of those people won't visit that day |
| Keep a set for each viewer while they browse | Our pick |

A set takes about {{set_bytes}}. For everyone browsing at once, that's {{sets_total}}, spread over the degree servers. The sets are only copies. If a server dies, its viewers move to the others, which keep memory free for this and build the sets again.

The reads that are left still need {{set_machines}} at peak, and the member lists have their own work to do. So we keep copies of the lists for this, in memory. A copy holds only the ids of accepted connections, not the requests or the removed rows. It follows its list, normally by less than a second.

One machine for each part of the copies isn't enough, because its lists would be gone when it dies. So each part is on two, and we run {{list_machines}}. If one dies, the other has the same lists, and it can take all their reads at peak.

On Maya's first page, there's no set yet. Her degree server reads her connections' lists, many at a time, while the page waits. If they aren't all in after {{badge_wait}}, the page goes out without the badges that aren't ready, and the next page has them.

One thing is left. The set shows Maya's network when she arrived, and her network can change.

## Step 11: Notice when Maya's network changes {#old-set}

Maya removes Omar. He was her only link to Ivan. She searches again, and Ivan still says 2nd, because her set was built when she arrived.

> Think first: Maya removes Omar, and her set was built before that. How does the next page know not to trust it?

We could delete her set when she removes someone. But a build may already be running. It read her list before the change, it finishes after the delete, and it puts the old set back.

So number Maya's list, as we numbered the pair's row. Every connection added or removed adds one, and each copy of the list carries the number too. Her set remembers the number it was built from.

{{figure: set-number}}

Every page reads her list anyway, so the server compares the two numbers. In {{fig:set-number}}, the list says 8 and the set says 7. A higher number on the list means the set is old, so build it again.

It can also be lower. Then this page read a copy of the list that's a moment behind the one her set was built from, so the set stays.

No message has to arrive for this to work, and a slow build gives itself away.

Changes further out don't touch Maya's list. If Omar and Ivan part, her number stays the same. So a set also has a **time to live**: it's thrown away {{set_ttl}} after it was built. That's inside the hour we agreed on.

Updating every set that a change touches would be fresher. But one change touches the sets of everyone connected to either person, for badges that are allowed to lag.

The cost is that a 2nd or 3rd badge can be up to {{set_ttl}} out of date about two other people. Maya's own changes show as soon as her list has them. This is the final design.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The left side has two ways in. Taps go to the connection service, and pages that show badges go to the degree servers. They meet only at the member lists.

Three flows run through it. The first is a request.

{{figure: flow-send}}

The second is the accept. Omar gets his answer as soon as the pair row is saved, and the lists follow.

{{figure: flow-accept}}

The third is a page of badges. Nothing in it changes any data, so it can fail without harm. The page just shows fewer badges.

{{figure: flow-page}}

Here's what's stored for good. The list copies and the viewers' sets can always be built again from these.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two people acting at once, one accept over three machines, and the degree. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who must agree, how fresh, how many degrees, the limits |
| 14 | Steps 1 to 5: one row for each pair, and every move checked against it |
| 12 | Steps 6 to 8: lists, notes and places |
| 14 | Steps 9 to 11: both ends, the viewer's set and its number. Then what breaks first |

Start with the two people, not with the billion members. A design that splits the data first and never says who wins a race has missed the question.

Expect a push on one of these. Each is answered under Go deeper.

- The server crashes in the middle of an accept. Walk me through it.
- How would you know if a connection showed on one side only?
- What if accepting puts one of them over the cap?
- What about someone with a very long list of connections?
- Can your list reads take it when a degree server dies?

What each level should show:

{{levels}}

## Recap {#recap}

One row judges everything between two people. Size splits the data only after that.

1. One row for the pair, whoever asks first.
2. Every move is one update that checks the state, the number and the blocks.
3. A list for each member, filled by workers from notes saved with the row.
4. A place taken before a request is sent.
5. The degree from both ends, with the viewer's side kept between pages.
6. A number on the list, so an old set gives itself away.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### One accept, crashed at every point {#crash-points}

{{figure: crash-line}}

Only one moment matters in {{fig:crash-line}}: when the pair row and its note are saved.

A crash before it changes nothing between them. Omar sees an error or no answer, and his app sends the accept again.

A crash after it means they're connected, even if Omar never heard. His app sends the accept again, and hears "You're connected". The note waits for a worker, wherever the first one stopped.

The database can die too. So every shard, of pair rows, lists or places, keeps a second copy on another machine. A change is saved on both before we answer. A copy that ran a second behind would lose that second's accepts and places, and a lost place lets a member past the limit.

A note that fails again and again would block nothing, but would never finish. After a few tries it's set aside, and someone is told.

Other services, such as notifications, may want the same changes. Then copy the notes to a log, a list of messages that many readers can follow, such as Kafka. For our two lists, reading the notes directly is enough.

### Finding a connection that shows on one side {#sweep}

The design shouldn't leave one side out. Bugs and bad repairs still can, so check.

{{figure: three-records}}

A background job walks through the pair rows, a few shards at a time, and reads the two list rows for each. In {{fig:three-records}}, Maya's row is behind the pair row. The job writes the list again from the pair row, and never the other way round, because the pair row is the truth.

It skips pairs that changed in the last few minutes, since a worker may still be on them.

It counts everything it repairs. A count above zero means a bug somewhere, so someone should look into it.

### Accepting when one of you is at the limit {#connection-cap}

An accept adds a connection to two people, and either may be at {{connection_cap}}. Counting first and accepting afterwards has the gap from step 8.

So each member has a count of connections, on the same shard as their list. The server takes a place in both counts before the accept, one after the other. If the second has no room, the first place goes back, and Omar is told whose list is full. Two requests that cross end the same way: the second Connect is an accept, so it needs both places too.

A place names the pair and the number. A pair has at most one in each count, so a second copy of the tap finds the place it has. If the pair row refuses the accept, and isn't accepted already, both places go back.

From then on, the list worker keeps the count right, in the same transaction as the list row. Writing "accepted" turns the held place into a real one. Writing a removal or a block frees the pair's place, unless the place is for a newer number. A list row takes each number only once, so no place is freed twice.

A crash can leave a place held for an accept that never happened. A clean-up job looks for places held longer than a minute. It can't just free them, since a slow accept might still land.

So it first adds one to the pair's number, only if the request is still pending. Now the slow accept carries an old number and is refused. Then it frees the places. If the row already says accepted, it leaves them for the list worker.

### What a block hides, and from whom {#block-hides}

The pair row stops new requests. Pages must also stop showing the two to each other.

The block saves a note like any other change. A list worker then marks each of them as hidden in the other's list. The list copies carry the hidden ids too, apart from the connections.

The degree server reads Maya's list for every page, so it sees Omar's id there and tells search to leave him out. The profile page reads the pair row, so it's closed from the first moment.

Maya isn't told that she's blocked. Omar's profile looks to her like one that isn't available.

If Tess connects to Omar, he's two steps from Maya, and the hidden id keeps him off her pages. Badges for others can still run through him. That tells her nothing, because a badge never names the people between.

A block that's sent again late still wins, even if Omar has lifted it since. He may have to lift it twice, and that's the safer mistake. Lifting a block carries the number he saw, like every other move.

### When an old pair row can go {#old-rows}

Most requests are never accepted, and their rows pile up at {{old_rows_year}} a year. The rows marked removed in lists pile up beside them. Step 4 kept old rows so that a late tap finds a number that doesn't match.

A phone gives up on a tap after a day. So a row that has been withdrawn, declined or removed for a month is out of reach of any retry. Its notes are long done as well. A clean-up job can delete it.

The order matters. The job deletes the two list rows first, and checks that they're gone. Only then does it delete the pair row, and only if its number hasn't changed.

The other way round, a new pair row could start at 1 while an old list row still says 5. That list would ignore the new connection, and it would show on one side only.

The server makes sure of that day. It hands the app the time along with the number, and refuses a tap that sends back a time more than a day old. No phone's clock is trusted for it.

A row with a block mark is never deleted. And a declined row stays for as long as we want Maya to wait before she can ask again, since that's where the date is.

### A viewer with thousands of connections {#big-lists}

Someone at the cap has a set of about {{big_set}}, and reading the lists for it takes about {{big_set_time}}. That misses the first page.

{{figure: other-end}}

So for a very long list, start from the other end, as in {{fig:other-end}}. For each person on the page, read their list. If anyone is in both that list and the viewer's, they're 2nd. If not, read their connections' lists, and if anyone there is in the viewer's list, they're 3rd.

For ten people, that's {{ends_page}}, in about {{ends_page_time}}. Meanwhile the set is built in the background, for the pages that follow.

If both people have very long lists, neither end is cheap. We can still tell 1st and 2nd from the two lists alone. The 3rd badge is left off until the set is ready.

An ordinary set can be larger than our sum too. The people you know have more connections than average, because someone with many connections is on many people's lists. So measure real sets before buying memory.

### Maya in Toronto, Omar in Delhi {#regions}

Members are everywhere, so we run in several regions, each a group of data centres. A pair still needs one judge. So each pair has a home region, where all its changes are decided. Take the home of the member with the smaller id, so that everyone agrees on it.

Maya's id is the smaller, so their row lives near Toronto. Her taps are quick, and Omar's wait for a trip around the world, a fraction of a second. For a tap on Accept, that's fine.

Lists, their copies and the degree servers are in every region. The list workers send each change to all of them, so they lag by a little more than before.

If the pair's home region is cut off, nobody can change that row. Omar sees "Try again later", while lists and badges still work from the local copies. Letting Delhi decide in the meantime would bring back two answers for one pair.

### What breaks first, and what we watch {#breaks-first}

**A degree server dies.** Every set fits on {{degree_servers}}, with almost nothing free. So we run {{degree_run}}, and the others have room for the sets of one that dies. If a server fills up anyway, it drops the set unused for longest.

Each of the dead server's viewers needs a new set. Rebuilding them all takes at most {{lost_reads}}, since some of those viewers have left. At peak, that's {{rebuild_s}} of everything the list copies have to spare.

So each degree server builds only so many sets at once. A page that can't get its turn within {{badge_wait}} goes out with 1st badges only.

**A page's time.** Reading Maya's list takes one round, building a set takes four, and reading the strangers' lists takes one more. Each round takes {{list_read_ms}}, so even with a retry it fits in {{badge_budget}}. The wait of {{badge_wait}} leaves room to send the page.

**The list workers stop.** Accepts still succeed, but lists stand still. So watch the age of the oldest note that isn't done, normally under a second. If it passes a minute, someone is called.
