## The question {#question}

A company has thousands of apps, data stores and cloud resources. One system must decide who may use what, and answer each app in a few milliseconds. A departing employee must be shut out everywhere at once. And every answer must be explained to an auditor months later.

{{figure: question}}

We'll follow one employee. Priya joins Support, whose people issue refunds in an app called Refunds. In March she moves to Finance, whose people approve them. On a Friday in June, at 17:00, she leaves.

Keep one problem in mind. Two seconds before she leaves, the network cable to one machine running Refunds is cut. That machine never hears that she has gone, so how do we stop her there? Step 8 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we handle signing in? | No. Another system proves who someone is. You get an id you can trust. |
| Where does the news of a joiner, a move or a leaver come from? | The HR system. In an urgent case, the security desk can cut someone off by hand. |
| How fast must a removal reach every app? | About a second normally. For money or customer data in our own apps, at most {{promise_s}} after you save it, whatever is broken. |
| How much may checks slow an app? | One click can set off ten checks, one after another. Together they may add {{click_budget}}. |
| What if the access system is down? | Everyday reading goes on for {{calm_min}}. Anything touching money or customer data stops. |
| Do all the apps ask us? | Ours do. A few hundred bought apps keep their own accounts, and may take a few minutes. A database can't ask us about each query. There, a fault may delay a removal by up to {{key_min}}. |
| May a record of an answer be lost when a machine dies? | Never one that allowed something with money or customer data. For everyday reading, the last few seconds may go. |

So the system holds the rules in one place, and answers each app before it acts. It carries every change to every app. And it keeps a record of each answer, with the reason, that nobody can edit.

We're not building sign-in, customers' accounts, or a way to spot odd behaviour. Nor do we keep a list of people for each document: an app that shares files does that itself.

## The numbers that matter {#numbers}

There are {{people}}, and {{apps}} that the company wrote itself. Four sums decide something.

- **{{click_wait}}**, if each of a click's ten checks is a trip to a central service. We have {{click_budget}}. So answers must come from beside the app. That's step 6.
- **{{access_bytes}}** holds every access rule in the company. One machine's memory takes that easily, so we can copy the rules themselves. That's step 6 too.
- **{{busy_changes}}**, in working hours. Changes are rare, so one ordered list can hold them all. That's step 7.
- **{{log_day_bytes}}** of records every day, kept for years and never changed. So they belong in files, not in a database. That's step 12.

These rest on assumptions, and so do the limits we choose.

{{all-numbers}}

## Step 1: Decide who may open what {#one-list}

Today each app keeps its own list of users. To see what Priya can open, somebody must look in every app. On her last day, somebody must edit every one.

> Think first: Every app has its own user list. What's the smallest change that lets us answer "what can Priya open?"

Keep one list for the whole company, in one database we call the access store. A row is a **grant**: a person, an action, and the thing it's done to. A small access service sits in front of it.

{{figure: grant-rows}}

Before Refunds approves anything, it asks the access service one question: may Priya approve in Refunds? The service looks for a row.

```sql
-- may Priya approve in Refunds?
SELECT 1 FROM grants
WHERE person = 'Priya' AND action = 'approve' AND thing = 'Refunds';
```

A row means yes, and no row means no. In {{fig:grant-rows}} Priya may view and issue, and nothing says approve, so she's refused.

This is **default deny**: anything nobody has allowed is refused. With a list of what people may *not* do, a new app that nobody had listed yet would be open to everyone.

We only answer. Refunds must obey, because it alone can stop the action.

The cost is that every app must be changed to ask. It must ask on its server, where a user can't skip the question. And there's one row for each person and each thing, which somebody has to type.

## Step 2: Give a new hire her team's access {#first-day}

Priya joins Support. She needs the same {{team_things}} as everyone in the team. Her manager types a row for each, and forgets one.

> Think first: Priya needs the same things as everyone else in Support. How do we stop typing them for each new hire?

Put a **group** between people and grants. Priya is a member of Support, and the grants name Support. Adding her is one row, and she has everything the team has.

{{figure: people-things@between}}

