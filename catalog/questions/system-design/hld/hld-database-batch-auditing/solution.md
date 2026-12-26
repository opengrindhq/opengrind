## The question {#question}

A shop keeps its orders in an orders database. Every night a load, a job that moves data, copies the day's changes into a second database. The finance team adds up that copy each morning. Design the audit that checks the copy every night, and tells an auditor what's wrong and why.

{{figure: question}}

Noor is the auditor. We'll follow one night of hers, and nine orders, A to I.

{{figure: nine-orders@source}}

Four things are wrong tonight. Noor doesn't know any of them yet.

- The load lost order F.
- The load moved 20 from order E to order D. Both belong to one customer, and to one day.
- An engineer, Dana, changed B from 175 to 75 by hand this evening, and nobody approved it.
- H is an order of 30 with a refund of 50, made through the shop's own app.

Keep B in mind. The source and the copy both say 75. How could any check find out? Step 5 answers that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What counts as wrong? | A copy that differs from its source, a change nobody approved, and a row that breaks one of our rules. |
| What counts as approved? | Changes made by our own apps are fine, since their code was reviewed. A change by hand needs a ticket, a written request, that someone else approved. |
| How long does the audit have? | The load ends around 02:00. Auditors want the report at 05:00, and finance starts at 06:00. |
| Must every old row be read again every night? | Everything that changed today, yes. Old rows that nobody touched can take up to two weeks. |
| Can we change the load? | Its logic stays. You may choose where it reads from, and add three things: it writes each night's copy as a new version, lists what it wrote, and copies one piece again when asked. |
| Does the audit fix what it finds? | No, it reports. The load can copy a bad piece again, and people fix the rest. |

So the audit must do four things.

- Compare the copy with its source, and show that the counts and totals match. What changed is compared every night, and everything else within {{recheck_nights}}.
- Find changes that nobody approved, and rows that break a rule.
- Let auditors add a rule without a code change.
- Show, for every finding, what failed, why, and where the values came from.

The load never waits for the audit. And a check that didn't finish is reported as not finished, never as clean.

We're not checking orders the moment they're placed, correcting the source, or building the load and the ticket tool.

## The numbers that matter {#numbers}

Three numbers decide this design.

- **How much there is.** Each side holds {{total_bytes}} of tables.
- **How long we have.** From the load's end at 02:00 to the report at 05:00 is {{window_h}}.
- **How much moves in a day.** People mostly change recent orders, and recent orders have neighbouring ids. So we assume a day's changes touch about {{changed_share}} of the data, counted in blocks of {{block_rows}}.

That last one counts the blocks that changes touch, not the rows they change. One changed row is enough to make us read its block. Go deeper says what happens when the changes don't bunch.

{{all-numbers}}

## Step 1: Compare counts and totals {#compare-totals}

Finance adds up the copy every morning, and the sum has to match the source. Start with the simplest check.

> Think first: The load has just finished. What's the simplest check that the copy matches its source?

When the load ends, one audit job runs the same small query on both sides. For now, say the shop closes at night, and nothing changes while we look.

```sql
SELECT COUNT(*) AS orders, SUM(amount) AS total
FROM orders;
```

{{figure: nine-orders@copy}}

The source says nine orders and 540. The copy says eight orders and 515, as {{fig:nine-orders}} shows. So one order is missing, and so is 25. Noor looks for an order of 25, and finds that F never arrived.

Comparing two records of the same thing, and explaining every difference, is called **reconciliation**. Here one missing order explains the whole gap. So Noor asks for F to be copied again, and closes the report.

She shouldn't have. {{fig:catches}} puts the four mistakes against this check.

{{figure: catches@compare-totals}}

Three are still in. The 20 that moved from E to D cancels out in the total. B and H are wrong too, and nothing here can show it.

Finance needs this proof, so the check stays. But it says only that something is wrong, not which order.

## Step 2: Find the orders that differ {#compare-rows}

D reads 80 and should be 60. E reads 70 and should be 90. The total can't show either. Run the same night again, with a better check.

> Think first: The totals match, and D and E are both wrong. How do we find them?

