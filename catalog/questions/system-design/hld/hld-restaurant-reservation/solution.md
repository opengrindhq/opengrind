## The question {#question}

A restaurant used to run its evening on a paper book: one page an evening, tables down the side, times across the top. We're building that book for {{restaurants}}, so diners can book from their phones while each restaurant runs its own floor.

Follow one of them. Marlow has four tables, and Elena is its host. Nadia wants a table for four on Friday at 19:00. In the same instant, Omar asks for four at 20:00.

{{figure: question}}

Here's Marlow's page for Friday, just before they ask. A name is a booking, and the number is the size of the party.

{{figure: evening@booked}}

Here's one problem to keep in mind. A party of six would like to come at 18:00, when twelve seats are free. Can they? Step 1 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does a diner choose? | A restaurant, a day, a start time on the half hour, and how many people. Not a table. They're told the table's size, never its number. |
| How long does a party keep a table? | The restaurant sets it. Take an hour and a half for one or two people, and two hours for more. |
| What happens when it's full? | Diners can join a waiting list, with the earliest and latest start that suit them. When a table frees up, the first in line it can seat gets the first chance. |
| Who decides that someone didn't come? | The restaurant. But a diner must not be marked by mistake with no way to put it right. |
| Do restaurants still take people at the door? | Yes, all evening, from the same tables. |

A time shown as free may be a few seconds old. A confirmed booking may not be wrong. Offers and confirmations go out within seconds, and people book up to {{days_ahead}} ahead.

We're not building the search for restaurants by food or distance, reviews, or card payments. A list of nearby restaurants exists, and so does a payment service that can take a deposit.

## The numbers that matter {#numbers}

Two rates decide this design. Both rest on assumptions about restaurants and diners, listed below.

The first is change: every booking, cancel, offer and seating. They come to {{peak_changes}} at the busiest time. One database takes about {{db_changes}}, so nothing in this story is there to spread writes.

The second is looking. Every results page shows the free times of {{restaurants_per_page}}, so search has {{page_lookups}} to show. That's {{reads_per_change}} for each change to one, and step 8 is built on that gap.

{{all-numbers}}

## Step 1: Read the evening as a page {#the-book}

Nadia wants a table for four at Marlow on Friday at 19:00. The restaurant's page must say yes or no.

> Think first: What must we know about Friday to say yes to Nadia?

Start with one server and one database. A tables list says how many people each table seats. A bookings list says which table is taken, from when to when. Together they are Elena's page: a row for each table, and a bar for each booking.

A party keeps its table for a set time, called the **turn time**: here, an hour and a half for two, and two hours for more. So a start time is free when some table seats the party and has a gap as long as their turn time.

Try Nadia's four at 19:00. Tables 1 and 2 are too small. Table 4 is Hana's from 19:00. Table 3 has nobody from 19:00 to 21:00, so the answer is yes.

{{figure: evening@nadia-asks}}

Now the party of six at 18:00. Twelve seats are free then, but only Table 4 can seat six. It's free for one hour, and they need two. So the answer is no: counting free seats, or looking only at the minute they arrive, gives the wrong answer.

The cost is that every look at an evening reads its tables and bookings, and works out the gaps.

We know that a table is free. When several are, which one does the party get?

## Step 2: Choose a table for the party {#pick-table}

Go back a minute. Just before Nadia, Raj asked for a table for two at 18:00. Tables 1 and 3 were both free. Give Raj Table 3 until 19:30, and there's no table left for a four at 19:00.

> Think first: Tables 1 and 3 are free. Which one does Raj get, and what do we tell him?

{{figure: raj-table@large-table}}

Here are three ways to choose.

| Option | Verdict |
|---|---|
| Any free table | Breaks: Raj's two can take Table 3, and Nadia's four is turned away |
| Only count the free tables of each size, and choose at the door | Works at a cost: right while tables of a size are alike, but nobody can say who sits where until people arrive |
| The smallest free table that fits, which can change later | Our pick |

Giving a party the smallest table that seats them is called **best fit**. The table must also be free for their whole meal. Raj gets Table 1, and Table 3 stays open for a four.

{{figure: raj-table@small-table}}

