## The question {#question}

Maya runs a bakery, and pays her staff with our payroll software. On Friday at 10:00 she emails us: "Payroll won't run". Other customers fill in a web form, or open a chat.

Design the support system behind all three. Every request should reach the right team, get one answer, and get it in time.

{{figure: question}}

Here's one problem to keep in mind. Two agents, Ben and Priya, click Maya's ticket in the same second. Ben gets it, and five minutes later his laptop dies. How do we make sure that Maya gets an answer, and only one?

Steps 5 to 7 answer that. To get there, we follow Maya's request from her email until it's solved. Each time it can get lost or stuck, we add a part.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How many requests, and how many agents? | About {{requests_day}}, and {{agents}}. When our own product breaks, far more arrive at once. |
| What do we promise a customer? | A first reply and a solution, each within a limit set by their plan and how bad the problem is. We count working hours. |
| Does time count while we wait for the customer? | No. Only the time the ticket is with us. |
| Do agents choose tickets, or are they handed out? | An agent presses "Take next", or clicks one on the team's list. A team lead can also hand one to somebody. |
| If Maya emails and then opens a chat, is that one customer? | Yes, when we can be sure it's her. |
| What does "no double answers" mean? | Two agents never answer the same ticket without knowing of each other. The same email arriving twice, very rarely, is fine. |

So we're building five things.

1. Any request becomes one ticket. A request we said we have is never lost, even if any one machine is.
2. Each ticket goes to the right team, and each team sees what to answer next.
3. One agent at a time holds a ticket. If that agent disappears, it's free again within {{hold_minutes}}, unless the agent asked to keep it.
4. A named person hears before a time limit is missed.
5. All that a customer wrote is in one place, whatever the channel.

Four things are out: a bot that answers, help pages, phone calls and reports.

## The numbers that matter {#numbers}

Three sizes decide something here. All rest on assumptions to agree on with your interviewer.

- In the busiest second, all this makes about {{peak_writes}}. One database takes about {{db_writes}}. So we use one database, and never split it.
- Screens read too. Agents' lists and open chats ask for news every few seconds, about {{peak_reads}}. Each is a small read through an index, a sorted copy of a few columns. One database takes about {{db_reads}} when they're this small.
- The messages add up to about {{history_year}} of text a year. That fits the same database for years. Only attached files, such as screenshots, go elsewhere.

So load isn't the hard part. A ticket lives for days, and passes from hand to hand. At each handover it can end up with nobody, or with two people. With everything in one database, each fix can be a small rule on one row.

{{all-numbers}}

## Step 1: Turn any request into a ticket {#one-shape}

Maya emails, Leo fills in the web form, and Rosa opens a chat. If each channel had its own inbox, agents would watch three lists. And a customer who emails, then chats, would have two half stories.

> Think first: Requests come by email, chat and a web form. What's the simplest way to give agents one list?

Give each channel its own small **channel adapter**: a piece of code that knows one channel, and turns whatever arrives there into the same few fields.

{{figure: three-doors@cards}}

In {{fig:three-doors}}, the three arrive in different shapes, and look the same after the adapters. The adapter passes the fields to a support server, and the server saves them in a database. There are two tables. `tickets` has one row for each request, and `messages` has one row for each message in it.

{{figure: ticket-rows}}

Maya's email becomes ticket 4812. Its state is *active*, which means that our side has work to do. Agents read one list: all the active tickets.

A reply goes back out through an adapter too. So the rest of the system never needs to know how an email works.

The cost is that shared fields hide what is special about a channel. A chat customer is sitting there, waiting. So we keep the channel on the row.

There's a gap already. The adapter hands Maya's email to our server. What if the server dies at that moment?

## Step 2: Save every request once {#save-once}

At 10:00 the mail provider, the company that receives our email, hands us Maya's message. We answer "got it", and then the server dies before it has saved anything. The provider won't send the email again. Maya's request is gone, and nobody knows.

{{figure: handover@gone}}

> Think first: The mail provider gives us Maya's email. When exactly may we tell it "got it"?

Say "got it" only after the ticket is saved. Until then, the sender still has the request, and tries again. The mail provider keeps the email. The form and the chat keep the text on the customer's screen.