Compare order by order. Match the two sides by order id, and give each order one of four results: the same, different, missing from the copy, or only in the copy. The last one catches an order that was deleted at the source and lives on in the copy.

{{figure: row-results}}

Smaller totals don't help. A total for each customer, or each day, still hides D and E, since they're one customer's orders from one day.

The match has to keep orders that are on one side only. If we took each order in the copy and looked it up in the source, nobody would ever look up F. In SQL, the join that keeps both sides' leftovers is a **full outer join**.

```sql
SELECT COALESCE(s.id, c.id) AS id, s.amount AS source, c.amount AS copy
FROM source_orders s
FULL OUTER JOIN copy_orders c ON c.id = s.id
WHERE s.id IS NULL                        -- only in the copy
   OR c.id IS NULL                        -- missing from the copy
   OR s.amount IS DISTINCT FROM c.amount; -- different, or one is empty
```

Every order that isn't the same becomes a finding: a saved record with the order's id and both values. Noor now gets a list of orders, not a gap to explain.

{{figure: catches@compare-rows}}

The cost is that both tables have to be in one place, every row of them. Step 4 faces that. A nearer problem comes first: the real shop never closes. The source keeps changing while we compare, and the copy doesn't.

## Step 3: Compare both sides at the same moment {#same-moment}

The load copied the orders as they stood at midnight. We compare at 02:00. By then A has been edited and a new order, J, has come in, as {{fig:moving-source}} shows. Both are reported as wrong, and neither is.

{{figure: moving-source@live}}

> Think first: Order J was placed at 00:40. The load copied midnight. How do we keep J out of the findings?

| Option | Verdict |
|---|---|
| Compare only orders created before midnight | Breaks: A is an old order, edited at 00:30, so it's still compared with its new value |
| Stop taking orders until the audit is done | Breaks: the shop would close for hours every night |
| Load from the source as it stood at midnight, and compare with the same thing | Our pick |

A read-only picture of a database at one moment is a **snapshot**. Copying this much data out at midnight would take longer than the night. And a snapshot inside the live database shares the live disks, so our heavy reading would slow the shop down.

So we keep a standby: a second copy of the source, on its own disks. All day it follows the source, applying each change the source makes, a moment later.

At midnight by the source's clock, it stops. It has every change up to midnight and none after, so what it holds now is midnight's snapshot. Nothing had to be copied to make it.

{{figure: moving-source@same-moment}}

The load copies from the standby, and the audit compares with the standby. J and tonight's edit of A aren't in it. They wait for tomorrow night.

The standby stands still until 06:00, and no longer. Then it applies the changes it held back and catches up, even if some of the night's work isn't done, so it's ready to stop at the next midnight. A block that has to be copied again after 06:00 is copied from, and checked against, the next night's snapshot.

This costs a second copy of the source. It can't be the standby that takes over when the source fails, because it falls hours behind each night. And the report now describes midnight, not this moment.

Both sides stand still at last. But they're far bigger than nine orders, and in two different places.

## Step 4: Compare without moving every row {#block-hashes}

The source is in the company's own data centre, and the copy is in the cloud. A full outer join needs both tables in one place. Sending every row across takes {{ship_h}}, and the night has {{window_h}}.

> Think first: The two tables are too big to bring together in a night. How can we compare them without moving the rows?

Squeezing the rows doesn't save us. Even at a fifth of the size they'd arrive too late, as {{fig:ship-time}} shows.

{{figure: ship-time}}

So leave the rows where they are, and send something short in their place. Cut the table into blocks, each covering a range of order ids. A reader, a worker that stands next to one side, reads a block and works out its count, its total and its hash.

A **block hash** is a short code made from all the rows of the block. Change one amount and the code comes out different. Two different blocks could share a code by chance, but a long hash makes that too unlikely to plan for.

{{figure: blocks@hashes}}

A compare service puts the two lists of blocks next to each other. The whole list for one side is {{hash_list_bytes}}, which crosses in no time. In {{fig:blocks}}, A to C and G to I have the same hash on both sides, so those blocks are done.

