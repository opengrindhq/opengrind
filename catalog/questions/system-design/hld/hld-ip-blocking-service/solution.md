## The question {#question}

A shop has websites, and APIs that its phone apps and partners call. Most visitors are customers. Some are bots, trying one stolen password after another.

Design the service that decides which internet addresses are turned away. It works from abuse reports, and from rules that staff add. A block must work in every data centre within seconds. And a customer who's blocked by mistake must be found, and let back in.

{{figure: question}}

Here's one problem to keep in mind. Mina is a customer, shopping on her phone. Her phone network sends many people's traffic from one shared address, and a bot is on the same network, as {{fig:one-address}} shows.

Block the address, and Mina loses the shop. Leave it alone, and the bot carries on. What would you do?

{{figure: one-address@two-phones}}

Steps 8 and 9 answer it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who decides that an address is blocked? | Staff, by hand. And the service itself, from abuse reports. |
| Where do abuse reports come from? | Mostly our own services, such as failed sign-ins. People can also fill in a form. |
| How soon must a block work everywhere? | Within {{spread_promise_s}} of being saved, in all {{data_centres}}. |
| If we can't be sure, which mistake is worse? | Locking out real customers. A bot that gets a few more tries still faces the sign-in checks. |
| Does a blocked customer get a way back in? | Yes. And we'd like to find them before they have to ask. |

So the service must do four things:

- deny or allow an address, or a range of them
- check every request against those rules, in every data centre
- end every block, by time or by review
- find and release a customer who was blocked by mistake.

It must also keep checking when a data centre is cut off, or when the central database is down.

We're not stopping floods big enough to fill the network links. Those are stopped before a request is ever read. We're not judging how visitors move around a page, and we're not banning accounts.

## The numbers that matter {#numbers}

Three numbers decide this design.

- **{{peak_requests}} at peak.** Every one is checked, so the check can't be a trip to a database (step 3).
- **{{list_bytes}} for the whole list of rules.** That fits in one server's memory. But it's too big to send again for every change (steps 3 and 4).
- **{{spread_promise_s}} for a change to work everywhere.** This decides how a change travels, and how soon we must notice a dead link (steps 4 and 5).

{{all-numbers}}

## Step 1: Turn one address away {#turn-away}

At 9:00, a bot at 203.0.113.7 is trying stolen passwords on our sign-in page. Staff want it stopped.

> Think first: What's the least we can build to stop one address from reaching our site?

That number, 203.0.113.7, is an **IP address**: the number a computer sends from, so that answers can find their way back. Every request arrives with one.

Keep a table of rules in a database, with one row for each denied address. Staff add a row with a small tool, and say why.

```sql
-- staff deny the bot's address
INSERT INTO rules (address, action, reason, added_by)
VALUES ('203.0.113.7', 'deny', 'guessing passwords', 'dana');

-- before every request, with the sender's address
SELECT action FROM rules WHERE address = '203.0.113.7';
```

Before the app server handles a request, it looks up the sender's address. If there's a deny, it answers 403, the web's code for "not allowed", and does nothing else.

{{figure: first-check}}

{{fig:first-check}} shows the bot turned away, and a customer let in. Why not lock the accounts it tries? The bot has a long list of stolen passwords. We'd lock out customer after customer while it carried on.

The cost is one database lookup for every request, though almost none come from the bot. We'll come back to that in step 3.

The bot is stopped for five minutes. Then it moves next door, to 203.0.113.8.

## Step 2: Cover a range, with exceptions {#ranges}

At 9:05 the bot is back from 203.0.113.8. Its hosting company, which rents out servers, can give it any address in a block of 256. But our courier partner rents a server in that block too, at 203.0.113.200.

> Think first: The bot moves to the next address in its block, and our partner is in that block too. What should a rule look like?

Denying each address as it shows up won't do. The bot can have any of 256, and changing takes it a second.

So let a rule cover a range. We write the range by the part its addresses share: 203.0.113.0/24 is every address that starts with 203.0.113.

This way of writing is called **CIDR**. The number after the slash says how much is shared. A single address is a range of one, written /32.

Now two rules can cover the same address, so we need an order. Here are two ways to set it.