The booking keeps the table it was given, so the page always shows a real plan. But Raj is told "a table for two at 18:00", never "Table 1". That leaves Elena free to swap tables without breaking a promise.

The cost: the smallest table now isn't always the best plan for the whole evening. Elena can move a booking to any other table that seats the party.

This works while bookings come one at a time.

## Step 3: Let only one booking take a table {#same-moment}

Nadia asks for four at 19:00. In the same instant, Omar asks for four at 20:00. Both requests read the page, both find Table 3 free, and both save. Two parties now have Table 3 from 20:00 to 21:00.

> Think first: Nadia and Omar both want the last table for four, in the same instant. What stops both getting it?

| Option | Verdict |
|---|---|
| Look again just before saving | Breaks: both can look again before either one saves |
| Refuse two bookings with the same table and start time | Breaks: Nadia starts at 19:00 and Omar at 20:00, so nothing looks the same |
| Have the database refuse two bookings of one table whose times overlap | Works at a cost: right where the database has such a rule, and not all do |
| A row for each table and half hour, never two alike | Our pick: any database can do it, and later steps reuse the rows |

So keep one row, a line in a database table, for every table and half hour that's taken. Nadia's booking takes four for Table 3: 19:00, 19:30, 20:00 and 20:30. Omar's would take four from 20:00. They start at different times, but {{fig:overlap}} shows the two half hours they share.

{{figure: overlap}}

The table and the half hour are the row's key, the pair of values that names it. The database refuses a second row with the same key. A rule like that is a **unique constraint**.

```sql
CREATE TABLE half_hours (
  table_id  int,
  starts_at timestamp,                 -- a day and a time
  taken_by  int,                       -- the booking
  PRIMARY KEY (table_id, starts_at)    -- never two alike
);
```

A booking and its rows are saved in one transaction: either all of it is saved, or none of it. Every request writes its rows in time order. Otherwise two of them could each hold a row the other needs, and both would wait.

{{figure: slot-inserts}}

Nadia's 20:00 row got there first, so Omar's is refused. His request is undone, and the server looks for another table for four. There is none, so Omar reads "20:00 has just gone", with the next start that fits: 21:00.

The cost is three or four small rows for each booking, and every meal rounded to half hours. When two bookings meet, the later one waits a few milliseconds to hear its no.

Omar still wants to come, and any start from 19:00 to 20:00 will do. And Nadia's plans may change.

## Step 4: Pass a freed table to the first in line {#waiting-list}

Omar has been on Friday's waiting list since Tuesday. Lin joined on Wednesday, with a party of three, for 19:00. On Thursday at 18:00 Nadia cancels, and Table 3 shows as free. A stranger who happens to be looking books it a second later.

> Think first: Nadia cancels while Omar and Lin are waiting. How do we keep Table 3 from the stranger?

| Option | Verdict |
|---|---|
| Free the table, then text everyone who is waiting | Breaks: it goes to whoever taps first, who may never have waited at all |
| Free it, and let a job match the list every minute | Breaks: for up to a minute, anyone can book it |
| Hand it to the first who fits, inside the cancel itself | Our pick |

The waiting list is a table of its own: the party, the earliest and latest start they'd take, and when they joined. The cancel goes down it in the order people joined, and stops at the first party the evening can now seat. That's Omar.

Which start does he get? One rule keeps it simple: the earliest start in his window that fits. Omar said 19:00 to 20:00, so he's offered 19:00.

Then one transaction ends Nadia's booking, deletes her four rows and writes the rows of Omar's offer. For Omar they're the same four. A party of two would need only three of them, and the fourth would go free. A table kept for someone who hasn't said yes is a **table hold**.

{{figure: handover}}

The stranger never sees Table 3 free, and a booking for it is refused as in step 3. Next, the server texts Omar a link. Only when nobody on the list fits do the rows simply go. Every change that frees half hours works this way, not only a cancel.

The cost: Table 3 is now held by an offer that may come to nothing. And strict order lets a party of two at the front take a table for four. A restaurant that minds can set a smallest party for a table, say three people for Table 3.

Omar has the offer, and doesn't answer.

## Step 5: Move on when nobody answers {#offer-ends}

Omar's phone is off. Table 3 is kept for him, and Lin, who would say yes at once, hears nothing.