D to F differs. So the compare service asks both readers for one hash per order, in that block only.

{{figure: blocks@rows}}

D and E are different, and F is missing. Only those rows are fetched, and they become findings. The counts and totals of the blocks also add up to the table's, so finance still gets its proof from step 1.

Where we cut matters. We could cut after every so many rows, but F is missing from the copy. Every block after it would start one order off, and all of them would differ. Cutting by order id keeps both sides' blocks in step, as {{fig:cut-points}} shows.

{{figure: cut-points}}

This has two costs. Both sides must turn a row into exactly the same text before they hash it, or everything differs. And both sides still read every row.

We now find every mistake in the copying. Yet there's a wrong order in each of the two blocks that match: B in A to C, and H in G to I.

## Step 5: Ask who changed each order {#approvals}

B was 175 yesterday and is 75 tonight, on both sides. The copy is perfect, and nobody approved the change.

{{figure: order-b}}

> Think first: B is 75 on both sides, so every hash matches. How could we ever find out it was changed by hand?

Comparing a copy with its source can't question the source. So look at the changes themselves.

Having the app note down each change it makes won't do, since Dana's change didn't go through the app. Comparing the source with last night's source shows B among all of the day's normal changes, and not who changed it.

The database itself already writes down every change it makes, whether an app asked for it or a person did. Reading that log, and keeping each change elsewhere, is **change data capture**. We save each one to storage that the database's own admins can't edit, and call it the change log.

A record in it holds the order, the old and new values, the time, and the transaction, the group of changes saved together. The database's access log says which login ran each transaction. We save that too, so together they say who changed what.

{{figure: change-trail}}

Each night, the approval check takes every change since the last snapshot whose approval check finished, whether or not it found anything. So if one night's check never finishes, the next night picks its changes up, and no change is reported twice. A change by the shop's app passes. A change by a person needs a ticket: this login, these orders, this time, approved by somebody else.

No ticket names order B, so {{fig:change-trail}} ends in a finding: "changed by hand, no approval found". Dana may have had a good reason. The audit says only that nobody signed for it.

{{figure: catches@approvals}}

It costs a log to read and keep for every source database. And the check is only as good as its logins. Someone using the app's own login looks like the app, and Go deeper comes back to that.

One mistake is left. H's refund went through the app, so it counts as approved. And it's bigger than the order.

## Step 6: Let auditors write the rules {#rules}

H is an order of 30 with a refund of 50. Noor wants "a refund is never more than the order" checked from tomorrow night, without waiting for engineers.

> Think first: Noor wants a new rule checked from tomorrow night. How does she add it without a code change?

| Option | Verdict |
|---|---|
| A program for each check | Breaks: every new rule waits for a code change and a release |
| Let auditors save any SQL query they like | Works at a cost: one heavy query can use up the night, and each query reads the table again |
| A rule is a condition in a table, tested by one program | Our pick |

So a rule is data, not code: one row in a table of rules.

{{figure: rule-row}}

One program, a **rules engine**, reads the live rules when the night starts and tests them on every row. It runs inside the source's readers, which already read each row to hash it. So all the rules are tested in the same pass. The copy needs no test of its own, since a row that matches its source keeps or breaks the same rules.

A mistake in a rule could flag every order in the shop. So a new rule starts on trial. From tomorrow night it runs, but only Noor, its author, sees what it finds. For now we read every row every night, so she sees H there.

{{figure: rule-life}}

Then a second person makes the rule live, and its findings go into the report for everyone. Changing a live rule makes a new version of it, as {{fig:rule-life}} shows. So an old finding still points at the exact words that caught it.

{{figure: catches@rules}}

The cost is that a condition can only say so much. A rule that needs other rows, another table or today's date takes a query of its own (see Go deeper).

All four mistakes are found, and no single check found them all. But we read every row to do it, and the real tables don't fit in a night.

## Step 7: Read only what changed {#read-changed}

Reading every row takes {{full_read_h}} at the speed of the standby's disks. We have {{window_h}}. Starting earlier won't work, because until 02:00 the load is using those disks, and the copy isn't finished.