| Option | Verdict |
|---|---|
| The narrowest rule wins | Works at a cost: someone who later denies 203.0.113.200, not knowing whose it is, shuts the partner out |
| Any allow beats any deny | Our pick |

We pick by the worse mistake. When an allow wins, a slip lets one address in that shouldn't be. When a deny wins, a slip shuts out a partner.

Staff allow the partner's one address, then deny the block.

{{figure: range-strip}}

In {{fig:range-strip}}, only the deny covers 203.0.113.7 and 203.0.113.8, so they're turned away. Both rules cover 203.0.113.200, so it gets in. No rule covers Mina's address, so she gets in too.

An allow is a hole in the wall. So it covers as few addresses as it can. And it skips only this check: the partner still has to sign in.

The rules now say the right thing. But we still ask the database about every request.

## Step 3: Check every request from memory {#local-copy}

Every request asks the database first. We get {{peak_requests}} at peak, and one database answers about {{db_reads}}. {{fig:check-load}} draws the two to scale.

{{figure: check-load}}

> Think first: Every request needs an answer, and one database can't give that many. Where should the check happen?

At the edge server, the first of our machines a request reaches. Each data centre, a building full of our machines, has a group of them. The question is what they ask.

| Option | Verdict |
|---|---|
| Copies of the database in every data centre | Works at a cost: a stack of databases, and a network trip before every request |
| A shared cache in every data centre: a fast store such as Redis | Works at a cost: still a trip for every request, and when the cache stops, so does the check |
| The whole list in every edge server's own memory | Our pick |

The whole list is small enough for that. {{rules_live}} take {{list_bytes}}.

Going through the whole list for each request would be far too slow. So keep it as a **prefix tree**, also called a trie: a tree that branches on the address, part by part.

{{figure: address-tree}}

Follow the partner in {{fig:address-tree}}. Walk to 203, then 0, then 113, where the range's deny is. Walk on to 200, and there's the allow. We passed an allow, so the partner gets in.

For the bot at 203.0.113.8, the path ends at 113. We passed only the deny, so it's turned away.

Every rule that covers an address sits on that one path. So one short walk finds them all, however long the list is. A real tree branches bit by bit, so ranges of any size fit. An address like these has 32 bits, so the walk is at most 32 steps, a tiny part of a millisecond.

For now, each edge server loads a fresh copy of the list once a minute.

The cost is that {{edge_servers}} each hold a copy, and each copy can be a minute old. A minute is a long time for a bot, and the copies don't all change at once.

## Step 4: Reach every data centre in seconds {#changes}

Staff deny the block at 9:06. A server in Frankfurt loads its copy ten seconds later. One in Singapore doesn't know for almost a minute, and the bot carries on there.

{{figure: reload-gap}}

> Think first: One new rule must reach {{edge_servers}} in seconds. What do we send them?

We could load the whole list more often. Every {{spread_promise_s}}, that would move {{reload_rate}}, gigabytes each second. And nearly all of it is rules the servers already have.

So send only what changed. The database numbers every saved change, in the order the saves commit, meaning the order they're made final. The partner's allow was change 8,411. The block's deny is 8,412.

Each edge server remembers the last number it applied. It asks a small service, the feed, for everything after that number.

```text
GET /changes?after=8411

{"change": 8412, "addresses": "203.0.113.0/24", "action": "deny"}
```

If there's nothing new, the feed holds the question open, and answers the moment there is. {{fig:ask-after}} shows one round.

{{figure: ask-after}}

A list of numbered changes that readers follow from their own place is a **change feed**. Here are the other ways to send a change.

| Option | Verdict |
|---|---|
| Send each change once to every server, and forget it | Breaks: a server that was restarting never hears of it, and nobody knows |
| Ask every second for what's new | Works at a cost: simple, and fast enough, with up to a second of waiting added. A fine first version |
| Ask for what's new, and hold the question open | Our pick |

A server that missed two changes finds out by asking. It says "after 8,410", and gets both. Changes are applied in number order, so every server ends with the same list. And the partner's allow is always there before the deny.

A new server starts differently. It loads the whole list once, with the number the list stands at, and asks from there.