> Think first: Omar doesn't answer, and Lin is behind him. What do we do, and what if he says yes just as we give up?

One way is to offer the table to everyone at once, and let the first yes win. It fills the table fastest, but it rewards the quickest thumb, not the longest wait. We offer it to one party at a time, with a deadline: {{offer_min}}.

A worker, a small program that runs beside the server, looks every few seconds for offers past their deadline. It ends Omar's and makes one for the next in line, Lin, in a single transaction. {{fig:offer-times}} shows Thursday evening.

{{figure: offer-times}}

A yes and an ending can meet, so each is a change with a condition.

```sql
-- a diner taps yes
UPDATE offers SET status = 'accepted'
WHERE id = :offer AND status = 'open' AND now() < deadline;

-- the worker gives up on an offer
UPDATE offers SET status = 'ended'
WHERE id = :offer AND status = 'open' AND now() >= deadline;
```

Each is a **conditional update**: the database checks the condition and makes the change in one step. Whichever comes second finds the offer no longer open, and changes nothing. The time, `now()`, is always the database's clock, not a phone's or the worker's.

{{figure: late-yes}}

Omar taps yes at 18:17. He's told the table has gone, and that he can join the list again. Lin taps yes at 18:20, and her offer becomes a booking on the same four rows.

Had Omar tapped no, his offer would have ended at once, and the same transaction would have made Lin's.

Each person who doesn't answer costs {{offer_min}} in which the table earns nothing. On the evening itself, a restaurant can set a shorter deadline. If the worker stops, a late yes still fails, but nothing ends Omar's offer, so the table stays held. We watch the age of the oldest overdue offer, and run a second worker.

All of this assumes the text reached the phone.

## Step 6: Send every text, even after a crash {#messages}

At 18:15 the offer to Lin is saved. Then the worker's machine dies, before it sends the text. Lin's time runs out while her phone stays silent.

{{figure: silent-phone}}

> Think first: The offer to Lin is saved, and the machine dies before it texts her. How does the text still go out?

| Option | Verdict |
|---|---|
| Send the text, then save the change | Breaks: if the save fails, Lin has been offered a table she can't have |
| Save the change, then send the text | Breaks: a crash between the two loses the text, and nothing knows it was owed |
| Save the text as a row with the change, and send it from there | Our pick |

So a messages table gets a row in the same transaction as the booking, the offer or the cancel. Such a table is an **outbox**. There can't be an offer without its text, or a text without its offer.

Each row says when it's due. An offer or a confirmation is due at once. A reminder is due a day before the meal, and a cancel link comes with it. A sender, a second small worker, reads the rows that are due, hands each to a text or mail service, and marks it sent.

{{figure: message-rows}}

We run two senders, so one can die. To keep both from sending the same text, a sender first takes the row. A conditional update puts its name there for one minute, and the other sender passes over it. If the minute ends and the text isn't marked sent, either may take it again.

Hana's reminder goes out on Thursday at 19:00. Nadia's was crossed out by the transaction that cancelled her booking. If Hana says no a day early, someone on the waiting list gets a table.

An offer's {{offer_min}} should start when its text is handed over, so a late text costs Lin nothing. But a text service can be down, or a number wrong, and then the table would wait forever.

So an offer's deadline is set twice. When the offer is made, it's the latest end we allow: {{offer_limit_h}} later, or the start of the meal if that's sooner. When the text is handed over, the deadline comes forward to {{offer_min}} from then, unless it's already sooner. The yes and the worker check it as before.

Until the text comes, Lin can still see the offer in the app, and Elena's page says "on offer until 19:15 at the latest". If that limit passes, the offer ends, its unsent text is crossed out, and the table goes to whoever is behind Lin.

She never got her turn, so she keeps her place for the next table. For this one she's skipped, because each offer carries the names of everyone already asked. Without that, two phones we can't reach could pass Table 3 back and forth until Friday. Once everyone who fits has been asked, it goes free.

An offer made at two in the morning shouldn't run through a sleeping list. Its text is due at nine, and both limits count from then.

The cost is a rare second copy. A sender may die after handing a text over, and before marking it sent, and then the other sends it again. A second reminder does no harm, and a second copy of an offer never moves its deadline back.

