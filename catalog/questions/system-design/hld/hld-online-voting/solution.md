## The question {#question}

A national members' society elects its chair once a year. Two people stand: Lena and Omar. Members vote from phones and laptops for one week, and voting closes on Monday at 18:00. Design the system that takes the votes and counts them.

{{figure: question}}

Meera is a member. On the last day, on a train, she votes for Lena. We'll follow her vote from the list of members to the published total.

Here's one problem to keep in mind. The simplest way to store her vote is a row that says "Meera, Lena". {{fig:three-wants}} shows what three people want from that row. Can one design please all three?

{{figure: three-wants}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How do members sign in? | With the account they already have. Sign-in exists, and gives you a checked member number. |
| Is it secret who voted, or only what they chose? | Only the choice. Any member may see who was given a ballot, as at a polling station. |
| Secret from our own staff too? | Yes. No single person or team may be able to see how someone voted. |
| Can a member change their vote? | No. The first vote counted is final. |
| What does a ballot look like? | A few posts, with one pick from a short list for each. No ranking, and no written-in names. |
| What if someone is still filling in a ballot at closing time? | The rules say so in advance. Open your ballot before 18:00, and you have {{grace_min}} to finish. |

So we're building four things:

- Each member on the list votes once, while voting is open.
- Nobody, including us, can see what one member chose.
- Anyone who has the results can check the published total.
- The voter always knows whether the vote was saved.

No running totals may leak while voting is open. We don't build sign-in, and we don't decide who may vote. That list, called the **roll**, is fixed when voting opens. An election for a government is out too, since voting at home under pressure is a far bigger danger there.

To keep the pictures small, we follow one post. A ballot with more posts repeats the same thing for each.

## The numbers that matter {#numbers}

These are assumptions. Agree on them with your interviewer first.

We expect {{votes}} in the week. That decides how long an outsider needs to check them all, and whether they fit on a laptop.

A fifth of the voters wait for the last ten minutes. At the busiest moment, that brings {{close_peak}}. It decides what we dare do while a voter waits.

One database saves about {{db_writes}}, more than three times that rush. So we split data for secrecy, never for size.

{{all-numbers}}

## Step 1: Check the roll and save a vote {#one-table}

Members on the roll vote while voting is open, and at the end somebody counts.

> Think first: What is the least we can build that lets a member on the roll vote, and lets us count?

One server and one database will do. The database has two tables: the roll, and the votes.

{{figure: vote-row}}

Meera signs in, so the server knows her member number. It checks two things: that the number is on the roll, and that voting is open. Then it saves one row, with her number and her choice.

```sql
-- Meera votes for Lena
INSERT INTO votes (member_id, choice, saved_at)
VALUES ('m-meera', 'Lena', now());

-- after the close
SELECT choice, COUNT(*) FROM votes GROUP BY choice;
```

Why keep a row for each vote, and not one running count per candidate? A count can't say who has voted. And if it's ever wrong, nothing is left to count again.

This works for a small club that trusts its secretary. But nothing stops a second row for Meera.

## Step 2: Stop a second vote {#once}

What if Meera has the ballot open on her phone and her laptop, and casts it, or sends it in, on both? Each request saves a row. She has voted twice.

> Think first: Meera casts on her phone and her laptop in the same instant. How do we make sure one vote counts?

The first idea is to look before saving: has she voted already? {{fig:two-devices}} shows why that fails. Both requests look before either has saved. Both are told she hasn't voted, and both save.

{{figure: two-devices}}

The look and the save must be one action. So let the database refuse the second row. A **unique constraint** is a rule that no two rows may share a value. Here, no two rows may share a member number.

```sql
ALTER TABLE votes ADD CONSTRAINT one_vote UNIQUE (member_id);
```

Now nobody looks first. Each request just saves, and the save is the check. One wins, and the other is told that a vote is already in.

{{figure: save-only}}

| Option | Verdict |
|---|---|
| Look for a row, then save | Breaks: two requests can both look before either saves |
| Lock the member's row, look, save, unlock | Works at a cost: every path that saves a vote must remember to take the lock |
| A unique constraint | Our pick |

The cost is that the first vote to arrive is final. That's the rule we were given. The bigger problem is in the row itself, which still says "Meera, Lena".

## Step 3: Take the name off the ballot {#token}

Anyone who can read this table, or a lost backup of it, sees how Meera voted. But if we just delete her number, nothing stops her second vote.

> Think first: We need the name to stop a second vote, and must not have it next to the choice. What can stand in for it?

A postal vote solved this long ago, with two envelopes. The outer one has your name, and is checked against the roll. The inner one has no name, and goes in the ballot box.

{{figure: envelopes}}

We do the same with two services. Each has its own database and its own staff.

- **The roll service** knows names. It checks Meera, and gives her phone a token.
- **The ballot box** knows choices. It takes a token and a choice, and never learns a name.

The token is a **one-vote token**. It has two parts: a long random number, and the roll's signature on it. A signature is a code that only the roll can make, and anyone can check. So nobody can invent a token, and the number says nothing about Meera.

Both services help to stop a second vote, each with a unique constraint. The roll holds one token per member. The box holds one ballot per token. If Meera signs in again on her laptop, the roll gives her the same token.

| Option | Verdict |
|---|---|
| Replace the number with a hash of it, a scrambled code | Breaks: anyone can hash every member number on the roll, and compare |
| A hash that also needs a secret key | Breaks: whoever holds that key can still match them all |
| Two tables in one database | Breaks: one backup, or one administrator, has both |
| Two services and a token | Our pick |

The cost: the roll remembers which token it gave Meera, so that she can come back for it. Someone who gets hold of both databases can join them. Step 10 comes back to that.

And the box can still read every choice.

## Step 4: Seal the choice on the phone {#seal}

On day three, one person on the ballot box staff runs a query, and sees that Lena is ahead. Worse, that person and one from the roll can together look up how Meera voted.

> Think first: How do we store a choice that our own staff can't read?

HTTPS, the encryption on the connection, isn't enough. It protects the trip, and the choice is in the open again on our server. Encrypting the database doesn't help either, because our own servers hold that key.

So seal the choice before it leaves the phone. **Public-key encryption** uses a pair of keys. The public key can only seal, and every phone has it. The private key opens, and it stays offline, on a machine with no network, until voting ends.

There's a trap here. With two candidates, only two names can be inside. If sealing "Lena" always gave the same result, anyone could seal both names with the public key, and see which one matches. So each phone mixes a fresh random number into its vote.

{{figure: two-sealed}}

Two votes for Lena now look nothing alike. The box stores a token and a sealed ballot. It can read neither a name nor a choice.

Leaving the choice plain and trusting two separate teams would be simpler. But the staff would see running totals all week, and two people together could look up any vote.

Sealing costs us something. We can't look inside a ballot, even to check it. If the private key is lost, so is the election.

And the app itself still sees the pick, so whoever makes the app could leak it. Go deeper comes back to that.

And somebody still has to open the ballots to count them.

## Step 5: Count without opening a ballot {#add}

To count, someone opens Meera's ballot. There it is: her token, and "Lena". The roll knows whose token that is.

> Think first: Opening a ballot shows the choice next to its token. How can we get the total without opening any?

Add the ballots up while they're still sealed, and open only the total. It sounds impossible, so try it with three voters: Meera and Priya vote for Lena, and Joel votes for Omar.

First, write a vote as numbers: a 1 beside your pick, and a 0 beside everyone else. In Lena's column, that's 1, 0 and 1.

> Know first: a **mask** is a secret random number that a phone adds to its vote. Meera's 1 with the mask 37 becomes 38. Someone who sees 38 can't tell a 1 with mask 37 from a 0 with mask 38.

{{figure: sealed-sum}}

We only see the sealed votes: 38, 52 and 82. They add up to 172. The three masks, 37, 52 and 81, add up to 170. Take one from the other, and 2 is left: Lena's votes.

No single vote was opened.

In this toy, someone has to be told the sum of the masks. In the real scheme, nobody is told anything. Each ballot carries its mask in a form that only the private key can use. Add the ballots, and those forms add up too. The key is used only on their sum.

Encryption that lets you add sealed numbers is called **homomorphic encryption**. A tally job adds each candidate's column, and needs no key for it. Then the private key is used twice, once on Lena's sealed total and once on Omar's. It's never used on a ballot.

| Option | Verdict |
|---|---|
| Open every ballot and count | Breaks: whoever opens them sees each choice next to its token |
| Shuffle the sealed ballots, then open them | Works at a cost: whoever shuffles knows the order, so it takes several shufflers who each prove their work |
| Add them sealed, open the totals | Our pick |

The cost: it only works when counting is adding. A pick from a list is fine. A ranking or a written-in name isn't.

And nobody ever looks inside a ballot now. So who notices one that holds something other than a 0 or a 1?

## Step 6: Refuse a ballot worth 100 votes {#proof}

Joel changes his app. In place of a 0 for Lena, it seals 100. The sum opens to 102 votes from three voters. Among {{votes}}, nobody could even say which ballot did it.

> Think first: The box can't read a sealed ballot. How can it refuse one that holds 100 votes?

Checking the pick in the app is no use, since Joel runs his own app. Comparing the total with the number of voters is weak too. At best it shows that something is wrong, not which ballot. And Joel can hide even that: he seals 100 for Lena and minus 99 for Omar, which add up to one vote.

So each phone must prove that its ballot is fair, without showing it. It sends a **zero-knowledge proof**: a piece of maths that convinces anyone a statement is true, and gives away nothing else. Here the statement is "each number is a 0 or a 1, and together they make one pick".

{{figure: hundred}}

The ballot box checks the proof before it saves. No proof can be made for Joel's 100, so his ballot is refused.

The proof is also made for one token. If someone copies Meera's sealed ballot and sends it with their own token, the proof fails.

Opening a random sample of ballots wouldn't do. It opens real votes, and it's likely to miss one bad ballot among millions.

The proof costs time. Checking one ballot keeps a processor core busy for {{proof_ms}}, many times the work of saving it. Remember that for the last minutes.

One weak spot is left. We only open totals because we say so. The private key could open Meera's ballot just as easily.

## Step 7: Share the key among five people {#trustees}

No single person may be able to see how someone voted. Whoever holds the private key can.

> Think first: Whoever holds the private key can open any ballot. Who should hold it?

Nobody, on their own. Pick five **trustees**: one from Lena's side, one from Omar's, an auditor, and two members. Each makes a share of the key on their own machine.

Any three shares can open something together, and two can't. This is **threshold decryption**: opening takes a set number of shares.

{{figure: key-shares}}

The whole key never exists in one place, not even at the end. Each trustee uses their share on the sealed total and sends back a partial result. Any three partial results give the count.

Before using a share, each trustee checks what they were handed. It must be a total, and not one ballot. That's why the trustees shouldn't all work for us.

| Option | Verdict |
|---|---|
| One trusted person, with the key in a safe | Breaks: one person can open any ballot, or lose the key |
| Five shares, and all five are needed | Works at a cost: hardest to abuse, but one lost share and nobody can ever count |
| Five shares, any three will do | Our pick |

The cost is trust in a group. Three trustees who conspire can open any ballot. If three shares are lost, nobody can count. So choosing people who wouldn't conspire is part of the design.

No one person can open a ballot now. Next, the happy path breaks.

## Step 8: Make a second tap harmless {#lost-reply}

It's 17:52 on Monday. The box saves Meera's ballot, but her train enters a tunnel and the reply is lost. She taps again, and reads "this token has been used". Did her vote count, or did someone else use her token?

> Think first: Meera's reply was lost and she taps Cast again. What should the ballot box say?

The count is right, but the answer is useless to her. A better one is the answer she missed.

So the box answers every saved ballot with a **receipt**: a short code worked out from the sealed ballot, and signed by the box. Meera's phone keeps the sealed ballot until it has that receipt. When she taps again, it sends the very same ballot.

{{figure: tunnel}}

The box tries to save it, and the unique constraint refuses. It then compares the two ballots. They're the same, so it sends the same receipt. If the first try never arrived, the second is simply the first.

That makes a cast **idempotent**: sending it twice has the same result as sending it once.

What if a different ballot comes with a used token? The first one stands. The voter is told so, and shown the receipt of the ballot that's in. That's what Meera's laptop would show her.

Replacing the first ballot with the second would break the rule that the first vote is final. An old copy that arrives late could also push out a newer one.

The receipt shows that a ballot is in, never what's in it. One risk is left: that ballot sits on a single machine, and machines die.

## Step 9: Keep a ballot when a machine dies {#two-copies}

Meera has her receipt. That evening, the disk of the ballot database dies. Her ballot was on no other machine, so it's gone, and she still thinks she voted.

> Think first: Meera has a receipt. What must be true before we send it, so that one dead machine can't make it a lie?

A receipt is a promise. So the box sends it only when the ballot is on two machines.

Give the ballot database two copies, each on its own machine, so three machines in all. The primary, the one that takes the writes, sends every ballot to both copies. It answers as soon as one of them has it, since the ballot is then on two machines. Waiting for a second machine before saying "saved" is **synchronous replication**.

{{figure: dead-machine}}

If the primary dies, the copy that has every confirmed ballot takes over. Two machines are still up, so the box can go on giving receipts.

| Option | Verdict |
|---|---|
| Back up the database every night | Breaks: a disk that dies in the evening takes the day's ballots with it |
| Copies that catch up a moment later | Breaks: the primary can die after the receipt and before the copy |
| One copy, and wait for it | Works at a cost: once either machine dies, no new ballot can get a receipt |
| Two copies, and wait for the first | Our pick |

The roll needs the same rule. Say its primary dies just after giving Meera a token, and the copy never heard of it. When she comes back, the roll gives her a second token, and she can vote twice. So the roll too answers only once a copy has the row.

Each cast now waits for one short trip to another machine, and each database takes three machines.

Two dead machines are still a problem. The last one may be behind, so it doesn't take over, and the box gives no receipts until another is back. The app says "not saved yet", and keeps trying. If both dead machines are lost for good, so is any ballot that only those two had.

Meera now has a safe ballot, and a receipt from us. Why should she, or Omar, believe the total?

## Step 10: Let anyone check the count {#board}

We announce that Lena won. Omar's supporters ask why they should believe us. So far, they have only our word.

> Think first: We say Lena won. What could we publish so that anyone can redo the count, and no vote is shown?

Publish the evidence. A **bulletin board** is a public list that only grows. Each ballot goes on it with its token, its proof and its receipt, and no name. Our tally job now reads this list, the same one everybody sees.

Each entry also carries a hash, a short fingerprint, of the entry before it.

{{figure: public-list}}

If we changed entry 42, its fingerprint would change, and so would every one after it. Anyone who saved a copy of the list would notice.

As the list grows, we sign its newest fingerprint. Both sides keep those, and compare as the week goes on. Two signed ones that don't fit show that we changed the list.

{{figure: who-checks}}

{{fig:who-checks}} lists the checks. The third is for "once": each token is signed by the roll, and none is counted twice.

The fourth redoes the count. Work out each receipt again from the ballot beside it, so we can't put another ballot next to Meera's receipt. Check each proof, add the sealed ballots, and compare the sealed totals with ours. The trustees also publish a proof that they opened those totals correctly.

The fifth needs the roll. After the close, it publishes who was given a ballot. There can't be more counted ballots than names.

Can an ordinary person do this? All {{votes}} make a list of {{board_bytes}}, which fits on a laptop.

Checking every proof takes that laptop {{audit_time}}, so it's done overnight.

Two weaker answers come up here. A total signed by an auditor leaves everyone trusting the auditor. And publishing the plain choices beside the receipts is easy to count by hand, but then Meera could show a buyer how she voted.

Say two costs out loud. First, outsiders can check that the total matches the list, but they can't check that the list holds what members cast. The box could swap a ballot that it was sent for one of its own. The roll knows every token, so it could cast on those that members took and never used.

Only members catch that, by looking up their receipt or their token. Most won't, so the check is only as good as the number who do.

Second, the list is public for good. Say someone breaks the encryption in thirty years. Every choice is then readable, beside its token. Anyone who also has the roll's table of members and tokens can put a name to each.

So once the box has shut, the roll erases which token went to whom, in its backups too. It keeps only who was given one. A copy that someone stole before then can't be erased, which is why few people may read that table.

It all works on a quiet Wednesday. The last ten minutes of Monday aren't quiet.

## Step 11: Save now, check later {#last-minutes}

A fifth of all voters come in the last ten minutes, {{close_peak}} at the busiest. If the box checks every proof as it comes, that keeps {{peak_cores}} busy.

> Think first: In the last minutes, {{close_peak}} arrive, and each ballot has {{proof_ms}} of proofs to check. What must happen before we answer the voter?

Say we have {{check_cores}} for this. For the rest of the week that's plenty: about {{quiet_rate}} come in, and one core keeps up. In the rush, the voters would stand in a line that only gets longer, minutes before the close.

{{figure: rush}}

{{fig:rush}} shows what's slow. It isn't saving. One database takes {{db_writes}}, so splitting the ballots over many databases would fix nothing.

The slow part is the proofs, and they can wait. A vote turned away at 17:59 is gone for good, while a proof can be checked at 18:20.

So before it answers, the box does only the quick checks: the token's signature, the ballot's size, and the time. Then it saves the ballot, with the unique constraint and the copy as before, and sends the receipt.

The saved, unchecked ballots form a **queue**: a line of work waiting its turn. Proof checkers take from it at their own pace. Only a ballot that passes goes on the board, to be counted.

{{figure: backlog}}

The {{check_cores}} get through the last ten minutes' ballots in {{close_backlog}}. Nobody waits for that, since the count comes later anyway.

| Option | Verdict |
|---|---|
| Rent enough cores to check every proof on the spot | Works at a cost: cheap for one evening, and fine with room to spare, but it rests on a forecast. A queue doesn't |
| A waiting room that lets voters in slowly | Breaks: whoever is still in it at the close loses their vote |
| Save now, check from a queue | Our pick |

The cost is that a receipt now means "saved", and only the board means "checked". What if a saved ballot fails its check?

It goes on the board marked as refused, outside the count, with its proof and the reason. So anyone can check that we refused it fairly.

Its token may then be used again while the box is open. Five tries is the limit, so a broken app can't fill the queue. The box's rule becomes one ballot per token that isn't refused.

The box can't write to the voter, because it doesn't know who that is. So the app keeps asking about its receipt, in the background too, until the board has it. If the ballot was refused, the app says so. Once the box has shut, a refused ballot can't be cast again.

An honest app checks its own proof before it sends. So a refusal should only meet a changed app, or a bug that shows up on day one.

Some people are still filling in their ballot when the clock reaches 18:00.

## Step 12: Close with voters still in line {#closing}

Dan opens his ballot at 17:55, and taps Cast at 18:05. Another voter taps at 17:59:58, on a slow connection, and the ballot arrives at 18:00:03. Do their votes count?

> Think first: Dan opened his ballot before 18:00 and taps Cast just after. Does his vote count, and who decides what time it was?

Do what a polling station does: whoever is in line at closing time may still vote. Here, the token is the place in line.

{{figure: last-half-hour}}

Opening a ballot is what gets a token. The roll stops giving them out at 18:00. The box takes ballots from anyone who has a token for {{grace_min}} more. So both votes count.

Whose clock decides? Never the phone's, since anyone can set a phone back. Each limit belongs to one service, and is read from that service's database clock as the row is saved. No vote depends on two clocks agreeing.

| Option | Verdict |
|---|---|
| Trust the time the phone puts on the ballot | Breaks: anyone can set a phone's clock back |
| Refuse whatever arrives after 18:00 | Works at a cost: one clear line, but it punishes slow connections, and slow servers of ours |
| Tokens until 18:00, ballots for {{grace_min}} more | Our pick |

Then the end runs in order. The box shuts, and waits for any save already under way. The checkers finish the ballots that are left, and the board gets a last entry with the number of ballots. Only then do the trustees open the totals, so no running total was ever seen.

Two people may be surprised. A member who opened a ballot on Wednesday can also cast at 18:10, because the token is the place in line. One who hasn't opened it by 18:00 is too late. So the invitation says the rule in plain words.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Names stay with the roll, along the top. Sealed ballots stay with the box, below it. The token is all that the two share.

Two flows run through it. The first is Priya's vote, on a quiet Wednesday.

{{figure: flow-cast}}

If any reply is lost on the way, her phone asks again, and gets the same token or the same receipt.

The second runs from closing time to the result.

{{figure: flow-count}}

At the same moment that the box shuts, the roll erases which token went to whom. Then it publishes the names of those who were given a ballot, in alphabetical order.

Here's what each part keeps. No single one can put a name beside a choice.

{{figure: stores}}

## In the interview {#interview}

Say the conflict early: "once" needs the name, "secret" forbids it, and "checkable" makes us show our work. Then spend your time where those three meet. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: secret from whom, may a vote change, what a ballot looks like, the closing rule |
| 5 | Steps 1 and 2: one row per vote, and the second vote |
| 13 | Steps 3 to 7: the token, the sealed choice, the sealed sum, the proof, the shared key |
| 12 | Steps 8 to 10: the lost reply, the dead machine, the public list |
| 10 | Steps 11 and 12: the rush and the close |

You don't need the maths. Say what each tool promises, and show the three-voter sum. An interviewer who wants more will ask.

Expect a push on one of these. Each is answered under Go deeper.

- What if the phone itself is lying?
- What if someone makes Meera vote in front of them?
- Can the two services' logs give her away?
- The database dies five minutes before the close. What does a voter see?
- What changes for ranked votes?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one row, "Meera, Lena". Each promise broke the design that kept the last one.

1. One vote: a unique constraint, since the save must be the check.
2. No name on a ballot: a token, given out by one service and spent at another.
3. No choice we can read: sealed on the phone, added up sealed, and only totals opened.
4. No unfair ballot: a proof with each one.
5. No single key holder: five shares, any three.
6. A lost reply or a dead machine: the same receipt again, sent only once two machines have the ballot.
7. A total that others can check: a public list of sealed ballots.
8. The rush and the close: save now and check later, and let those in line finish.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Can you trust the phone? {#phone}

Everything so far trusts the app to seal what Meera picked. A bad app could show "Lena" and seal "Omar", with a perfect proof.

So let her test it. The app seals her pick and shows a code for the sealed ballot. Only then does she choose: cast it, or have it opened.

To open one, the app must give up its random number. A second device seals the same pick with that number, and must get the same code.

{{figure: cast-or-check}}

An opened ballot is thrown away, and a new one is sealed. The app has to commit before it knows which way she'll go. So she shouldn't be easy to guess: she flips a coin each time, heads to test and tails to cast.

Few people will test. But an app that cheats widely meets the few who do. If one voter in a hundred flips that coin, an app that changes a thousand votes almost surely gets caught. One that cheats a single voter probably doesn't.

This test can't catch an app that seals the right pick and also sends it to someone. That's a limit of the whole design. It helps to publish the app's code, and to have an outside team build it and check what members install.

### Someone watching, or buying votes {#pressure}

The receipt shows no choice, so Meera can't sell it. But a changed app could save the random number it used, and prove to a buyer what's inside. And someone can stand beside her while she votes.

One partial answer is to let members vote again, and count only the last ballot. Whoever pressed Meera can't know whether she voted again later. It changes our rules: the box keeps every ballot for a token, in order, and only the last one is added. The board would show that a token voted twice, so hiding that takes more work.

Nothing fully fixes this for voting at home. So this design suits a society, and not a government.

### Other ways a name leaks {#leaks}

The two services never share a name, but their logs share a clock.

{{figure: log-times}}

Meera got a token at 10:02:11, and token kx7q was used 51 seconds later. On a quiet morning, that's a good guess. So neither service keeps exact times or network addresses for longer than it must, and each log stays with its own staff. Ballots also reach the board in shuffled batches, so their order gives no times away.

Small totals leak too. If a branch has three voters and all three chose Lena, the total tells you everything. Report small groups together.

A **blind signature** goes further. The phone hides its token number, the roll signs without seeing it, and the phone uncovers the signed number. Then even the roll can't match a token to Meera. The cost is that a phone that dies with its secret can't get the token back.

### What if our own services cheat? {#insiders}

The board shows that a total matches a list. {{fig:cheats}} shows how the list itself could be wrong, and who can prove it.

{{figure: cheats}}

The last row is the weak one. The roll keeps the table of members and tokens, so it can cast on a token that was taken and never used. That member finds a ballot under her token. She knows that it isn't hers, but can't prove it.

A signing key on the phone helps. The roll then signs the public half of a key that the phone made, and that's the token. The phone signs its ballot with the private half. Now the box can't swap a ballot, and the roll can't cast on a member's token, because neither can sign for the phone.

The roll could still sign a key of its own, and vote with that. So after the close it also publishes every token it gave out, without names. An extra one makes that list longer than the list of names. A member whose token is missing has the roll's signature to show, and one who never came sees their own name.

The cost is again the lost phone: a new one can't use the old token.

### An outage just before the close {#outage}

At 17:55, the ballot database's primary dies.

{{figure: takeover}}

Who notices? A few small watcher programs, on machines of their own, ask the primary for a sign of life every second. When most of them have heard nothing for five seconds, they put a copy in charge. Copies take ballots in order, so the one that's further ahead has every confirmed ballot.

Until then, casts fail. The app shows "not saved yet, trying again", and never "voted". It waits a random time before each retry, a little longer each time. Without that, every phone would come back in the same second.

The old primary may come back and think it's still in charge. It can't confirm a ballot, because the copies now follow the new one and refuse the old.

A flood of junk requests is the other danger. The roll answers only signed-in members, a few times a minute each. The box throws out anything without a valid token signature before it touches the database.

If the outage is long, the rules must already say who may extend the close, and by how much. Both limits then move together. Don't decide it on the night, while someone is losing.

### Who writes the board? {#one-writer}

Each entry holds the fingerprint of the one before, so entries must be written one at a time. The checkers do the slow work side by side, then hand their results to one writer. Adding an entry is quick, so one is enough.

If the writer dies, a stand-in takes over. Each entry has the next number, and the store takes each number once. So a late write from the old writer is refused. The new one starts from the last entry it finds.

A checker can die halfway through a ballot. Each ballot is lent to a checker for a minute. If no answer comes, another takes it. Two may then check the same ballot, which is harmless, because the writer lists each receipt once.

### Making the key and opening the totals {#key-day}

If one machine made the key and cut it up, that machine would have seen it all. Instead, each trustee makes a secret of their own and sends pieces of it to the other four. The pieces add up to five shares and one public key, and nobody ever sees the private one.

Before voting opens, rehearse. Seal a few test ballots, add them, and open the total with three shares. A share that doesn't work is found then, and not on Monday night.

A trustee could send a wrong partial result, by mistake or on purpose. Each result comes with a proof that the right share was used, so a wrong one shows. Another trustee takes that one's place.

### Ranked votes and other ways {#other-ways}

Ranked votes and written-in names don't add up as numbers, so they need the shuffle from step 5. Several independent shufflers take turns, each mixes the sealed ballots and proves that none was changed. That's a **mix-net**.

Then the ballots can be opened, because nobody knows whose is whose. If even one shuffler is honest, the order is lost.

A club of fifty needs none of this. Two people who watch each other, a token and a plain list are enough, if the members accept that those two could look.

Paper is the strongest second record. If voters can print and post a slip, a recount doesn't depend on our software at all. That works at a polling station, and is hard to do from home.