The cost is that servers disagree for a moment. Frankfurt may turn the bot away while Singapore still lets it in. That lasts seconds, not a minute. But all of this assumes the link to Singapore works.

## Step 5: Keep going when a data centre is cut off {#cut-off}

At 9:30, the link to Singapore drops for three minutes. Change 8,413 is saved at 9:31, and Singapore's servers hear nothing. One of them restarts, with an empty memory.

> Think first: Singapore can't hear from us. Should its servers let everyone in, turn everyone away, or something else?

| Option | Verdict |
|---|---|
| Let everyone in until the link is back | Breaks: every bot we've ever blocked walks in at once |
| Turn everyone away until the link is back | Breaks: we'd shut our own shop in Singapore |
| Carry on with the last list | Our pick |

The first choice is to **fail open**, and the second is to fail closed. We don't need either. The last list is a little old, but nearly every rule in it is still right.

Two problems are left. The first is noticing, since a dead link looks just like a quiet day. So every second, the feed sends a short "still here, latest is 8,412". After {{silence_s}} with nothing, a server opens a new link.

It may be the feed that died, not the link. So we run several copies of the feed. A copy keeps nothing of its own, since it reads every change from the database. The new link can go to any of them, and the number says where to carry on.

The second problem is the server that restarted with no list. Asking the central database won't help it: that's behind the same broken link. So each data centre keeps two relays, small servers that hold the full list, in memory and on disk. Edge servers now ask the relays, and the relays ask the feed.

With two, one can fail or restart while the other answers.

{{figure: link-down}}

In {{fig:link-down}}, the restarted server gets its list from next door while the link is down. Until it has one, it takes no requests. When the link is back, one question brings Singapore up to date. If the whole data centre restarts during the cut, the relays start from their disks.

The cost is that the promise of {{spread_promise_s}} holds only for data centres we can reach. A block made during the cut isn't in force in Singapore, and neither is a release. So the staff tool says so: "every data centre but Singapore has this rule".

The list now reaches everywhere. But every rule in it was typed by a person.

## Step 6: Turn abuse reports into blocks {#reports}

At 9:45, the bot is back, from {{home_addresses}}, all hacked. They share no range, and nobody can type that many rules.

> Think first: The bot now comes from thousands of homes. How do we decide which to deny without a person?

The sign-in service already knows who's guessing. For each failed sign-in, it puts a report on a **message queue**, such as Kafka: a store where one service leaves messages, and another reads them at its own pace. A report holds an id, the address and the time.

A new service, the decider, reads the queue. It counts each address's reports over the last hour. At {{block_reports}}, it saves a deny, with the reports as its reason. The rule then travels like any other.

{{figure: report-count}}

{{fig:report-count}} shows two addresses. 192.0.2.44 fails its first sign-in at 9:45. By 10:00 it has {{block_reports}}, so it's denied.

A customer who forgot her password fails three times, then resets it. She never notices us.

We run several deciders, so who counts what matters. All reports about one address go to the same decider, so its count is whole. If each edge server counted what it saw, the bot's tries would spread over many servers, and none would see {{block_reports}}.

Three details keep the count honest:

- A report sent twice counts once, by its id.
- A report from the public form never adds to the count. It goes to a person. Otherwise, anyone could send in {{block_reports}} and get a customer blocked.
- A decider that dies loses no reports. The queue notices after ten seconds of silence, and gives its addresses to another, which reads the last hour again. An address has at most one rule from reports, so a second save changes nothing.

For those seconds, no new automatic blocks are made for its addresses. The ones we have still work. The queue keeps a day of reports, far more than the hour we count, so even a long outage loses none.

This has a real limit. The bot gets its first tries from each address. If every address stays one try under the limit, none is blocked, and the bot makes {{under_limit}}. Counting by account doesn't stop it either, since a stolen list tries each account about once.

That takes checks at sign-in: a second factor, such as a code on your phone, and refusing passwords known to be stolen. They belong to the sign-in service, not to this design. Say so in an interview.

We now add thousands of rules an hour, and not one of them ever ends.

## Step 7: Let every block end on its own {#expire}

Home internet companies hand addresses on. The hacked computer at 192.0.2.91 is cleaned in a day or two. Next week, a stranger gets its address, and its block.