But now one request can come twice. We may save it, and die before we answer. Then the same email comes back at 10:01, and it mustn't become a second ticket.

So every request carries an id that a repeat keeps, called an **idempotency key**. For an email, it's the sender's address and the id the email carries. The few emails without an id get one worked out from their whole content.

The form and the chat make one before their first try. The table allows each key once.

{{figure: handover@repeat}}

Now either crash is safe. If we die before saving, the copy at 10:01 makes the ticket. If we die after saving, the copy finds its key in the table, so we only answer "got it".

Comparing texts wouldn't work. Two customers can both write "Payroll won't run".

| Option | Verdict |
|---|---|
| Answer first, save after | Breaks: a crash between the two loses the request, and the sender has stopped trying |
| Put it on a message queue, a waiting line for messages, and save it from there | Works at a cost: the same rule moves one place earlier, and there's one more system to run, for {{peak_writes}} that the database takes easily |
| Save it with its key, then answer | Our pick |

The ticket, its message and its key are saved in one transaction: a group of writes that all happen, or none do. Attached files go into file storage before that, and the message's row points at them. Only then do we answer.

"Saved" must also mean on two machines, or losing the database would lose requests we said we had. So we run two standbys: copies of the database, ready to take over. Each save waits a few milliseconds until at least one standby has it too. If one dies, saves go on with the other.

If the main machine dies, the standby that is further ahead takes over. For the minute that takes, nobody gets "got it", and the form says "not sent yet".

Ticket 4812 is safe now. But it lies in one long list, with everyone else's.

## Step 3: Send each ticket to the right team {#route}

Maya's problem belongs to the Payroll team. If people read each request for a minute to choose the team, that would be the whole job of {{sorting_people}}.

> Think first: {{requests_day}} arrive. How does each one reach the right team, and what about one that fits no team?

Use a list of rules, written by the support managers and read from top to bottom. The first rule that fits sets the team and the priority. There are four priorities: Urgent, High, Normal and Low.

{{figure: rule-ladder@fits}}

In {{fig:rule-ladder}}, Maya's request passes the first rule and fits the second. Her email address finds her in our accounts list, and that says she's on the Business plan. So 4812 goes to Payroll, with priority High.

The last rule fits everything. It sends the ticket to **triage**, a small team that sorts what the rules couldn't. Without it, some tickets would have no team. Nobody would look at them, so they'd be saved and lost all the same.

The rules run while the ticket is being saved, in the same transaction. So there's never a saved ticket without a team.

| Option | Verdict |
|---|---|
| People read and sort every request | Works at a cost: it's right most often, and it's the whole job of {{sorting_people}} |
| A trained model picks the team | Works at a cost: it reads free text better, but it must learn from past tickets, and an unsure answer still goes to triage. It can come later, as one more rule |
| Rules in order, with triage last | Our pick |

Rules are sometimes wrong. An agent can then move the ticket to another team. Its time limit keeps running, so passing it on never buys time. After a second move it goes to triage, so two teams can't throw it back and forth.

The Payroll team now has its own list. Which ticket on it comes first?

## Step 4: Decide which ticket comes next {#due-first}

It's 10:05 on Friday. Four tickets are waiting for Payroll, and one agent is free. Each ticket takes about ten minutes.

| Ticket | Priority | Came in | Reply promised within | So it's due at |
|---|---|---|---|---|
| Rosa: staff paid twice | Urgent | 10:05 | 15 minutes | 10:20 |
| Maya: payroll won't run | High | 10:00 | 1 hour | 11:00 |
| Leo: where's my payslip? | Normal | 9:30 | 4 hours | 13:30 |
| Tom: change our logo | Low | Thursday 10:30 | 1 working day | Friday 10:30 |

Sort them by priority, and Tom comes last. His turn starts at 10:35, five minutes too late. On a busy day, each new High ticket goes in front of him, so his turn may never come.

> Think first: The Payroll list has Urgent, High, Normal and Low tickets. In what order should agents take them?

Turn the priority into a time. The time we promised, by plan and priority, is a **service level agreement**, or SLA. Maya's plan promises a High ticket a first reply within an hour, so 4812 is due at 11:00. We save that on the ticket, and the list shows the soonest due first.

{{figure: list-order@by-due}}