The list and the page can still miss each other.

## Step 7: Make changes to one evening take turns {#one-at-a-time}

Suppose Lin hadn't answered either. Her offer ends on Thursday at 18:30, with nobody else waiting. In that same instant, Ivy asks for four at 19:00.

> Think first: Ivy joins the list at the very instant the last offer for Table 3 ends. What can go wrong?

{{figure: missed-each-other}}

Ivy's request sees Table 3 taken, and adds her to the list. The worker sees an empty list, and frees Table 3. Neither is refused.

Now Table 3 is free, Ivy is waiting for it, and nothing matches them. A stranger can take it.

| Option | Verdict |
|---|---|
| Trust the refused half hours from step 3 | Breaks: Ivy and the worker never wrote the same row |
| Sweep every minute for a free table with someone waiting | Works at a cost: it finds Ivy in the end, but a stranger can book first |
| Lock the evening before reading it | Our pick |

The paper book had one pen, and we need one too. Each restaurant's evening gets a row of its own. Anything that changes the evening locks that row first. Then it reads the page and the list, decides, writes, and lets go once its transaction is saved.

That's a **row lock**: a hold on one row, so changes that need it take turns.

{{figure: one-pen}}

If Ivy is first, the worker finds her on the list. If the worker is first, Ivy finds Table 3 free. Either way she gets it.

Is one at a time fast enough? A change holds the lock for about {{lock_ms}}, so one evening takes {{evening_rate}}. Marlow's Friday gets a few dozen in a month, and every other evening has its own row. One lock for a whole stadium's seats would be a different matter.

The cost: every change must take the lock, and code that forgets it brings the gap back. The refused half hours stay as a second guard, so even then no table is promised twice.

Changes are safe now. But most people are only looking.

## Step 8: Show free times to everyone searching {#search}

Nadia didn't start at Marlow. She searched for four at 19:00 nearby, and each results page shows the free times of {{restaurants_per_page}}.

> Think first: How do we show free times on every results page, without working out every evening on every search?

At the busiest time that's {{page_lookups}}. One database reads and works out about {{page_reads}}.

We could add copies of it. But there are {{reads_per_change}} for each change to one, so nearly every answer would be the same as last time.

{{figure: page-load}}

| Option | Verdict |
|---|---|
| Copies of the database for reading | Works at a cost: {{copies_needed}} at the peak, and a spare, all working out the same evenings again and again |
| Keep each answer for a few minutes | Works at a cost: cheap, but a full evening looks free for minutes, and people tap times that have gone |
| A sheet for each evening, written again when it changes | Our pick |

So work each evening out once, when it changes. A free-times sheet holds, for each start, the largest party that can still be seated.

{{figure: sheet}}

Someone searching for four at 19:00 now sees 21:00 at Marlow. One number for each start is enough, because a smaller party fits the same table and never stays longer. Where a table has a smallest party, the sheet keeps a yes or no for each size.

The sheets live in a **cache**, a fast store in memory such as Redis. A search service takes the list of nearby restaurants, and fetches all their sheets in one go.

Who writes them? Every change to an evening saves one more row in the messages table: "this page changed". A sheet builder picks it up, reads the evening, and writes its sheet again.

Two builders may finish out of order, so each change adds one to a change number on the evening's row. The sheet carries that number, and the cache never swaps a newer one for an older one.

The cost is that a sheet runs a second or two behind. Tap a time that has just gone, and the booking is refused with the times that are left. Nothing is booked twice: a booking reads the page, never the sheet.

Two failures need a plan. If a sheet is missing, search says "tap to see times", and the tap reads the page. After the cache comes back empty, the builder writes all {{sheets}} again from a copy of the database, tonight's first. That takes about {{rebuild_min}}.

If the builder stops, sheets go stale and nothing looks wrong. So we watch the oldest "this page changed" row that nobody has handled.

The page now knows everything that happens online. The restaurant has a front door too.

## Step 9: Put the front door on the same page {#the-door}

On Friday Ada leaves early, at 18:55. Two people walk in, and Elena seats them at Table 2 at 19:00. Nobody tells the page. At 19:05 someone online books two for 19:30, and is given Table 2.

> Think first: Elena seats two walk-ins at Table 2. What must happen so nobody online is given it?