> Think first: Who might be using that home address next week, and what should our block on it do about it?

The computer attacked us, not the address. {{fig:handed-on}} shows who has it, day by day, against a block with no end.

{{figure: handed-on}}

So every rule carries the time it ends. That's its **time to live**.

| Option | Verdict |
|---|---|
| Keep every block until someone removes it | Breaks: the bot moves on in minutes, and the next owner stays locked out |
| Send out a removal when a block is over | Works at a cost: a cut-off data centre doesn't get it, and keeps customers out until the link is back |
| Send the end time with the rule | Our pick |

Each edge server drops the rule itself when the time comes. No message has to arrive, so even a cut-off data centre lets go on time.

How long should a block last? The first deny from reports lasts {{first_block_h}}. That's as far back as the decider counts, so when the block ends, the old reports no longer count either. 192.0.2.44 is denied until 11:00.

An address that starts again within a week is denied for a day. That's long enough that waiting costs the bot more than moving on.

A third block lasts a day too, and puts the address on a list for staff. They can deny it for longer, or release it. Until they decide, each new block lasts a day.

Past blocks must end as well. After a week with no new block, we forget them. Whoever has the address by then starts clean.

Staff rules end too, allows included. Staff pick a date, and get asked before it whether the rule is still needed.

The cost is that a patient bot can wait out the hour, and try again up to the limit. And each server trusts its own clock. So clocks are kept in step, and one that drifts raises an alarm.

An hour is still a long time if the address was never only the bot's.

## Step 8: Count the customers a rule would hit {#customer-count}

At 10:10, reports pile up for 198.51.100.20. That's the address from the start, and {{shared_customers}} of ours are behind it.

> Think first: An address has just passed the limit. What should we find out before we deny it?

Phone companies have more phones than addresses, so they put many phones behind one. That's called **carrier-grade NAT**. If one customer in a hundred mistypes a password in an hour, that's {{shared_typos}}, over our limit with no bot at all.

{{figure: ordinary-typos}}

Raising the limit for everyone would give every bot more tries. Allowing every phone network would give bots a place we never look.

Instead, before any deny goes live, ask how many customers it would turn away. App servers already see who's signed in, and from where. They now write down each customer, address and time, the first time each day. We keep it for seven days, to catch someone who shops once a week.

One trap: the bot may have guessed a password already. Then it's "a customer" at that address too. So the count stops at the rule's safe time, one hour before the first report the decider counted. (For a staff rule, one hour before the save.) Anyone seen there before that was very likely there before the attack.

The bot may also wait out its block and come back. A new safe time would then fall after its first attack, and the accounts it guessed would count as customers. So an address keeps its first safe time, and that first count, until it has gone a week with no new block.

Now the answer decides. 192.0.2.44 had no customers, so its deny went live. 198.51.100.20 has {{shared_customers}}, so its rule waits.

{{figure: one-address@counted}}

If the counts can't be read, we act as if customers are there.

Staff rules get the same question. Say someone types /2 in place of /24. That covers a quarter of all addresses of this kind, and it would be live everywhere in seconds. The tool shows the count, and holds the rule until a second person agrees.

This costs one more store, of who was seen where. That's private, so nothing in it is older than a week.

It also makes us gentler than we might like. One customer is enough to stop a deny. So a hacked home PC whose owner shops with us is never denied, and neither is a bot with an old stolen account.

We've saved Mina from a block. But we haven't stopped the bot next to her.

## Step 9: Stop the bot, not its neighbours {#narrow}

This is the puzzle from the start. The bot and Mina both come from 198.51.100.20. A deny stops both, and no rule stops neither.

> Think first: The bot and Mina share one address. What else in a request could tell them apart?

Look at the rest of the request. Mina is reading her orders, and her browser sends a session: the signed note it got when she signed in last week. The bot has no session, and it only wants the sign-in page.

| Option | Verdict |
|---|---|
| Deny the address for a shorter time | Breaks: thousands of customers still lose the shop, only for less time |
| Limit how many requests the address may send | Works at a cost: the bot uses up the limit, and Mina is refused with it |
| Test new sign-ins from it, and let old sessions through | Our pick |