{{fig:list-order}} runs the same four tickets both ways. By due time, Tom goes second, and nobody is late. A Low ticket starts far down the list, and rises by itself as its time comes near.

| Option | Verdict |
|---|---|
| Oldest first | Breaks: Rosa's staff were paid twice, and she waits behind every small question from the morning |
| Highest priority first | Breaks: while High tickets keep coming, Tom is never next |
| Soonest due first, with Urgent ahead of all | Our pick |

Why keep Urgent ahead? On a very busy day, late tickets pile up at the top. Their due times have passed, so a new Urgent one would wait behind them all.

So Urgent tickets have a list of their own, which agents empty first. That works only while few tickets are Urgent.

By 10:10, two more agents have taken Rosa's ticket and Tom's. Maya's is now at the top of every Payroll agent's screen.

## Step 5: Let only one agent take a ticket {#one-agent}

At 10:10 Ben and Priya both click 4812. For each of them, the server reads "nobody has it", and then writes a name. Both reads came before the first write. So both agents see the ticket as theirs, and Maya is about to get two different answers.

{{figure: two-clicks}}

> Think first: Ben and Priya click the same ticket in the same second. How do we make sure only one of them gets it?

Make the check and the write one step. We call the agent who has a ticket its holder. The server sends one **conditional update**, a write that checks its condition and changes the row together.

```sql
UPDATE tickets SET holder = 'Ben'           -- the write
WHERE id = 4812 AND state = 'active'
  AND holder IS NULL;                       -- the check: nobody has it
```

The database runs two updates of the same row one after the other. The first one finds the row free, and changes it. The second finds it taken, and changes nothing.

{{figure: one-step}}

In {{fig:one-step}}, Priya's update came second and changed no row, so her screen says "Ben has it", and offers the next ticket. "Take next" runs the same update on the first free ticket of the list. If another agent is taking that one, it moves on to the next.

| Option | Verdict |
|---|---|
| Read the holder, then write it | Breaks: two reads can both come before the first write |
| Keep each team's tickets on a message queue, such as SQS | Works at a cost: it gives each ticket to one agent, but it can't show the list, or sort it by due time. We'd need the table anyway |
| One conditional update on the ticket's row | Our pick |

Agents' screens can be a few seconds old, so some clicks come too late. The update decides, never the screen.

Ben has 4812, and it has left the list. At 10:15 his laptop dies. Who sees the ticket now?

## Step 6: Free a ticket when its agent is gone {#agent-gone}

Nobody sees it. The ticket says "Ben", so no one else can take it. Ben is looking for a charger, and Maya's reply is due at 11:00.

> Think first: Ben took the ticket and then disappeared. How does it get back on the list without anybody noticing first?

Give him the ticket for a limited time. A **lease** is a hold that ends by itself, and Ben's lasts {{hold_minutes}}. While he works on the ticket, his page renews it every minute. When his laptop dies, the renewals stop, and the lease runs out.

{{figure: lease-line@ends}}

{{fig:lease-line}} shows it. The last renewal was at 10:15, so the lease ends at 10:20, and 4812 is on the list again. Priya takes it at 10:22, with 38 minutes left to answer Maya.

No clean-up job has to run. The list includes tickets whose lease has ended, and the update from step 5 gets one more way to succeed.

```sql
UPDATE tickets
SET holder = 'Priya', lease_ends = now() + INTERVAL '5 minutes'
WHERE id = 4812 AND state = 'active'
  AND (holder IS NULL OR lease_ends < now());
```

`now()` is the database's clock. So one clock decides, never a laptop's.

| Option | Verdict |
|---|---|
| Free it when Ben's connection drops | Breaks: a train tunnel drops it while he still works, and a laptop left open at lunch never does |
| Let the team lead free it by hand | Works at a cost: the ticket waits until somebody notices |
| A lease that active work renews | Our pick |

Why {{hold_minutes}}? With a much shorter lease, a slow connection would take a ticket from an agent at work. With a much longer one, an Urgent ticket, due in 15 minutes, would be lost with the laptop.

An open page alone must not renew, or a lunch break would hold the ticket for an hour. So the page renews only after some typing or clicking, and asks "Still on this?" before the lease ends. An agent testing the problem elsewhere can say "keep it for 30 minutes". That's the one exception to our promise, and an Urgent ticket can't be kept.