> Think first: Reading everything takes {{full_read_h}}, and we have {{window_h}}. What do we read tonight?

| Option | Verdict |
|---|---|
| Add more readers | Breaks: the standby's disks are the limit, not the readers |
| Add a second standby, and twice the disks under the copy | Works at a cost: we'd pay for them all year, to read rows that nobody has touched |
| Read tonight's changes, and a share of the rest | Our pick |

Keep each block's count, total and hash from the last time it was read. Tonight, read a block only if something in it changed. For the others, the last result stands. Checking only what changed since last time is an **incremental check**.

Because changes bunch, a day touches about {{changed_share}} of the blocks. Two lists name them. For the source it's the change log, and for the copy it's a list the load sends, of the blocks it wrote. If either list names a block, both sides read it.

That takes {{changed_read_min}}. The two lists also check each other. If the log names a block the load never wrote, the two sides differ, and we've caught an order the load forgot. If the load wrote a block that the log doesn't name, and we didn't ask it to, that's a finding too: something changed that the log never saw.

{{figure: read-time}}

But both lists can miss the same change, such as an edit of an old order made while the log was off. So each night we also read a share of the quiet blocks, the ones on neither list, and get round all of them in {{recheck_nights}}.

{{figure: tonight-blocks}}

If a quiet block's hash isn't the one we kept, something changed that neither list named. That's a finding as well.

Tonight's quiet share takes {{recheck_read_min}} more. The two together use under half of the window. The rest is room for a slow disk, a lost reader, or a day with twice the changes.

The cost is time. A quiet block that went wrong without a trace can take up to {{recheck_nights}} to find. The table's totals now use a quiet block's count and sum from its last read, so that part of finance's proof is as old.

A new rule meets old orders at the same pace. If H's block is quiet tomorrow, Noor's trial may not reach it for days. So the report says how much of the table each rule has covered, and Go deeper has a faster way.

There's also a gap. A recorded change gives its block a new hash, as we expect. If the log missed a second change in the same block, nothing about the new hash gives it away. Go deeper narrows this.

The checks fit in the night. Meanwhile, finance can already open the copy, and add up a wrong one.

## Step 8: Show finance only what was checked {#release}

If finance reads the copy at 02:05, it reads a D that's 20 too high, and no F. If it waits for every check, one stuck rule keeps it waiting all morning.

> Think first: Finance shouldn't see a wrong copy, and the audit mustn't keep the load waiting. How do we get both?

The load writes tonight's version next to the last one, and is done. Only the blocks it changed are written again, so a second version takes little room. Finance reads through a small pointer, which says which version is live. What should the pointer wait for?

| Option | Verdict |
|---|---|
| Show tonight's version at once, and audit it afterwards | Breaks: finance can close its books on a total that the audit then calls wrong |
| Wait until every check has finished | Works at a cost: finance waits for the slowest check, even one that says nothing about the copy |
| Wait for the copy check only | Our pick |

So one check stands before the pointer: every block changed since the live version must match its source. On most nights those are tonight's changed blocks, the first {{changed_read_min}} of reading. When they all match, the pointer moves to tonight's version in one step. This pattern is called **write-audit-publish**: write the data where nobody sees it, check it, then show it.

Tonight, block D to F differs. So finance keeps yesterday's version, marked with its date.

{{figure: two-versions@held}}

The load copies D, E and F again from the standby, and now the block matches. The pointer moves, a little later than usual. The finding stays on record, because someone should know why the load went wrong.

{{figure: two-versions@release}}

Nothing else holds finance up. Rules and approvals are about the source, and copying again wouldn't change what they find.

{{figure: night-plan}}

The quiet blocks finish later, as {{fig:night-plan}} shows. If one of them differs in the copy, finance may already have read it. So it's a finding, the block is copied again into a new version, and finance is told which total moved.

Tables that finance adds up together must be released together, or tonight's orders would be added to yesterday's refunds. So one bad table holds back its whole group.

If the second copy is wrong too, finance stays on yesterday's figures. That ends when the load is fixed and its next copy passes, or when a person releases anyway, with their name on record. Until the block passes, its check goes on every night's list. Without that, tomorrow's version would carry the bad block, and nobody would look at it again.