Support has {{team_people}}. Without the group, the team takes {{team_rows}}. With it, there's one row for each person and one for each thing: {{team_links}}. One new thing for Support is one new row.

A check now takes two hops. Which groups is Priya in? Does any of them have a grant for this? A grant may still name one person, for the rare case that fits no group.

The cost is that one row now does more. Add one person to the wrong group, and they get everything it has.

## Step 3: Change what a job may do, once {#new-action}

Refunds adds a new action: attaching a receipt. Everyone who issues refunds needs it. Three groups do that, so three people must each remember to add a grant.

> Think first: Refunds adds a new action, and three groups need it. Where should that be written down, so that it's written once?

Name the job. A **role** is a named set of actions, such as Refund handler. The people who own the app write it, since they know what each action does. {{fig:access-path}} shows the three groups holding that one role.

{{figure: access-path@role}}

Refunds has two roles. Refund handler is view and issue. Refund approver is view and approve. Support holds the first, and Finance holds the second.

So a grant now says who (a group), as what (a role), and where (Refunds). Attaching a receipt is added to Refund handler once, and all three groups have it. This is **role-based access control**, or RBAC.

One company-wide role for each job, covering every app, looks simpler. But its author would have to know every app, and each team that differs a little would need another.

Groups say who people are, and roles say what a job needs. Each can change without the other.

The cost is that one edit reaches everyone who holds the role. So before a role is saved, its owner sees how many people would gain what.

## Step 4: Take old access away when she moves {#team-move}

In March, Priya moves to Finance. Her new manager adds her to Finance on day one. Nobody takes her out of Support. Now she can issue a refund and approve it herself.

> Think first: Priya moves to Finance. Her new access arrives on day one. Who takes the old access away?

Missing access gets noticed, because someone can't work. Leftover access doesn't, because nothing stops working. So we can't rely on anyone to remember it.

Instead, work out who is in a team from one fact: the team on each person's HR record. When HR changes Priya's team, one change takes her out of Support and puts her in Finance. The HR record is the **source of truth**, the one record that decides a fact. Nobody edits a team's group by hand.

{{figure: team-change@from-record}}

Anything her team doesn't give her is an *extra*, such as a place in a project group. The thing's owner approves it, and it has an end date.

| Option | Verdict |
|---|---|
| Ask her old manager to remove her | Breaks: nothing goes wrong on the day it's forgotten |
| Review everyone's access each quarter | Works at a cost: leftovers live for up to three months. We do it too, to catch what slips through |
| Work out the team from the HR record | Our pick |

The cost: a move takes away only what her old team gave her, so her extras stay until they end. And a mistake in the HR data is now a mistake in access. If one HR import would move an unusually large share of people, we hold those moves until a person has looked.

Moving swaps one group for another. Leaving must end everything, extras included, and it can't wait for an end date.

## Step 5: Shut everything off with one change {#last-day}

It's Friday, 17:00, and Priya leaves. Her HR record takes her out of Finance. But she's still in two project groups, and has a grant in her own name. At 17:01, a colleague who hasn't heard adds her to one more group.

> Think first: Priya has a team, two project groups and a grant in her own name. How do we shut off all of it in one go?

Don't hunt for every path. Give each person a **status**, active or left, and make it the first thing every check reads. If Priya has left, the answer is no, whatever else she has. {{fig:every-path}} puts that one gate in front of every way in.

{{figure: every-path@status}}

Leaving is then one change to one row, so it can't be half done. The row added at 17:01 changes nothing.

The security desk can't always wait for HR. It has a button that puts a hold on a person, and a hold is read as "left". Only a named person on the desk can lift it.

Deleting all her rows instead is riskier: one missed is a way in, and one added later lets her back. Blocking only her sign-in isn't enough. She's signed in already, and an app doesn't ask her to sign in again until that session ends.

A tidy-up job deletes her memberships and her own grants later. If she's hired again before it has run, it runs first, and only then does her status become active. Otherwise her old access would come back with her.

The cost is that one wrong click shuts a person out of everything. Undoing it is one change too.

A message from HR can be late or lost. So each night we compare our people with all of HR's. That can mark someone as left, but it never lifts a hold, since HR may not know about it yet.