{{figure: walk-in@not-written}}

| Option | Verdict |
|---|---|
| The restaurant keeps its own list, matched with ours every few minutes | Breaks: between two matches, both can give away Table 2 |
| Some tables for the door, the rest for online | Works at a cost: they never clash, but one side sits empty while the other turns people away |
| One page for both | Our pick |

The page is the **source of truth**: the one place that decides. So Elena's tablet writes on it, as every phone does. When she taps that Ada has left, the rest of Ada's half hours go, and the list is matched as after a cancel. When she seats two people, that's a booking that starts now, with the same lock and the same refusals.

{{figure: walk-in@on-the-page}}

Moving a party to another table is one transaction too: the new rows in, the old ones out. And once the evening starts, Elena can switch the list off, so a freed table goes to the people at her door.

The tablet must also see bookings made online. Every {{tablet_poll_s}} it asks whether the evening's change number has moved, and reads the page again when it has. The cache answers that.

With every tablet on, that adds {{tablet_polls}} to the {{page_lookups}} of search. That takes {{cache_nodes}}, one of them spare, and each holds every sheet.

The cost falls on Elena, who has to tap when people sit down and when they leave. A tap she forgets makes the page wrong.

It's 19:00, and Lin isn't here.

## Step 10: Free the table when nobody comes {#nobody-came}

Table 3 stands empty at 19:00. Free it too soon, and Lin arrives at 19:05 to find someone in her seat. Never free it, and it earns nothing until 21:00.

> Think first: It's 19:15 and Lin isn't here. Who frees Table 3, and when?

| Option | Verdict |
|---|---|
| Free it automatically at 19:15 | Breaks: Lin may be sitting there, if Elena forgot to tap. Software can't see the room |
| Let Elena free it whenever she likes | Breaks: a busy host could give it away at 19:02, and Lin was promised longer |
| A set wait, then Elena decides | Our pick |

Lin's confirmation said her table is kept for {{grace_min}}. At 19:00, if she isn't seated, she gets a text asking if she's on her way. From 19:15, and not before, the tablet lets Elena mark a no-show.

{{figure: the-wait}}

The mark frees the half hours that haven't begun, from 19:30. The waiting list gets its chance first, if it's still on. If Omar were still waiting for 19:00 to 20:00, he'd be offered 19:30. Tonight nobody is waiting, so Table 3 shows as free from then.

If Lin walks in after all, Elena seats her at any table still free. Her booking goes from "no-show" to "seated", and the mark is taken off.

What if Lin taps cancel at the very moment Elena marks her? A booking has one status, and each change says which status it starts from. A fixed list of statuses with only certain moves between them is a **state machine**.

{{figure: statuses}}

Both the cancel and the mark start from "booked". Whichever gets the lock first takes effect, and the other finds a booking that's no longer booked.

The cost is a table that stands empty for at least {{grace_min}}. And if Elena never taps at all, the booking ends the night still "booked". That never counts against Lin.

Lin now has a mark against her name. Is it right, and what does it do?

## Step 11: Count a no-show only when it holds up {#fair-count}

Lin says she rang Marlow at noon to cancel. Elena took the call, and forgot to write it down. If one tap blocks Lin's account, she pays for Elena's mistake.

> Think first: Lin says she rang to cancel. What should a no-show mark do, and when?

| Option | Verdict |
|---|---|
| Charge a fee the moment the mark is made | Works at a cost: people think twice, but a wrong tap takes real money that has to be paid back |
| Block the account after one | Breaks: one missed train, or one wrong tap, and a good diner is gone |
| Tell them, wait, count, then ask for a deposit | Our pick |

A mark is only the restaurant's word, so it waits before it counts. Lin is told at once, and has {{contest_days}} to contest it. If she does, Marlow has {{answer_days}} to answer, or the mark goes.

{{figure: mark-times}}

To settle it, both sides need the facts. Every change to a booking also adds a line to its history: when, who and what. Lines are only ever added. A history like that is an **audit log**.

{{figure: booking-history}}

Here Elena remembers the call, agrees, and the mark goes. The booking still says "no-show", since the table did stand empty. Only what counted against Lin is gone.