Finance now relies on this one check. What if it found nothing wrong because part of it never ran?

## Step 9: Prove that every check ran {#prove-finished}

The reader working on block D to F dies at 02:10. Nobody reports a problem with D, E or F. The block compare shows no findings, and it looks clean.

{{figure: silent-reader@no-list}}

> Think first: A reader dies halfway, and the report shows no findings for its block. How does the audit know that this isn't good news?

A dead reader can't report its own error. So write down what should be checked, before checking any of it.

At the start of the night, a planner writes a list of tasks. It works from the catalogue, the list of every table we audit, and never from what happened to arrive. Every table gets the same fixed tasks:

- its change log was read up to midnight;
- its load finished, and sent its list of blocks;
- its approvals were checked;
- each of its live rules was tested;
- tonight's share of its quiet blocks was read.

Then the change log and the load's list each add a task for every block they name, and last night's list hands over any block that hasn't passed yet. If a list never comes, its fixed task stays unfinished. So a load that didn't run, or a log that stalled, doesn't look like a quiet day.

Each task ends as passed, failed or not finished. A block's task asks only whether the two sides match. So when H breaks a rule, the rule's task fails, and the block's task still passes. A rule that can't be tested on some row is "not finished", and doesn't touch the block either.

The report is clean only if every task passed. The pointer needs less: the change log was read, the load finished, and every block changed since the live version passed.

{{figure: silent-reader@prove-finished}}

A dead reader's work also has to go to someone else. A reader takes a task on a **lease**: a claim that runs out after {{lease_min}} unless it's renewed. When the first reader dies, its lease runs out, and a second reader takes the task. Each time a task is taken, its try number goes up by one.

{{figure: takeover}}

Perhaps the first reader was only stuck, and answers now. Its result says first try, and the task is on its second. The audit database checks the try number and saves the result in one step. So the late answer is refused, and none of its findings are saved.

A task with no result after three tries stays "not finished" and calls a person, and the others go on. If there's no list at all, because the planner itself died, the pointer stays where it is. An alarm outside the audit then calls a person.

A dead reader costs one lease and one more read. And a report can now say "not finished", which is less pleasant than "clean", and true.

Noor can trust the list. Now she has to act on it.

## Step 10: Show why each order failed {#trace}

Noor opens a finding that says "order B failed". She must be able to say what happened, tonight and months from now.

> Think first: In three months someone asks Noor why order B was flagged. What must the finding have saved?

By then the order has changed again, and the standby moved on from midnight long ago. Keeping every night's snapshot for years would mean years of full copies, to explain a few rows.

So save the evidence with the finding, at the moment it's found.

{{figure: finding-card@finding}}

{{fig:finding-card}} shows B's. Every finding holds what was expected and what was found. It names the check, the rule's version if it was a rule, and the snapshot and load it came from. For a change it also holds the login, the time, and any ticket.

This trail, from a value back to where it came from, is called **data lineage**. For B it leads to Dana, at 21:10. For D it shows 60 at the source, 80 in the copy, and the load that wrote it.

Noor asks Dana what happened. Dana had fixed a typo, so Noor accepts the change and writes down why.

{{figure: finding-card@decision}}

Findings are only added to, never edited. Noor's decision is a new line, and the evidence above it stays as it was.

The cost is that findings hold customers' data, copied out of the database that protects it. So only auditors can open them, every look is recorded, and they're deleted when the law no longer asks for them.

One finding is clear. A bad night has millions.

## Step 11: Turn a million findings into one line {#group}

A new release of the load writes amounts in cents, so every order it wrote tonight differs. That's {{flood_findings}} with one cause, and somewhere among them is B. Finance is safe, on yesterday's version with its date. Noor isn't.

> Think first: One bug in the load makes millions of orders differ. What should Noor see in the morning?

| Option | Verdict |
|---|---|
| The first thousand findings | Breaks: they're all the same mistake, and B isn't among them |
| Stop the audit after too many findings | Breaks: the checks that would have found B and H never run |
| One case for each cause, with a count and examples | Our pick |