So a rule gets a third action beside deny and allow: a **challenge**, a small test that's easy for a person and slow for a bot, such as a CAPTCHA. It covers one page, here sign-in. The order stays plain: an allow beats a deny, and a deny beats a challenge.

{{figure: one-address@sorted}}

{{fig:one-address}} shows all three visitors under this rule.

- Mina opens her orders. That's another page, so the rule doesn't apply. Even on the sign-in page, a session from before the safe time goes through.
- Leo, her neighbour on the network, is signed out. He solves one puzzle, and signs in.
- The bot guesses a password, and gets a puzzle. It solves one, makes ten tries, and gets another.

A session from after the safe time doesn't count. The bot may have made it, with a password it guessed.

Solving a puzzle earns a pass: a note signed by us, good for this address and one hour, as long as a first block. The edge server checks its signature, address and end time, with no lookup.

The ten tries are counted elsewhere. If each edge server counted, the bot would get ten from every one. So the sign-in service counts them in one place, for each pass and each old session.

After ten, it asks for a new puzzle. That's about three times what a forgetful person needs.

Here is what a whole rule looks like now.

{{figure: rule-table}}

A few signed-out customers meet a puzzle. And a bot that pays people to solve puzzles still gets a trickle of tries. It goes on slowly, and at a price.

One gap is left. The customer count looks back. It can't see who arrives at an address after the block.

## Step 10: Find customers we blocked by mistake {#find}

At 10:20, Omar's home internet reconnects, and is handed 192.0.2.44. It's denied until 11:00, as {{fig:same-morning}} shows. No customer had been seen there, so nothing warned us. He gets a 403.

{{figure: same-morning}}

> Think first: Omar has just been handed a blocked address. How would we ever find out?

He's a **false positive**: a good customer, blocked as if he were a bot. Most people in his place just leave, so waiting for complaints finds only a few.

So look at who we turn away. Omar signed in last week, and his browser still sends that session. When a deny stops a request with a session from before the rule's safe time, a customer has probably walked into it.

Each edge server notes who it was, as a hashed customer id, which stands for the customer without naming them. It keeps up to a hundred for each rule, and sends them on once a minute. A review service counts the different customers each rule turned away, and lists the rules with the most first.

{{figure: review-list}}

It counts customers, not requests. Otherwise, one person pressing reload would look like a crowd. That morning, three of the thousands of rules turned a customer away, so even Omar's, at the bottom, is read within minutes.

Omar can speak up too. {{fig:block-page}} is the page he sees. Its code names the rule, and its button asks for a review. That form is the one page open to blocked addresses, behind a puzzle.

The page doesn't say why he's blocked. The bot reads it too, and would learn how to stay under the limit.

{{figure: block-page}}

Why not let any old session straight through a deny? Bots carry stolen sessions. Behind an address with no known customers, a bot is the likelier sender. So a person decides, with the reports beside the rule.

That person is the cost, and so is the wait of a few minutes. Checking sessions also takes work, so each server checks only so many a second on the requests it refuses. A bot that sends many old stolen sessions can use those checks up, and hide Omar behind them. And someone who's signed out leaves no trace, unless they use the code.

Now we know about Omar. Removing his block sounds like the easy part.

## Step 11: Release a customer, and keep them released {#release}

At 10:25, staff delete the block. At 10:27, Omar mistypes his password. The bot's {{block_reports}} are still in the last hour, so his makes one more than the limit. The decider blocks him again, as a second offence, for a day.

> Think first: Staff delete Omar's block, and two minutes later he's blocked again. What should a release really do?

{{figure: after-release@deleted}}

| Option | Verdict |
|---|---|
| Delete the block | Breaks: the old reports are still in the hour, so one typing mistake brings it back |
| Allow the address for a day | Works at a cost: nothing it does that day is stopped, whoever is behind it |
| End the block, and start the count again | Our pick |

So a release does two things in one save. It ends the rule, and it writes "count this address from 10:25". It also clears the address's past blocks. The safe time stays, in case the bot is still there.

The save is a transaction: a group of writes that all happen, or none do.