If Elena doesn't agree, our support staff read the history. It can't show a call that nobody wrote down, so it may settle nothing. Then we believe the diner, but only the first time.

A mark that nobody contests counts. A cancel less than {{late_cancel_h}} before the meal counts too, unless someone else takes the table. Otherwise a tap at 18:59 would escape the rule. Lin can contest that mark in the same way.

One mark does nothing. After {{strikes}} that count within {{strike_window_days}}, the next booking needs a deposit. Diners read these limits before they book, and the business can change them.

While a diner pays, the table is held with a deadline, as an offer is. The charge carries the booking's id, so after a lost reply we can ask again, and nobody pays twice. If time runs out, the table passes on, and money that arrives later is sent back.

The cost: someone who often doesn't come keeps booking freely until enough marks count. They could also open a new account after each mark, so an account needs a phone number that has been checked.

That's everything the task asked for.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Each service and worker runs on at least two machines, so one can die. A load balancer in front of the services shares requests between their machines. They keep nothing of their own, so any machine can take any request.

Two flows run through it. The first is a normal booking: Theo wants a table for two on Saturday at 20:00.

{{figure: flow-book}}

The confirmation goes out as any other text does, from the messages table. Later Kim wants the same time, finds nothing, and joins the list. Then Theo cancels.

{{figure: flow-cancel}}

If Kim lets it pass, the offer worker ends her offer and looks behind her. Here's what is stored where. Only the database must never lose anything. The cache can be written again from it.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: two bookings at once, the waiting list, and fair no-shows. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: a time and a party size, how long a meal lasts, who marks a no-show |
| 8 | Steps 1 and 2: the page, and which table |
| 14 | Steps 3 to 5 and 7: one booking for one table, the waiting list, one change at a time |
| 5 | Step 6: texts that survive a crash |
| 6 | Step 8: free times in search |
| 7 | Steps 9 to 11: the door, the empty table, the mark |

Say early that a booking names a size and a time, not a table. Draw one evening with a few tables, and use it for every case.

Two numbers are worth saying out loud: how few changes there are, and how many looks for each one. They tell the interviewer why you didn't split the database, and why search has its own path.

Expect a push on one of these. Each is answered under Go deeper.

- Thousands of people want one evening at the same second. What happens?
- What if a party stays too long?
- Why do you need table numbers at all?
- Do you take a few bookings too many, to make up for no-shows?
- The restaurant loses its connection. Who may seat people?
- The database fails just after a yes. Is the booking safe?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one entry, Table 3 on Friday at 19:00, and watched who had it.