Then Ben finds his charger. His page opens where he left it, with a half-written reply and a Send button.

## Step 7: Refuse a reply from an agent who lost it {#late-reply}

Priya has 4812 now, and at 10:40 she writes to Maya. At 10:45 Ben presses Send. His page still believes the ticket is his. Maya gets two answers, and they disagree.

> Think first: Ben's hold ended, Priya answered, and now Ben presses Send. How does the server know to refuse?

Number the takes. Each time a ticket is taken, its take number goes up by one, in the same update. Ben got 1, and Priya got 2. A page sends its number with every renewal and reply, and the server saves a reply only if the ticket still has that number.

{{figure: take-numbers@refused}}

In {{fig:take-numbers}}, Priya's reply carries 2, and the ticket says 2, so it's saved. Ben's carries 1, so nothing is saved for Maya. A number used this way is a **fencing token**: it keeps out a holder from before.

The check and the save are one transaction again, or someone could take the ticket in between.

Asking "is the holder still Ben?" isn't enough. Say Ben loses the ticket, and later takes it again in a new page. The holder is Ben once more. So his old page would pass too, with a reply from before Priya's.

What if Ben had come back at 10:21? His lease had ended, but nobody had taken the ticket. The number would still be 1, so his reply would be saved.

A move to another team also clears the holder and raises the number, so an old page is refused after that too.

There's one repeat the number doesn't catch. If Priya presses Send twice, or her page tries again after a lost answer, both copies carry 2. So each draft also has its own idempotency key, as in step 2. It's saved in the same transaction, and the second copy is dropped.

The cost is that Ben wrote for nothing. We keep his text as a draft for the team, and show him Priya's answer.

Priya's reply is saved. But saved isn't the same as sent.

## Step 8: Make sure a saved reply is sent {#send-reply}

The server saves Priya's reply, and marks the ticket *waiting*: we're waiting for Maya. Then it dies, before the email leaves. We wait for Maya, and Maya waits for us. Nobody will notice for days.

{{figure: not-sent@dies-between}}

> Think first: The reply is saved, and the server dies before the email leaves. How does Maya still get it?

Save the reply together with a mark that says "not sent yet". Both go in one transaction. The same transaction makes the ticket waiting, and clears the holder and the lease. So Priya's hold ends as her reply is saved.

Separate workers, called senders, look for that mark. A sender takes a row, hands the email to the mail provider, and marks it sent once the provider says "got it".

{{figure: not-sent@marked}}

If the server dies now, a sender still finds the mark. Rows like these, waiting in our own database to be sent, are a **transactional outbox**.

Two senders are always running, and they mustn't both take the same row. So a sender first claims the row for a minute, with one conditional update. If it dies, the claim ends, and the other one takes the row.

A slow sender mustn't still be sending when the other one starts. So it gives up on the provider after 20 seconds, well before its claim ends.

Sending before saving doesn't work. A crash after sending would leave no trace of the reply, and the next agent would answer Maya again. Sending inside the transaction doesn't work either, since an email can't be taken back when the transaction fails.

There's one crash left. A sender can send the email, and die before it marks the row, so the email goes out again.

We give the provider the message's id, and a provider that checks ids drops the copy. With one that doesn't, Maya may get the same email twice, very rarely. We prefer that to none.

If the provider is down, the senders keep trying, with longer and longer gaps. The ticket shows "not sent yet", and after ten minutes an alarm tells our engineers. An email that can't be delivered comes back to us, and makes the ticket active again, with a note.

Maya reads the email on her phone. But she answers in the app's chat.

## Step 9: Keep a customer's messages together {#one-history}

At 14:10 Maya writes in the chat: "Here is the file." She gives no ticket number. As a new request, it would go to an agent who has no idea what file she means. And 4812 would still wait for her.

> Think first: Maya answers our email in the app's chat. How does her message find ticket 4812?

> Know first: A customer can reach us in many ways. Our accounts list has one row for Maya, and with it her email address and her login. So every channel leads to the same Maya. Step 3 used this list to find her plan.

Every ticket carries its customer. So one query gives all of Maya's tickets, newest first, from every channel. That's her history. What's left is to put each new message on the right ticket.