```sql
BEGIN;
UPDATE addresses SET count_from = '10:25', past_blocks = 0
WHERE address = '192.0.2.44';
UPDATE rules SET ends_at = '10:25' WHERE id = 5120;

-- the next change number, so every server hears of it
UPDATE last_change SET number = number + 1;
INSERT INTO changes (number, rule, ends_at)
SELECT number, 5120, '10:25' FROM last_change;

INSERT INTO audit_log (who, did, rule, why)
VALUES ('dana', 'release', 5120, 'customer turned away');
COMMIT;
```

The last write goes to the **audit log**, a record of who did what and why, that's only ever added to.

One race is left. A new deny may already be on its way when staff press Release.

So when the decider saves a deny, it uses a transaction too. It locks the address's row, so no release can change it meanwhile. It reads "count from", and saves only if reports after that time alone reach the limit.

{{figure: after-release@count-again}}

Now Omar's mistake at 10:27 is the first report, not one too many. The release is a change like any other, with the next number. So it reaches every data centre we can reach within {{spread_promise_s}}.

Sometimes the rule that caught a customer covers a whole range. Ending it would let everyone in the range back. Then the release is a narrow allow for that one address, with an end date.

The cost is small. If staff were wrong and the bot is still there, it takes another {{block_reports}} to block it again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first turns a report into a block everywhere.

{{figure: flow-block}}

The second is the one that runs all day: one request at the edge. Nearly every request ends at its third line.

{{figure: flow-check}}

The third is Omar's morning, from the first request we refused to the next one we let in.

{{figure: flow-release}}

Here's what each part keeps. A "quiet week" is a week with no new block.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: how a rule spreads, and how you avoid locking customers out. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who blocks, how fast it spreads, which mistake is worse |
| 8 | Steps 1 to 3: a table, ranges, and the list in memory |
| 10 | Steps 4 and 5: numbered changes, and a data centre that's cut off |
| 12 | Steps 6 to 9: counting reports, ending blocks, shared addresses |
| 10 | Steps 10 and 11: finding a wrong block, and undoing it |

Keep the arithmetic short. Two sums decide things here: requests against one database, and the size of the list.

Expect a push on one of these. Each is answered under Go deeper.

- Can the sender fake its address? What if a proxy sits in front?
- What changes with IPv6?
- Where do the five seconds go?
- Two people save rules at the same moment. Can a server miss one?
- What if the central database fails?
- How did you choose the limit? What if our own bug trips it?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one bot. Each time we stopped it, it moved, and each move added one part. Then we followed the customers we might have hurt.