Group the findings that share a cause into one case. That means the same check, on the same column, from the same load, rule or person. A case shows how many orders, how much money, and a few examples.

{{figure: flood}}

This also saves B. A different check caught it, so in {{fig:flood}} it stands on a line of its own, and so does H.

Every finding is still kept, with its order's id and the values that differ, so Noor can trace any one of them. That's only {{flood_bytes}}, even tonight. Just the first few also keep the whole row, so we copy little of the customers' data.

Turning repeats of the same thing into one is **deduplication**, and it works across nights too. Each case has a key made from the same parts as the group: the check, the column, and the load, rule or person.

The blocks of an open case are read every night, even when they're quiet. If H still breaks its rule tomorrow, the key is the same, so it joins the open case and gets no second line.

A case closes when its orders pass a new check, or when an auditor accepts it, with a reason and an end date.

The cost is that a second mistake in the same column, from the same load, hides in the first one's case. That's why a case closes on a new check of its orders, and not on someone saying it's fixed.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is one good block, from midnight to release.

{{figure: flow-night}}

The second is order B, from Dana's change to Noor's decision.

{{figure: flow-trace}}

Here's what is stored, and where.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: comparing without moving rows, fitting the night, and knowing that every check ran. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what counts as wrong, what counts as approved, how long the night is |
| 8 | Steps 1 to 3: totals, order by order, one moment for both sides |
| 12 | Steps 4 to 6: block hashes, approvals, rules as data |
| 12 | Steps 7 to 9: reading only what changed, the pointer, the task list |
| 8 | Steps 10 and 11: evidence, and one case for each cause |

Say early that a matching copy proves nothing about the source.

Expect a push on one of these. Each is answered under Go deeper.

- Two databases write the same amount differently. Do all the hashes differ?
- What if the changes are spread over every block?
- What if Dana uses the app's login?
- The load ends late. What do you drop?
- Who checks the audit?

What each level should show:

{{levels}}

## Recap {#recap}

We ran each check on the same nine orders, and asked what it let through.

1. Totals found the lost order. Matching order by order found the two that cancelled out.
2. A standby that stops at midnight gave both sides one moment, and block hashes compared them without moving the rows.
3. The change log and the tickets found B, on which both sides agreed. A rule in a table found H.
4. Reading what changed, and a share of the rest, fitted the night.
5. A pointer kept finance off a wrong copy, and the load never waited.
6. Writing the task list first told "clean" apart from "never ran".
7. Evidence saved with each finding explains it later, and one case per cause keeps B from drowning.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### The same hash from two different databases {#same-text}

Two databases can hold the same value and write it differently. Then every block differs on the first night.

{{figure: same-text}}

So agree on one text for every kind of value, as in the last column of {{fig:same-text}}. An amount always has two decimals, and a time is always in UTC. A missing value has its own mark, so it can't be mistaken for an empty text. Columns go in a fixed order, with a separator that can't appear inside a value.

Some differences are on purpose. If the load turns amounts into euros, a plain compare flags every order. So the catalogue says how each column is converted, and the source's reader applies the same conversion before hashing. Write that conversion apart from the load's code, or both could share one bug.

A new column changes every hash too. So each kept hash says which list of columns it covers. When the list changes, a block that hasn't been read since then is compared on the old columns, until its turn comes round.

### How big is a block? {#block-size}

A small block means less to read for each changed order, and a longer list. Blocks of {{small_block_rows}} would make each side's list {{small_list_bytes}} long. At {{block_rows}} the list is tiny, and a block is still only {{block_bytes}} to read.

That works because new orders get the next ids, and people mostly change recent orders. Random ids break this.

{{figure: scattered-ids}}

A day changes {{changed_rows}}, over all the tables. Spread evenly, that's about {{scattered_rows}} in every block, so every block would be read every night, and we'd be back to {{full_read_h}}. So store and cut such a table by the day an order was created, and by id within the day. That day never changes, so both sides still cut in the same places.