Leavers are never held back, even in a large HR import. A wrong cut-off can be undone, and a late one can't. If an import has unusually many, the desk is called at once and can undo it as a whole.

The rules are right now, but every check is still a trip to one place.

## Step 6: Keep the checks from slowing every click {#beside-app}

One click in Refunds passes through several services, and each asks its own question. That can be ten checks, one after another. Our apps run in several data centres, which are buildings full of machines. The access service is in only one. So a question there and back, a trip, can take {{trip_ms}}.

> Think first: Ten checks in one click, one after another, and {{click_budget}} for all of them. Where does the answer have to be?

Ten trips take {{click_wait}}, five times what we have. We can't send all ten together, since each service asks only when the click reaches it. And if the access service stops, every app stops too.

So bring the rules to the app. An **access agent**, a small helper program, runs on the same machine as each running copy of an app. It holds in memory the part of the rules its app needs: the grants on Refunds, the roles they name, and who is in those groups.

Refunds asks the agent, and nothing leaves the machine. Ten answers now take about {{local_wait}}, as {{fig:click-checks}} shows.

{{figure: click-checks@beside}}

| Option | Verdict |
|---|---|
| More central servers | Works at a cost: each check is still a trip, and ten still add up |
| An access service in each data centre | Works at a cost: ten trips of {{near_ms}} take all {{near_wait}} we have. With a looser limit it's a fair choice, with fewer copies to look after |
| Remember each answer beside the app for five minutes | Works at a cost: the first question still makes the trip, and an old yes stays yes for five minutes |
| Write her permissions into her sign-in token | Works at a cost: a signed token says the same until it runs out. To keep our promise it must run out in under {{promise_s}}. So everyone fetches new ones all day, and every app stops when sign-in does |
| Keep a copy of the rules beside each app | Our pick |

A copy like this, kept from an original somewhere else, is a **replica**. It holds rules, not old answers, so the first question about someone is as fast as the next. It works because the rules are small: {{access_bytes}} for the whole company, and far less for one app.

If the agent itself crashes, Refunds gets no answer, so it does nothing. The machine starts the agent again within seconds.

The cost is {{agents}}, each with a copy that's right only as of the moment it was made. For now, an agent loads its copy once, when it starts. Rules change after that.

## Step 7: Tell every copy about a change {#tell-agents}

Play Priya's last Friday again, now with copies. At 17:00 the store says she has left. The agent beside Refunds loaded its copy that morning. It says yes, she may approve.

> Think first: The store says Priya has left. Thousands of copies still say yes. How does each one hear, and how does it know it missed nothing?

Give every change the next number, in one list that only grows. This is the **change log**. Priya's leaving is change 8,412. Saving a change and adding it to the log happen together, or not at all.

**Feed servers**, machines of ours that sit between the log and the agents, read each new change. They push it to the agents over connections that stay open, so it arrives in about a second. An agent applies changes strictly in order, and remembers the last number.

{{figure: numbered-changes@gap}}

In {{fig:numbered-changes}} the agent has 8,411 and is handed 8,413. So it knows that one is missing, and asks for it before it applies any more. After a break, it asks for everything since its last number.

| Option | Verdict |
|---|---|
| Each agent asks for news every minute | Works at a cost: simple, but every removal is up to a minute late |
| Broadcast "forget Priya" to every agent | Breaks: an agent that was restarting misses it, and nothing ever tells it so |
| Push a numbered log of changes | Our pick |

One log is enough: even in working hours we see only {{busy_changes}}. A reorganisation can bring thousands at once. We save those in small batches with gaps between, so a removal never waits behind them all.

An agent holds only its app's part of the rules. A feed server holds all of them, so it picks out what each agent needs.

- A change that doesn't concern the app still sends its number, so a gap always means a loss.
- A person's status goes to every agent. Any app may be asked about anyone, and this is the change that matters most.
- When a grant names a group that's new to this app, the feed server sends the group's members along with it.

A new agent starts in much the same way. It loads a copy marked with the number it's good up to, and follows the log from there.

The cost is {{agents}}, each with a connection that stays open. We spread them over several feed servers, so losing one is only a reconnect.