1. One page an evening: a table must be free for the whole meal.
2. The smallest table that fits, and a promise of a size and a time.
3. Nadia and Omar at once: a row for each half hour, never two alike.
4. Nadia cancels: the table passes to the list inside the cancel.
5. Omar is silent: a deadline, and the next in line.
6. A crash: the text is saved with the change.
7. Ivy and the worker miss each other: one lock for each evening.
8. Everyone searching: a sheet for each evening, written when it changes.
9. The front door: one page for both.
10. Lin doesn't come: a set wait, then Elena decides.
11. A mark: it waits, can be contested, and then counts.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A famous restaurant opens a new date {#new-date}

A famous restaurant opens a new evening at 10:00, and {{rush_taps}} land on it at once. They all need the same lock. At {{evening_rate}}, the last of them would wait {{rush_line_s}} to hear no.

{{figure: rush}}

Most of them don't need the lock. The evening fills within the first second or two, and the sheet then says so. From then on, the booking service refuses from the sheet, before it asks for the lock.

Until then, we cap how many requests may wait for one evening, say a few hundred. The rest are told at once to try again in a moment, so one evening can't use up the service.

A fairer choice is a draw. Take requests for the first five minutes, put them in a random order, and book them one after another. Then a slow phone has the same chance as a fast one.

### A meal that runs long {#runs-long}

Raj's time at Table 1 ended at 19:30. The next half hour was free, so Elena gave it to him. Now it's 20:00, Raj wants one more, and Ben is due there. The page refuses, because Ben has that row.

{{figure: runs-long}}

That refusal is useful: it shows Elena who is in the way. Table 3 is free, since Lin didn't come. So she moves Ben there and gives Raj his half hour, in one transaction. Ben was promised a table for two at 20:00, not Table 1.

If no table is free, Ben waits. He's told how long, and it never counts against him.

### Counting tables without naming one {#count-tables}

Suppose every table seats four. Then we don't need to name one. Count the meals in each half hour, and take a booking while no half hour goes over the number of tables.

{{figure: count-tables}}

That's enough. Take the meals in order of start time, and give each one any table that's free. When a meal starts, the meals already sitting are fewer than the tables, so one is free for it.

It breaks once tables differ, or a party can't be moved. A count of free fours says nothing about a party of six. And if Elena has already seated people, the gaps left may be on two different tables.

Could the count go one over, to make up for people who don't come? An airline can guess how many of its hundreds won't. Marlow can't, with four tables: if everyone comes, a party with a booking has no seat. The task rules that out, so an empty table goes to the list or the door instead.

### Joined tables, and a kitchen with a limit {#house-rules}

A party of eight sits at Tables 3 and 4 pushed together. The booking takes the half hours of both tables in one transaction, so it gets both or neither. The restaurant lists which tables can join, and we try a pair only when no single table fits.

A kitchen may take only twelve new diners each half hour. That's a sum over several bookings, and no single row can refuse it. But each change reads the evening under its lock. So it can add up the diners who start then, and say no.

### The restaurant changes its floor {#floor-changes}

Table 4 has a broken leg, and Elena wants it out for Friday. Hana's six are booked on it. Taking it out is a change to the evening, so it locks the row and reads the page. It's refused, and Elena sees Hana's booking in the way.

No other table seats six. So Elena joins two others if they're free, or rings Hana. Once the table is clear, taking it out writes rows for it from opening to closing, and nobody can book it.

Closing early works the same way: refused until nothing stands past the new time. New turn times apply only to new bookings. Old ones keep the rows they have, so nobody's promise changes.

### One diner, two bookings {#same-diner}

Theo taps "book", loses the reply, and taps again. The app gives each booking an id before the first tap. The second tap carries the same id, so the service finds the booking and returns it.

Another diner books 19:00 at four restaurants, meaning to choose later. That's three empty tables. Use the trick from step 3: one row for each diner and half hour, never two alike. The second booking for 19:00 is refused.

That rule reaches across restaurants. While everything is in one database, the row is saved with the booking. If the data is ever split by restaurant, those rows live with the diner, in another database.

A booking then takes the diner's rows first, and gives them back if the table is refused. A crash between the two leaves rows for no booking, so they need an end time of their own.

### The restaurant loses its connection {#offline}

On Friday at 19:10 Marlow's connection drops, with people at the door. The tablet keeps a copy of tonight's page, and Elena goes on seating from it. But bookings still come in online.

Each time a tablet asks for changes, the search service notes the time in the cache. A small worker looks for restaurants that are open now, with a tablet silent for {{tablet_silent_min}}. It sets tonight's row to "door only", and then nothing is booked or offered online.

A tablet switched off in the afternoon stops nothing. And if the cache comes back empty, every tablet's {{tablet_silent_min}} start again.

{{figure: offline}}

When the tablet is back, it sends its changes in order. The page refuses any that clash, and Elena settles them. Then tonight opens online again.

### When the database fails, or fills up {#database-fails}

Lin's yes at 18:20 is worth nothing if the machine that saved it dies and the copy never had it. The copy would still show an open offer, and Table 3 could go to someone else.

So the database keeps two copies, and a change counts as saved only once either of them has it too. That adds a few milliseconds to each change, and one copy can die without stopping bookings.

When the main machine dies, the copy with the newest changes takes over, in under a minute. But the old machine may only be cut off, and still think it's in charge. So both copies stop following it before the switch. With no copy to confirm a change, it can't tell anyone yes.

Search still works from the sheets. A tap on "book" says "try again in a moment", and nobody is told yes until it's saved.

An offer's deadline may pass during the switch. A diner who tapped in time shouldn't lose the table for that. So after a switch, open offers get back the minutes that were lost, before the worker ends any.

One database is enough at {{peak_changes}}. If it ever isn't, split the data by restaurant. Every change to an evening stays on one database, and only the rule of one booking for each diner reaches across.