If old orders really do change all over the table, compare only the changed rows each night, row hash by row hash. Leave whole blocks to the slow round. Watch the share of blocks touched each night, since the plan rests on it.

A **Merkle tree** is a tree of hashes, where each one covers the hashes under it. It lets two sides find the block that differs without sending the whole list. Ours is small enough to send, so a tree would save nothing. It pays off when the list is long, or when many copies compare often.

### Rules that look beyond one row {#wide-rules}

"A refund is never more than the order" needs one row. Three other kinds of rule need more.

- **A group of rows:** a customer has at most ten open orders.
- **Another table:** every order's customer exists.
- **Time:** no order stays unpaid for 30 days.

The last kind is the trap. An order can break it without changing at all, so reading only what changed would never see it.

Each of these is a query of its own, run every night on the released copy, after the pointer moves. So it reads checked data, and stays off the standby.

Each has a time limit, and like every live rule it has a task on the list. So a rule that runs out of time, or never runs, is reported as not finished. An auditor picks a shape, such as "count per group", and fills in the columns, so a new rule still needs no code.

Even a rule about one row reaches old orders only as their blocks come round. To go faster, an auditor can ask for a full pass of one table, spread over a few nights.

### Who really made the change? {#who-ran-it}

The approval check trusts the login, so attack the login first. The app's login should be used only from the app's own servers. The access log says where each connection came from. The app's login used from anywhere else is a finding, whatever it changed.

A ticket can also be too wide. Dana's ticket names ten orders, and her change touched a thousand. So the check compares the orders in the ticket with the orders in the transaction, and flags every order the ticket doesn't name.

Someone with enough rights could pause the log itself. Its records are numbered in order, so a jump in the numbers, or a long stretch with no records, is a finding.

That leaves the gap from step 7: a missed change inside a block with recorded changes. For a small table that matters a lot, such as bank details, keep a hash for every row. Then any row whose hash moved must have a record in the log. For the orders table that's a lot to store, so there we accept the gap and say so in the report.

### When the night runs late {#late-night}

One night the load ends at 04:30. The report is still due at 05:00, and only {{late_window_min}} are left.

{{figure: late-night}}

Work is dropped in a fixed order: the quiet blocks first, since they have {{recheck_nights}} anyway, then the rules that need a query of their own. Tonight's changed blocks and the approvals are never dropped. If even those don't finish, the report goes out on time and says so, and finance keeps yesterday's version with its date.

The dropped blocks aren't lost. Quiet blocks are always read oldest first, so these come first on the next nights, which have time to spare. The report names any block that goes past {{recheck_nights}}.

If the standby fails, neither the load nor the audit has a snapshot, so there's no new version tonight. Finance sees yesterday's date on its figures, and every compare task says "not finished". The change log is stored apart, so the approval check still runs.

The first night, or a new table, has the same problem. There are no kept hashes, and reading everything doesn't fit. So changed blocks are checked from the first night, and the rest come in over {{recheck_nights}}. Until a block has been read once, the report counts it as "never checked", not as clean.

### Who checks the audit? {#check-the-audit}

An audit that finds nothing looks the same as an audit that's broken. So plant mistakes. A small test table gets a lost row, a wrong amount, an unapproved change and a broken rule every night. If the audit doesn't find all four, its report is marked as not to be trusted.

That doesn't help on a night when the audit doesn't run at all. So a timer on another system expects two messages: "the list is written" soon after the load, and "the report is out" by 05:00. If either is missing, it calls a person.

The people whose changes are checked can't edit the rules, the change log or the findings, and can't approve their own tickets.

Watch how many tasks didn't finish, how many nights it is since each block was read, and how many findings each rule makes.

### Other ways {#other-ways}

If both sides already sit in one big database, skip the hashes. A full outer join over tonight's changes is simpler, and finds the same rows.

Checks can also run within seconds of each change. That's worth having for the riskiest tables. The nightly check stays behind it, since a live check sees only the changes that reach it.

A random sample is fine for measuring quality, such as "about one order in a thousand has no phone number". It's the wrong tool for finding one bad order: a sample of one in a hundred most likely misses D, E and F.