An agent learns that it missed something when the next message arrives. What if no message arrives?

## Step 8: Stop a copy that has stopped hearing {#cut-off}

At 16:59:58, the network to one Refunds machine is cut. Priya leaves at 17:00:00. The agent there hears nothing. To the agent, that looks the same as a quiet afternoon, so it keeps saying yes.

> Think first: One machine's network is cut two seconds before Priya leaves. Its copy says yes. We can't reach it. What can we do?

{{figure: cut-cable@cut}}

We can't tell it anything. Nor will it notice a closed connection: a cut cable can leave one looking open for minutes.

So make silence mean something. Every {{beat_s}}, the agent asks the store, through its feed server, "what's your last change?" The answer is one number. A small message like this, sent on a regular beat, is a **heartbeat**. We'll call it a beat.

If a beat's number is ahead of the agent's, the agent fetches the missing changes before it counts that beat. So an agent that counts a beat has every change saved before it asked.

Now the rule: once {{trust_s}} have passed since the agent asked for its newest beat, it stops answering from its copy.

{{figure: cut-cable@stops}}

The agent asked at 16:59:56, and a beat came back. Later asks get no reply. Priya leaves at 17:00:00, and the agent never hears. But at 17:00:16 its newest beat is {{trust_s}} old, and it stops.

This holds for any change. If an agent hasn't got Priya's change, it asked for its newest beat before that change was saved. So it stops at most {{trust_s}} after the change. The rest of the {{promise_s}} is for a check already under way.

The agent then looks for another feed server. Until it finds one, Refunds tells the user "we can't check your access right now", which is not the same as "no".

Why must the agent ask? The store could send beats unasked, each stamped with the time. But say a beat arrives half a minute late, on a machine whose clock is half a minute slow. It looks brand new.

Counting from the ask needs no clock at all. The agent uses its machine's own counter, which only runs forward and can't be set back. A slow network only makes a beat look older than it is, and that's the safe way to be wrong.

With thousands of agents, the store can't answer each one. So a feed server gathers its agents' asks and sends the store one for all of them, every second.

The asks could fetch the changes too, with no pushing. That keeps the promise, but every removal would wait for the next ask.

A copy has now either heard, or stopped. The cost is that a harmless network fault now stops Refunds on that machine within {{trust_s}}, even when nobody has left.

## Step 9: Keep working when the store is down {#centre-down}

The store goes down for ten minutes, so no ask gets a beat. Within {{trust_s}} every agent has stopped. Nobody in the company can open anything, not even the staff Handbook.

> Think first: The store is down, so every agent goes quiet in {{trust_s}}. Should the whole company stop?

We agreed that everyday reading goes on. But an agent can't tell a dead store from a cut cable, since both are silence. So don't guess the cause. Ask what a wrong yes would cost.

The owner of an app marks each action as *sensitive* or *everyday*. An action nobody has marked counts as sensitive.

- Approving a refund is sensitive. It stops after {{trust_s}}. To stop when we can't check is to **fail closed**.
- Reading the Handbook is everyday. It goes on with the last rules the agent had, for the {{calm_min}} we agreed, and then stops too.

{{figure: two-limits}}

If everything carried on, a copy cut off on Friday would honour Priya's old access all weekend.

The store runs on three machines, and another takes over when one dies. But a network fault can still separate agents from all three.

The cost: someone who has left can still read everyday pages through a cut-off copy, for up to {{calm_min}}. And somebody must decide what counts as everyday.

All of this protects apps that ask us. Some never do.

## Step 10: Close accounts in apps that never ask us {#bought-apps}

Payslips is an app we buy. It runs on its maker's machines, with its own list of accounts. No agent of ours can sit beside it, and it will never ask us anything.

> Think first: Payslips keeps its own accounts and never asks us anything. How does Priya's account there get closed?

It won't ask, so we tell it. A **connector** reads the same change log and makes Payslips' own list match ours. It opens an account when Priya joins, and closes it when she leaves.

Doing this in another system is called **provisioning**. Many bought apps accept such calls in one standard form, called SCIM, so one connector's code fits most of them.