{{figure: find-maya@joined}}

When she answers by email, it's easy. We sent our email from an address made for 4812, with a random code in it that nobody can guess. Her answer goes to that address, so the code finds the ticket.

A chat has no such address, so we ask her. As {{fig:find-maya}} shows, her login finds Maya, and Maya has one ticket that isn't solved. The chat shows it: "Is this about Payroll won't run?" She says yes, and her message joins 4812. If she says no, it becomes a new ticket.

Two shortcuts fail here. We could look for a ticket number in the text, but anyone could type one, and write on a stranger's ticket. We could add each message to her latest ticket, but a new problem would then hide inside an old one.

Her answer makes 4812 active again, and puts it back on Payroll's list. The list shows that Priya worked on it last. If she's away, anyone can take it, and read the whole story. An out-of-office reply from Maya's mailbox does none of this, as Go deeper shows.

But who is really writing? The sender's address on an email is easy to fake, so it proves nothing. A login proves it, and so does clicking a link in a mail we sent. Until then we take the message, but show the sender none of Maya's old ones.

It's 14:10 now, and the ticket came in at 10:00. How much of that time do we answer for?

## Step 10: Stop the clock while the customer has it {#stop-clock}

We promised Maya two things: a first reply within an hour, and a solution within 8 working hours. Priya's reply kept the first. But from 10:40 until Maya wrote back, we could only wait. And at 17:00 on Friday, the team goes home until Monday.

{{figure: clock-bands@days}}

> Think first: The ticket opened at 10:00 on Friday, and Maya kept us waiting until 14:10. When are the 8 working hours over?

Keep the time left, not only the due time. When Priya's question is saved, the same transaction works out how much working time is left. It saves that, and clears the due time. When Maya answers, we count the time left forward through our working hours, and save a new due time.

{{figure: clock-bands@counted}}

Here's the count for 4812.

1. From 10:00 to 10:40, 40 minutes pass, so 7 h 20 min are left.
2. Maya has it until 14:10. Nothing counts.
3. From 14:10 to 17:00, 2 h 50 min pass, so 4 h 30 min are left.
4. Monday starts at 9:00, so the ticket is due at 13:30.

| Option | Verdict |
|---|---|
| One fixed due time, set when the ticket opens | Breaks: Maya's hours and the weekend count against us, so tickets are late that nobody could have solved |
| Add a minute to every running ticket, each minute | Works at a cost: every active ticket is written every minute, and a stopped job loses time |
| Save the time left when it stops, and work out the due time when it starts | Our pick |

The list still sorts by one due time. It's the first reply's until that is sent, and then the solution's.

Not every message hands the ticket to Maya. So Priya has two buttons. "Send and wait" is for when it's Maya's turn, and stops the clock. "Send" is for news such as "we're looking into it", and leaves the clock running and the ticket with Priya.

The buttons can't stop an agent from pressing "Send and wait" just to win time. But a wait only pauses the clock. Maya's answer goes on from the same time left, never from a new 8 hours. And each wait is saved with its message, so the team lead sees which tickets are sent to waiting again and again.

When a manager adds a holiday, a job works out the due times of open tickets again.

Now the due time is right. But a list only helps the people who look at it.

## Step 11: Tell a lead before time runs out {#escalate}

Late on Friday, Priya looks at Maya's file. She can't solve it, so she puts the ticket back with a note. On Monday, two more agents do the same. Everyone was honest, and at 13:30 the ticket will be late.

{{figure: monday@put-back}}

> Think first: Three agents opened the ticket and put it back. Who makes sure somebody hears before 13:30, and what if that machine restarts?

Give every open ticket a next check: a time when we look at it again. Open means active or waiting.

The first check comes when a quarter of the limit is left. For Maya's first reply, due within an hour, that was 15 minutes before, at 10:45. Priya's reply at 10:40 came sooner, so from then on the check is for the solution. Its limit is 8 hours, so the check comes two working hours before 13:30: Monday at 11:30.

Two deadline workers ask the database every {{scan_seconds}} which checks have passed. For each ticket, one transaction does three things.

1. It names the team lead, Omar, as responsible.
2. It saves a message to him in the outbox.
3. It moves the next check to 13:30, when the ticket is due.