1. A bot at one address: a table of rules.
2. Its neighbours: ranges, where an allow beats a deny.
3. Every request: the whole list in memory, as a tree.
4. Every data centre: numbered changes, each server asking from its own number.
5. A broken link: the last list, and relays next door.
6. Thousands of homes: reports counted for each address.
7. Addresses that change hands: an end time on every rule.
8. Shared addresses: count the customers first, then test only new sign-ins.
9. A customer blocked by mistake: look at who we turn away, and restart the count on release.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Whose address do we read? {#real-address}

The address of the connection itself is hard to fake. To send a request, a computer first has to get an answer from us and reply to it. If it lies about its address, our answer goes somewhere else.

A header is different. It's just text in the request, and anyone can write one.

This matters when something stands in front of us, such as a CDN: a company's servers near each visitor, which pass requests on to us. Every connection then comes from the CDN. The visitor's address is in a header, often **X-Forwarded-For**, where each proxy adds the address it took the request from.

{{figure: through-proxy}}

So believe the header only when the connection comes from the CDN's own addresses. Even then, read only the entry the CDN added. The entries before it came from the visitor.

Get this wrong, and the reports name the CDN itself. Then we'd deny it, and with it everyone. So our own proxies and the CDN have a standing allow, and the staff tool refuses to deny them.

The edge server decides once whose address it is, and passes that on. The sign-in service reports the same one.

### IPv6: one home, countless addresses {#ipv6}

The addresses so far are IPv4, with 32 bits. IPv6 addresses have 128. One home gets a whole /64, a range with more addresses than all of IPv4. A computer there can use a new one for every request.

So counting single addresses catches nothing. Count and block the /64 as one, as we did with one IPv4 address. If many /64s side by side misbehave, they may belong to one customer of a hosting company. Then a person can widen the rule to a /56 or a /48, after the customer count.

The tree still works. It has its own root for IPv6, and a walk of at most 128 steps. Rules from reports never go below /64, so their walks are half that.

### Where the five seconds go {#five-seconds}

A promise is kept by the slowest path, not the average one. So add up each part on a slow day: the save, the feed, the trip to the farthest data centre, the relay, the edge server. That comes to {{path_s}}.

Now suppose a link died just before the change was saved. The server waits {{silence_s}} before it gives up, and a new link takes {{redial_s}}. Then the change makes its trip.

{{figure: change-budget}}

That's {{dead_link_s}} in all, inside the {{spread_promise_s}}. It's also why we can't wait much longer in silence. One more second is all there is.

Relays and servers report the number they're at. The staff tool compares it with the latest. A data centre that's behind for more than the promise shows up there, and pages someone.

### Numbering changes so none is skipped {#numbering}

Two people save at the same moment. If each save takes a number when it starts, the later number can finish first.

{{figure: skipped-change}}

In {{fig:skipped-change}}, a server sees 8,412 and moves on. When 8,411 lands, the server never asks for it. The partner is shut out, and nothing shows why.

So the number comes from one row in the database, and a save holds a lock on that row until it commits. The next save waits, as {{fig:numbered-in-order}} shows. Numbers then appear in order, with none missing.

{{figure: numbered-in-order}}

One save at a time is slow if there are thousands. So the decider saves its rules in batches, a few hundred in one transaction.

Changes are kept for a week. A server that's further behind loads the whole list again.

### The central database fails {#centre-down}

Checks carry on, since they never ask the database. Blocks still end on time. But nothing new can be saved: no block, and no release.

So a standby, a second database, holds every save before we call it saved. If the primary, the one taking writes, fails, the standby takes over within a minute. Reports wait in the queue until then. Servers change nothing, since the standby's numbers carry on from the same place.

There's one trap. Suppose the standby is lost too, and we start from an older copy that's missing the last save, 8,420. It would give that number to a different change. Servers that already have an 8,420 would never ask for the new one.

So starting from a copy that may have lost saves raises an **epoch**, a number sent with every change. A server that sees a new epoch loads the whole list again. The relays go first, a few at a time, so they don't all ask at once.

The feed can fail too, if every copy is down at once. It looks much the same to a visitor: checks go on with the last list, and blocks end on time. Changes are saved, but a new block or a release waits until a copy is back. The staff tool shows every data centre behind, and pages someone.

### Choosing the limit, and a brake {#threshold}

Don't guess the limit. Run a new one over last week's reports first. See which addresses it would have denied, and how many customers were seen there. Then let it write rules that only log, and compare for a day.

Shared addresses need a higher one. Their ordinary mistakes grow with their customers. So take the usual number of failures for that address and hour, and ask for {{block_reports}} above it. Otherwise the phone network's sign-in page would ask for a puzzle every day, with no bot there.

Our own mistakes can trip it too. A bug in the sign-in page could fail everyone at once. The sign is that most addresses over the limit have customers, when usually few do. Then a brake stops the decider from saving, and pages a person.

### Callers that can't solve a puzzle {#api-callers}

A program calling our API can't solve a picture puzzle. So it proves itself with an API key, a secret we gave it. A valid key passes a challenge, and we count its tries by key, not by address. A stolen key is turned off on its own, and the address stays open.

The reply must suit a program too: a 403 with a short code it can read, not a web page.

Our own phone apps can show the puzzle inside the app. An old version that can't gets the code, and asks the person to update.

### Other ways {#other-ways}

- **Drop packets earlier.** The operating system or the network can throw a denied address's traffic away before our software sees it. That's cheaper under heavy attack. But there's no page, no code and no list of who we turned away.
- **Buy a list of bad addresses.** It catches bots before they reach us. But we can't see why an address is on it, and it's often out of date. So use it to challenge, never to deny.
- **Block a whole country.** It's easy, and it hits every customer there and every traveller. Bots just rent a server somewhere else.
- **Limit the rate in place of blocking.** It's gentler, and good against one busy sender. Against thousands of homes that each try a little, it does nothing.