{{figure: connector-close}}

Payslips may be down at that moment. So the connector keeps a list of people whose change hasn't been confirmed, and tries each of them again. One stuck account doesn't hold up the next. After a quarter of an hour without success it also calls a person.

The list, and the connector's place in the change log, are saved in the access store. So a restart loses neither.

Each night, the connector also reads the whole list back and compares it with ours. That finds accounts somebody made there by hand.

Payslips uses the company's sign-in, so she can't sign in again. But a page she has open works until its session ends.

The cost is a weaker promise: minutes, not seconds, and only as good as what each app lets us close. We say so, app by app.

Priya is now out of every app we can reach. Next, someone asks us to prove it.

## Step 11: Write down why each answer was given {#explain-june}

In July, an auditor asks who was allowed to approve refunds in June, and why. Priya was, on her last Friday. Today's rules say she has left and is in no team, so they can't explain it.

> Think first: In July an auditor asks why Priya was allowed to approve a refund in June. What must we have written down at the time?

The agent gave the answer, so the agent writes the record.

```json
{
  "who": "Priya", "action": "approve", "app": "Refunds",
  "answer": "yes", "at": "16:58:10",
  "grant": "Finance, Refund approver, Refunds",
  "as_of_change": 8330
}
```

The last line is the important one. It's the number of the last change the agent had applied. Start from an empty list, apply every change up to that number again, and we have the rules exactly as the agent saw them. That's a replay.

{{figure: answer-record}}

{{fig:answer-record}} shows two of Priya's records. Replay to 8,330, and she's active and in Finance, so the yes was right. Two minutes later she tried on another machine, and was refused as of 8,412, because her status was "left".

A replay from the very first change would be slow. So each night we save a full copy of the rules, marked with its change number. A replay starts from the last copy before the record. Each change also says who made it, and when.

This is an **audit trail**: a record of who did what, when and why, that someone else can check.

Copying all her groups and grants into each record would explain it too, but it writes the same rows again with every check.

The cost is that the change log must be kept for as long as the records. And a record says what we answered. What Refunds then did is in its own books.

Each record is still in a file on the machine that wrote it. There are thousands of those machines, and any of them can die.

## Step 12: Keep every record for years {#every-answer}

Every check leaves a record, {{peak_checks}} at the busiest time. That's {{log_day_bytes}} a day. The auditors want {{keep_years}} of them, and they must be sure nobody has edited one.

> Think first: Every check leaves a record, and one that allowed a refund must never be lost. When does the agent answer, and when does it send the record?

Agents send their records to a **decision log**, a service in their own data centre that keeps each new record on two machines. Every minute it saves them as one large file in object storage, which is cheap storage for big files, with copies in several data centres. The files are **write-once**: nobody, not even us, can change or delete one before its time.

A record names a change, so the changes need the same care. Otherwise whoever runs the access store could rewrite the reason for an old answer. So the audit service follows the change log, and saves every change in write-once files too, for {{keep_years}}. It builds each nightly copy from those changes, and replays from the files, never from the store.

{{fig:record-path}} shows when the agent answers, in two cases.

{{figure: record-path}}

An everyday answer goes out at once. Its record follows with the next batch, about a second later. A sensitive yes waits. The agent sends that record straight away, and answers only once the decision log has saved it.

Of the ten checks in Priya's click, only the last, the approval, is sensitive. The ten answers take {{local_wait}}. Saving one record in the same data centre takes {{log_ms}} at a slow moment. Together it's {{click_total}}, inside our {{click_budget}}.

{{figure: click-checks@every-answer}}

Batches alone won't do: a machine that dies takes its last batch with it, and one record may be a refund. Nor would a database do for keeping them. It could take the batches, but it would grow to {{log_keep_bytes}} of rows that never change, and whoever runs it could edit them.

The first cost: if the nearest decision log doesn't reply within a tenth of a second, the agent tries the one in another data centre. That click is slow. Each record has an id, so one saved twice counts once. If no log replies, nobody can approve a refund.

The second: if a machine dies, its last everyday records are lost. We can't say how many, only from when: the last batch that arrived.