{{figure: monday@check}}

Omar hears at 11:30. He gives 4812 to someone who knows bank files, and it's solved at 12:40. Solving moves the next check from 13:30 to a week ahead, when the ticket will be closed.

If it were still active at 13:30, Omar's manager would hear, and again every two working hours until it's solved.

A waiting ticket has a next check too. After three days without an answer, Maya gets a reminder. After a week, we mark the ticket solved and tell her. So every ticket has a next check until it's closed.

| Option | Verdict |
|---|---|
| A timer in a server's memory for each ticket | Breaks: a restart forgets them all |
| A delayed message for each due time | Works at a cost: every reply moves the time, so old messages keep arriving, and each must be checked against the ticket |
| A next check on the ticket's row, and workers that look for it | Our pick |

Why does Omar get one message, when two workers look? The update applies only if the next check is still the time the worker read. The first worker moves it, so the second changes nothing.

A warning can come {{scan_seconds}} late, and that's fine even for a 15-minute limit. If both workers are down, the checks are late but not lost, since they're on the rows. A separate alarm tells our engineers when one is five minutes overdue.

Many tickets can pass their check at once. Each one saves its own message, and the sender puts all of Omar's unsent warnings into one.

## The final design {#final}

Here's the whole system.

{{figure: map}}

One sentence sums it up. Every open ticket is in exactly one known place (a team's list, one agent, or waiting for the customer), never held by two agents, and always has a next check. {{fig:holders}} shows where Maya's ticket was on Friday.

{{figure: holders}}

Two flows run through it. The first is a normal request, Leo's, from the form to the reply.

{{figure: flow-request}}

The second is Leo's answer, and then a warning.

{{figure: flow-answer}}

Here's what is kept.

{{figure: stores}}

Any server or worker can die, because none of them keeps anything. What matters is in the database, and on a standby.

## In the interview {#interview}

Spend your time on the handovers. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope: the channels, the promises, what "no double answers" means, and why one database is enough |
| 11 | Steps 1 to 4: one shape, saved once, the right team, the right order |
| 14 | Steps 5 to 8: two clicks, a dead laptop, a late reply, a reply that was saved but not sent |
| 9 | Steps 9 to 11: one history, the clock, the warning |
| 5 | One question from Go deeper |

Expect a push on one of these. Each is answered under Go deeper.

- Our product goes down, and thousands write at once. What do agents see?
- How is a live chat different from an email?
- An out-of-office reply answers our automatic mail. What happens?
- What if an email never becomes a ticket at all?
- Maya writes again while Priya is typing. What then?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one request, and fixed each place where it got lost or stuck.

1. Three channels: an adapter for each, and one table.
2. A crash before saving: save first, then answer, and know a repeat by its key.
3. No team: rules in order, with triage last.
4. A Low ticket that never gets its turn: sort by due time.
5. Two clicks: check and write in one step.
6. A dead laptop: a hold that ends by itself.
7. An old page: a number that goes up with each take.
8. Saved but not sent: a mark in our own database, and senders that look for it.
9. A chat with no ticket number: find the customer, then ask which ticket.
10. Hours that aren't ours: save the time left.
11. A ticket everyone puts back: a next check, and a person who hears.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### After a ticket is solved {#after-solved}

A ticket has four states, and only certain moves between them. A fixed list like this is a **state machine**.

{{figure: ticket-states@after}}

Solving a ticket stops its clock, saves the time left, and sets the next check a week ahead. Maya gets an email that says so. If she writes back "it's broken again", the ticket becomes active, with the time it had left. So solving a ticket too early buys nothing.

When that check passes, a deadline worker closes the ticket, and it never opens again. If Maya answers that old email months later, we make a new ticket, and link it to the old one. It gets a fresh limit, and the agent can still read what happened.

Each move is one conditional update that names the state it expects. Say Maya's answer arrives in the same second as "solved". If it comes second, it finds the ticket solved, and makes it active. If it comes first, the agent's page hasn't seen it, so the server asks before it solves.

### One outage, thousands of tickets {#flood}

Our login breaks, and thousands of customers write within minutes. Saving them is fine, since one database has plenty of room. But agents would answer the same question thousands of times.

{{figure: flood@parent}}

A lead makes one parent ticket, "login is down". A search finds the last hour's tickets that mention login, and links them to it. A new rule links those still to come.

A linked ticket names its parent, so the team's list and the deadline workers skip it. Linking also clears its holder and raises its take number, so no agent can still answer it alone. The first reply goes out at once: "We know, and we're on it".

When login works again, the lead writes one answer on the parent. The server marks each linked ticket solved, and saves its answer in the outbox. The senders work through them as fast as the mail provider allows. Ordinary replies go first.

A customer who writes back "still broken" is unlinked, and goes on the list.

Warnings follow the parent, so Omar hears about one problem, not thousands.

### A customer waiting in a live chat {#live-chat}

A chat is still a ticket, but its first reply is due within a minute or two. So chats have their own list and their own agents.

The warning from step 11 is too slow here. A quarter of a minute is 15 seconds, and the workers look every {{scan_seconds}}. So a chat's first check comes when half the limit is left, the workers look at chats every five seconds, and the warning shows on the lead's screen.

The customer's page and the agent's page each keep a connection open to a server. A message is saved first, as in step 2. Then the server that saved it sends a hint to the server that holds the other page's connection. A lost hint loses nothing, since each page also asks every few seconds for messages newer than its last one.

One agent can hold three or four chats, each with its own lease. If Maya closes the window, our next reply goes to her by email.

### Emails that aren't requests {#mail-loop}

Many support systems answer each new email with "We have your request". Say Maya is on holiday, and her mailbox answers that with an automatic reply. We answer that too, and her mailbox answers again.

{{figure: mail-loop@stop}}

Automatic mail says so in its headers, the lines of an email that people don't see. So the email adapter passes that mark on, and we never answer such a message. Our own automatic mail carries it too.

The message is added to its ticket, but changes neither the state nor the clock. Say her mailbox answers Priya's question with "I'm on holiday". The ticket stays waiting, since Maya hasn't answered. A solved ticket stays solved.

Only a mail that says ours couldn't be delivered makes the ticket active, as in step 8.

Some systems leave the mark out. Then the ticket does come back, and an agent sees why. To stop a loop, we also send at most one automatic mail an hour to any address.

We put spam aside rather than delete it. Triage looks through it, since it can hold a real customer.

### Finding an email we never saved {#missed-email}

Step 2 relies on the mail provider trying again. It stops after a few days. And our adapter can have a bug that refuses one odd email each time, until the provider gives up.

So we check from the other side. Every hour, a job lists the emails the provider received in the last week, and compares their keys with ours. Any that's missing is fetched and saved.

An email that the adapter can't read still becomes a ticket. We save it as it is, and a person in triage reads it.

### Two tickets, or two customers, that are one {#same-person}

Maya emails twice about one problem, with different words. The keys differ, so there are two tickets. An agent who sees both can merge them.

We don't move any rows. The second ticket gets a field that says "merged into 4812", and its messages show inside 4812. As in an outage, the list skips it, and an old page can't answer it. To undo a wrong merge, we empty that field.

Two customer rows for one person work the same way. Say Maya wrote from her private address, and later proves that it's hers. Then one row points at the other, and her history shows both. A matching name is no proof, and a wrong guess could show one person's payroll to another.

### Maya writes while Priya is typing {#new-message}

Priya writes "please send the file". Before she presses Send, the file arrives. The ticket is still hers and her number matches, so nothing stops her reply.

So the reply also carries the number of the last message on her screen. If the ticket has a newer one, the server doesn't save the reply yet. It shows Priya the new message, and asks "Send anyway?"

That's a question, not a refusal. The new message may only say "thanks", and Priya can judge that.

### When one database isn't enough {#grow}

Search strains it first. Agents look for words in old tickets, and that's slow work for the main database. So we fill a search index from it: a separate store that finds text by its words. It's a few seconds behind, so the list and the takes always use the main database.

After a few years, most rows belong to closed tickets that nobody opens. We move their messages to cheaper storage, and keep the ticket's own row. So Maya's history still lists every ticket.

If one database really runs out, split by customer. Each rule in this story still works on one row in one database. But a team's list now spans several. Each gives its soonest due tickets, and the server merges them.