The third: if a whole data centre is destroyed, up to a minute of its records goes too, refunds included. Keeping the second copy in another data centre would close that gap, and every approval would then wait for a trip of up to {{trip_ms}}.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is one click on Approve, on a normal day.

{{figure: flow-check}}

The second is Priya leaving. The feed servers and the connector read the log separately, so a slow bought app never delays our own.

{{figure: flow-leave}}

The third is the auditor's question, a month later.

{{figure: flow-audit}}

{{fig:stores}} shows what each part keeps, and what a restart loses.

{{figure: stores}}

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: how fast a removal must be, how slow a check may be, what happens in an outage |
| 10 | Steps 1 to 5: grants, groups, roles, the HR record, one status |
| 10 | Steps 6 and 7: a copy beside each app, and a numbered change log |
| 10 | Steps 8 and 9: the beat, and two limits on silence |
| 10 | Steps 10 to 12: bought apps, and records an auditor can trust |

Don't stay long on groups and roles. The hard part is a fast answer that's also up to date.

Expect a push on one of these, all answered under Go deeper.

- Groups contain groups. What does a check do then?
- A manager removes someone, then at once saves a file they mustn't see.
- The store's machine dies, or a whole data centre is cut off.
- How does this work for a database, or for a program with no person behind it?
- Who may change the rules themselves?

What each level should show:

{{levels}}

## Recap {#recap}

Each event in Priya's working life broke the design we had.

1. One list says who may do what, and no row means no.
2. Joining: a group between people and grants.
3. A new action: a role, edited once.
4. Moving: her team comes from the HR record.
5. Leaving: one status, read first.
6. Ten checks a click: a copy of the rules beside each app.
7. A change: a numbered log, so an agent knows what it missed.
8. A cut cable: beats the agent asks for, so silence stops the copy.
9. A dead store: two limits, by the harm of a wrong yes.
10. Bought apps: a connector that tries until it's confirmed.
11. The auditor: a change number in every record.
12. Years of records: write-once files for answers and changes, and a wait for the ones we can't lose.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Groups inside groups {#nested-groups}

Refund reviewers is part of Finance, and Finance is part of All staff. Priya is a member only of Refund reviewers. The grant names Finance.

{{figure: group-walk}}

Walk up from the person, as in {{fig:group-walk}}, not down from the group. Priya is in a few dozen groups at most, and All staff has everyone. The agent collects every group above her, then looks for a grant on any of them.

Two rules keep the walk short. A link that would make a loop, with Finance inside its own subgroup, is refused when it's saved. The check and the save happen as one step that nothing can come between, so two people can't each add half of a loop. And there's a limit on depth, such as ten levels.

A flat list of everyone in each group would make a check one lookup. But moving one team under another would then change thousands of rows, not one link.

### When a role isn't enough {#more-than-roles}

Some rules depend on facts. "Only refunds within her limit." "Only customers in her region." With roles alone, three amounts and three regions make nine roles, and the next amount adds three more.

{{figure: role-or-condition}}

So put a condition on the grant. Finance holds Refund approver on Refunds, *if* the amount is within her limit and the customer is in her region. Her limit and region come from the HR record, and Refunds sends the amount and the customer's region with the question. This is **attribute-based access control**, or ABAC.

If a fact is missing, the answer is no. Each record holds the facts too, or nobody could explain the answer later.

The cost is the reverse question. "Who can approve in Refunds?" is now a list of people, each with an "if". So use a condition only where a role would have to be copied many times.

### A check that must see the last change {#last-change}

A manager takes Lee off the Kite project. A moment later she saves a new plan there. Lee opens it. The agent beside the Plans app is a second behind, so it still thinks Lee is on Kite, and lets him read a plan written after he was removed.

{{figure: remove-then-save}}

So when the manager's change is saved, she gets its number back, 9,020. The Plans app stores that number with the new plan. When Lee opens it, the app asks for an answer that's at least as new as 9,020.

The agent has 9,019. It waits a moment, 9,020 arrives, and the answer is no. If it doesn't within a tenth of a second, the agent asks the access service.

The same number fixes "I just gave her access, and it still says no." It costs the app one stored number for each file.

### When the store, or a whole site, is lost {#store-fails}

The store runs on three machines, and one of them leads. A change is confirmed only when two of them have it. When the leader dies, the new one must be a copy that holds every confirmed change. Otherwise Priya's removal could be lost, and her access would quietly come back.

Feed servers and connectors read only confirmed changes. If they read one that was then lost, its number would be used again for another change, and agents would skip the new one.

{{figure: failover}}

{{fig:failover}} leaves out the third copy, which now follows the new leader too.

The dangerous case is a leader that freezes, is replaced, and then wakes. It doesn't know it was replaced, and would go on sending beats that say "my last change is still 8,411". So before each beat, the leader asks another copy whether it still leads. The old leader hears no.

An agent's newest beat may already be {{beat_s}} old when the leader dies. So if a takeover lasts longer than about {{quiet_s}}, approvals start to pause until beats return. Everyday reading goes on.

An agent keeps its copy on disk, with the time it asked for its newest beat. After a restart in an outage, the {{calm_min}} still count from that saved time, so crashing again and again can't stretch them. The machine's ordinary clock is good enough for that. Anything sensitive waits for a new beat.

There's one store, because one order of changes needs one place to decide it. Each data centre has its own feed servers and decision log.

If one is cut off from the store, no agent there gets a beat. Approvals there stop, and everyday reading goes on for {{calm_min}}. Once it's back, agents reconnect at random moments, not all at once.

### Databases, cloud consoles and programs {#lent-keys}

A database can't ask an agent about every query. It knows only its own users and passwords, and Priya would keep a password after she left.

{{figure: lent-key}}

So nobody has a lasting one. A key broker asks its agent whether she may, then has the database make a key that works for {{key_min}}. These are **short-lived credentials**. A cloud console works the same way.

A key lent just before 17:00 works until it runs out, long past our {{promise_s}}. So the broker also reads the change log. After any change that could take access away, such as a move, it asks again about the keys it has lent. If the answer is now no, it has the database drop the key and close its connections.

If that call fails, the key's short life is all we can promise. The database must also end a connection when its key runs out, or one opened at the last minute could go on for hours.

Programs need access too. A nightly report gets an identity of its own, proved by the machine it runs on, not by a password in a file. It has grants like any person, and an owner. When that owner leaves, someone else must take it over.

### Work already under way {#under-way}

At 16:59, Priya starts a large download, and the check rightly says yes. At 17:00 she leaves, with the download half done.

A check covers one moment, so anything that lasts is checked again. A long download is checked at every part, and a live page every few seconds.

For pages that stay open, the agent can do better. Refunds tells it which people have one open. When a status change arrives for one of them, the agent tells Refunds, which closes the page.

What Priya has already downloaded can't be taken back. So say where the promise ends: we stop new sensitive actions within {{promise_s}}, and long ones at their next check.

### Who may change the rules {#who-changes}

Whoever can edit the grants can give themselves anything. So the access service checks its own changes too.

{{figure: two-people}}

An app's owner may grant only on that app. A sensitive grant also needs a second person, and nobody may approve their own request. It ends by itself unless a review renews it.

Some roles must never meet in one person, such as issuing and approving refunds. Keeping them apart is called **separation of duties**.

The access service holds a list of such pairs. It checks them on every change that adds access: a grant, a new member of a group, an edited role. If anyone would end up with both halves, the change is refused. An HR move goes through, since the new job is real, and any extra that conflicts with it ends.

What if the access system itself locks everyone out? Two sealed emergency accounts can still change the rules. Using one alerts the whole security team at once, and every action is recorded.

### The quarterly review {#quarterly-review}

Every quarter, each app's owner confirms who has access. Now the question is "who can approve in Refunds?" We walk down from the grants on Refunds, through the groups, to people. That's slow, so it runs on a copy of the rules.

An owner with a list of 400 names clicks "yes to all". So show only what deserves a look:

- access given since the last review;
- sensitive access;
- extras that a person's team doesn't explain;
- access nobody has used for 90 days, which the decision files can tell us.

If the owner doesn't answer in time, those grants end. The review itself is saved for the auditor.
