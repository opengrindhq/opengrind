## The question {#question}

A mobile game sells coins, single items and a monthly pass. Players pay through their phone's app store, never to us directly. Design the system that gives each player what they paid for, exactly once, on every device they sign in on. It must also take things back after a refund.

{{figure: question}}

We'll follow one purchase. Maya buys a pack of 500 coins on her phone, and we'll call that purchase P-81.

Here's one problem to keep in mind. Just after Maya pays, her train enters a tunnel, and the phone shuts the game. The store has her money. The phone knows, but it can't tell anyone, and we have heard nothing.

How do her 500 coins still reach her, and only once? What if the phone never comes back? Steps 3 to 5 answer it, one break at a time.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What do players buy with real money? | Packs of coins, single items such as a skin, and a monthly VIP pass. Coins are then spent inside the game. |
| Who takes the money? | The phone platform's app store, always. We never see a card. We sell through two stores. |
| Does a player have one account on all their devices? | Yes. They sign in, and the same coins and items show everywhere. |
| How soon must the coins show up? | Within a few seconds on a good connection. After a dropped one, later is fine, but never lost. |
| Who decides on a refund? | The store does. We hear about it afterwards. |
| Can players get coins without paying? | Yes, a few for each match they win. Our server decides how many, never the phone. |

The system does four things. It grants each paid purchase once, and only after the store confirms it. It shows the same coins, items and pass on every device.

It takes back what a refunded purchase gave. And it keeps a record that explains every coin a player has.

We're not taking card payments, setting prices or working out taxes. The store does all three. Trading between players is out too, and so is catching stolen cards: the store does that, and we see the result as a refund.

## The numbers that matter {#numbers}

There are {{daily_players}}, and only a few in a hundred buy anything. On a busy evening that's {{peak_purchases}}. So we can afford to ask the store about every single one while the player waits.

Coins move far more often, because players win and spend them all evening: {{peak_changes}}. One database takes about {{db_writes}} of this size. So everything about a player can live in one database, and be saved together. Steps 3, 6 and 7 all lean on that.

What does grow is the history of those coins, by {{history_year}} a year. Step 6 deals with it.

{{all-numbers}}

## Step 1: Sell a pack of coins {#sell-coins}

Maya buys 500 coins on her phone. When she opens the game on her tablet, they must be there too.

> Think first: Maya buys coins on her phone and opens the game on her tablet. Where should her coins be kept?

If they sit in the game's files on her phone, the tablet shows none. If she loses the phone, she loses the coins. So they belong on our server, as {{fig:where-coins-live}} shows.

{{figure: where-coins-live}}

Here's the simplest design that works. The game opens the store's payment sheet, the screen where Maya confirms and pays. The store takes her money and tells the phone it's paid.

Then the phone tells our game server "Maya bought 500 coins". The server adds 500 to Maya's row in a database. Every device asks the server for her coins, and never trusts its own files.

So the store has the money and we have the coins. The only link between the two is a phone.

The cost is that players need a connection to buy or spend. That's fine for an online game. The bigger trouble is that our server believes whatever a phone tells it.

## Step 2: Check with the store before granting {#ask-the-store}

Leo runs a changed copy of our game. It sends "Leo bought 500 coins" to our server, and Leo never paid anyone. Today he gets his coins.

> Think first: Leo's changed game tells our server he bought 500 coins. How does the server find out whether he paid?

| Option | Verdict |
|---|---|
| Let the game check the purchase before it calls us | Breaks: Leo changed the game, so he can take the check out |
| Encrypt the call from the phone | Breaks: the lie is made on Leo's own phone, before anything is encrypted |
| Check only the store's signature, a mark that nobody else can make | Works at a cost: it proves the store wrote it, but not that the money hasn't been refunded since |
| Ask the store from our server | Our pick |

When someone pays, the store gives the phone a **receipt**: proof of the purchase. The phone passes it to our server. Our server then asks the store about it directly, one server to another, where Leo can't interfere.

{{figure: false-claim}}

For Maya's receipt, the store answers with the purchase id and four facts: is it paid, for which game, which product, and which player. Each one stops a different trick.

{{figure: store-answer}}

The last fact needs help from us. When the game opens the payment sheet, it attaches Maya's player id. The store keeps it with the purchase and hands it back in every answer. So if Leo sends a copy of Maya's receipt, the coins go to Maya.

Our server also keeps its own list of products. The store says "coins-500", and our list says that product gives 500 coins. Whatever number the phone claims is ignored.

This costs one call to the store for every purchase, usually well under a second. At {{peak_purchases}}, that's easy. If the store doesn't answer, nothing is granted yet. Go deeper says what the player sees meanwhile.

Now Leo's lies fail. But Maya's receipt is real, and it's real every time it's sent.

## Step 3: Grant each purchase only once {#grant-once}

Our server grants P-81, but the reply never reaches Maya's phone. So the phone sends the same receipt again. The store says "paid" again, because it is, and now Maya has 1,000 coins.

{{figure: lost-reply@coins-only}}

> Think first: The reply is lost, so Maya's phone sends the same receipt twice. How does she end up with 500 coins, not 1,000?

We need to recognise a repeat. The store already gives each purchase its own id, so we use that as an **idempotency key**: a value that marks repeats of the same request. An id made up by the phone won't do. After a restart the phone would make a new one for the same purchase, and Leo could make as many as he liked.

So we add a purchases table, which allows each purchase id once. Then we save the purchase and the coins together.

```sql
BEGIN;
INSERT INTO purchases (purchase_id, player, product, state)
VALUES ('P-81', 'Maya', 'coins-500', 'granted')
ON CONFLICT (purchase_id) DO NOTHING;

-- only if that added a row
UPDATE players SET coins = coins + 500 WHERE player = 'Maya';
COMMIT;
```

Everything between `BEGIN` and `COMMIT` is one transaction: a group of changes saved all together or not at all. {{fig:grant-sql}} shows the two rows it leaves behind.

{{figure: grant-sql}}

"Together" is the part that matters. Here's what goes wrong without it.

| Option | Verdict |
|---|---|
| Look for P-81, then add the coins if it isn't there | Breaks: two copies arrive together, both find nothing, and both add 500 |
| Save P-81, then add the coins as a separate change | Breaks: a crash in between marks P-81 as done, and Maya never gets her coins |
| Save both in one transaction, each id allowed once | Our pick |

Now the second receipt finds P-81 already there, and adds nothing. The server replies with whatever the row says. Here that's "granted", so the phone can stop asking.

{{figure: lost-reply@with-row}}

One transaction is enough because one database is enough. It takes {{db_writes}}, and we need {{peak_changes}}.

It costs a row for every purchase, kept for as long as the game runs.

And "granted" is a promise. If the database's disk dies a second later, the grant must not die with it.

So we keep a standby, a second copy of the database that can take over. Every change must reach it before we answer anyone. That adds a few milliseconds.

Sending a receipt twice is now harmless. But somebody still has to send it at least once.

## Step 4: Survive a connection lost after paying {#close-last}

Now the train enters the tunnel. Maya has paid, but the receipt never leaves her phone, and then the phone shuts the game. The store has her money, and we know nothing.

> Think first: Maya pays, and her phone loses its connection before we hear about it. How does the purchase still reach us?

The store helps here. It keeps each purchase open until the game says it's finished with it. Until then, the game can ask the store's software on the phone, "what's still open?", and get the receipt again.

So everything depends on when the game closes the purchase. Suppose it closes P-81 as soon as Maya has paid.

{{figure: tunnel@close-first}}

After the tunnel the game starts again and asks what's open. Nothing is. The one place that remembered P-81 has been told to forget it.

So the game closes a purchase last, and only after our server has replied. That gives a fixed order: pay, send, grant, reply, close. Each time the game starts, or the connection comes back, it sends the receipt of every open purchase again.

{{figure: tunnel@close-after}}

You could also save the receipt in the game's own files and retry from there. That works until the game is deleted. The store already keeps a copy for us, so we use that one.

Now cut the purchase off after any moment, and see what the next start does.

{{figure: cut-points}}

In {{fig:cut-points}}, every cut before the close leaves P-81 open, so the receipt is sent again. That's **at-least-once delivery**: a message is sent until it's confirmed, so it may arrive more than once. Step 3 makes the extra copies harmless.

Put the two together, and each purchase is granted no more than once. And it's granted once, if this phone comes back in time.

That "if" is the cost. Until Maya opens the game again, she has paid and has no coins. Some stores also give the money back when a purchase stays open too long, {{open_days}} for one of them. That's fair to Maya, but it's a lost sale, and it all still waits for one phone.

## Step 5: Hear about a purchase without the phone {#store-calls-us}

Maya drops the phone in the tunnel, and it breaks. At home she opens the game on her tablet. It's from the other phone platform, so it has a different app store, which has never heard of P-81. She has paid, and nothing she owns will send that receipt.

> Think first: Maya's phone is broken for good, and she opens the game on her tablet. Who else knows that she paid?

The store does, so let the store tell us. We could ask it about every player every few minutes. But that's {{poll_day}}, nearly all with nothing new.

Instead the store calls an address on our server when something happens. That's a **webhook**. We make sure these messages are switched on for coin packs, and not only for subscriptions.

A small service, the message receiver, answers at that address. It does as little as possible: check, save, answer. A few workers, programs that run in the background, do the rest.

{{figure: message-flow}}

Three details in {{fig:message-flow}} matter.

- It saves before it answers. Once we say "got it", the store stops sending. So the message must already be in our inbox, a table in our database.
- It checks who is calling. Anyone can call a public address. The store signs its messages, and we drop any without a good signature.
- The message is only a hint. Messages can arrive late, twice or out of order. So the worker never acts on what the message says. It asks the store how the purchase stands right now, then grants it exactly as step 3 does.

The store's answer names Maya as the player, so no signed-in phone is needed. The tablet shows 500 coins. Where the store lets a server close a purchase, the worker closes it too, so it isn't refunded for staying open.

Now two messengers lead to the same check and the same grant. Whichever comes second changes nothing.

{{figure: ways-to-hear@store-calls-us}}

The cost is an inbox to look after. If a worker dies with a message in hand, another worker takes it after {{lease_min}}. If the first one had already granted P-81, the second finds the row and does nothing. And if the oldest message has waited more than a few minutes, an alert goes to a person.

One gap stays open. A purchase that carries no player id can't be given to anyone this way. It waits for a signed-in phone to send its receipt.

## Step 6: Explain every coin a player has {#coin-history}

Two days later, Maya writes to support: "I paid for 500 coins and I have 100." Her row says 100. Did we lose her coins, or did she spend them? One number can't say.

> Think first: Maya paid for 500 coins and has 100 left. What must we have saved to explain that to her?

The purchases table shows 500 coming in, but nothing going out. Server logs might show the rest, but logs get deleted and can miss lines. So neither can prove where the coins went.

Keep a **ledger**: a list of every change to a player's coins, where rows are added and never edited. Each row says how many coins, and why.

{{figure: coin-rows@coin-history}}

{{fig:coin-rows}} answers Maya. She bought a pack, and two days later she bought a sword for 400.

Her balance is the sum of her rows. Adding them up on every screen would be slow, so we also keep the sum in her player row. The two are always changed in the same transaction, so they can't drift apart. Here's the sword:

```sql
BEGIN;
-- FOR UPDATE locks Maya's row: any other spend of hers waits until COMMIT
SELECT coins FROM players WHERE player = 'Maya' FOR UPDATE;

-- only if S-12 isn't in the ledger yet, and she has at least 400
INSERT INTO ledger (player, event_id, change, why)
VALUES ('Maya', 'S-12', -400, 'the sword');
UPDATE players SET coins = coins - 400 WHERE player = 'Maya';
INSERT INTO owned_items (player, item, came_from)
VALUES ('Maya', 'sword', 'spend S-12');
COMMIT;
```

An item is a row too, in an owned-items table, with what paid for it. A skin bought with real money points at its purchase instead. The grant from step 3 also gains a line: next to P-81 and the new balance, it adds a ledger row of plus 500.

S-12 is this spend's own id. The ledger allows each `event_id` once per player, so a repeated spend adds nothing.

Coins that Maya wins in a match get a row as well, with the match's id, so one match can't pay twice. Our server decides how many, from the match it ran. The phone never does.

The cost is size. The ledger grows with every coin won or spent: {{history_year}} a year, or about {{history_year_bytes}}. So rows older than a few months move to cheaper storage, where support can still read them. One row with their sum stays behind, so the rows we keep still add up to the balance.

Every row so far is something Maya did. The store can also change its mind.

## Step 7: Take back a refunded purchase {#refund}

On 10 February the store refunds P-81, and gives Maya her money back. We should take back 500 coins. But she has only 100, because the rest became a sword.

> Think first: The store refunds Maya's 500 coins, and she has already spent 400. What do we take back?

Hearing about it is the easy part. A refund arrives as a purchase did: a message, the inbox, and a question to the store. This time the store answers "refunded".

What to do then is a choice, and {{fig:after-refund}} puts four of them side by side.

{{figure: after-refund}}

| Option | Verdict |
|---|---|
| Take the 100 coins she has left, and stop at zero | Breaks: buy, spend, refund, and repeat. Every round gives a free sword, and she never owes a thing |
| Take back the sword | Works at a cost: we must pick which of the things she bought to remove, and she may have used it up |
| Block her account | Works at a cost: many refunds are honest, such as a parent whose child bought the coins |
| Let the balance go below zero | Our pick |

So the worker takes back the full 500. It doesn't delete the old row, because then nothing would explain the sword. It adds a **reversal**: a new row that cancels an old one.

{{figure: coin-rows@refund}}

Maya is now at minus 400. She keeps the sword and can keep playing, but she can't spend until she's above zero again. She wins a match, our server gives her 50 coins, and she's at minus 350.

A refund message can come twice, and two workers may hold a copy each. If both first look and see "granted", both could take 500. So looking and changing are one step:

```sql
BEGIN;
UPDATE purchases SET state = 'refunded'
WHERE purchase_id = 'P-81' AND state = 'granted';

-- only if that changed a row
INSERT INTO ledger (player, change, why) VALUES ('Maya', -500, 'refund of P-81');
UPDATE players SET coins = coins - 500 WHERE player = 'Maya';
COMMIT;
```

The database lets one update through at a time. The second one finds no granted row, changes nothing, and adds nothing.

If a purchase gave an item directly, such as a skin, there's no balance to lower. The item's row is marked as taken back, and the item leaves her account.

The cost: a player who never comes back keeps the sword for free. And debt alone doesn't stop a determined one. She can buy two packs, climb above zero, buy another sword, and refund both. So the ledger shows us who refunds again and again, and we stop selling to that account.

Coins are bought once. The VIP pass is paid for again every month, and it has to end.

## Step 8: Keep a subscription going, and end it on time {#pass-until}

Maya's VIP pass renews every month. The store charges her while she sleeps, with no game open. If she cancels, the pass must stop when the month she paid for ends.

> Think first: Maya's pass renews every month with no phone involved. What do we save, so that it stops by itself if she stops paying?

The first idea is a VIP flag, switched on and off by the store's messages. It fails the day one message is lost. If "ended" never arrives, Maya stays VIP for ever without paying.

So store a date in place of a yes or no. Each subscription gets an **entitlement**: a record of what a player may use, and until when. Maya's says VIP, paid until 1 March, active. When the game needs to know, our server compares that date with its own clock, never the phone's.

{{figure: pass-dates}}

{{fig:pass-dates}} shows three ways the month can end.

- She pays again. The store's message puts her pass in the inbox. The worker asks the store, and copies the new date, 1 April.
- She cancels. We change nothing yet, because she paid until 1 March. When the date passes we ask the store, it says the pass is over, and the worker marks the row ended.
- We hear nothing, and the store doesn't answer when we ask. The pass stays on for up to {{quiet_margin}} more, then it stops.

Who asks, when no message comes? A small job looks every minute for passes that are past their date and still active. In one transaction it marks each one "asking" and puts it in the inbox, so no pass is queued twice. The worker sets the row back to active with a new date, or to ended.

That gives one rule. Maya is VIP while her row isn't marked ended, and its date is less than {{quiet_margin}} ago.

Two other cases fit the same rule. When a card is refused, some stores give the player a few more days to fix it. The store's answer holds that later date, and we copy it. And when a pass is refunded, the worker marks it ended at once.

The cost is that a player whose pass has ended may keep it up to {{quiet_margin}} too long, on a day when the store is down. An extra day costs us almost nothing. Cutting off someone who paid costs us a customer.

So far we have read only one store's answers and messages. Maya's tablet speaks to the other one.

## Step 9: Sell through a second store {#second-store}

Maya buys coins on her tablet, through the other platform's store. Its receipts look different, and its messages use other words. And nothing stops it from having a P-81 of its own.

> Think first: The tablet's store has different receipts, different messages and its own purchase ids. What has to change in our design?

We could build a second purchase system beside the first. Then the rules for grants and refunds are written twice, and one day they differ.

Instead, write one **adapter** for each store: a small piece of code that asks its store, and turns the answer into a shape we choose. {{fig:two-answers}} shows both stores' answers about their own P-81. One is Maya's. The other belongs to Noor, another player, who bought in the second store.

{{figure: two-answers}}

Everything behind the adapters stays as it was: the grant, the ledger, the refund and the pass. The receiver needs a little care too, because each store signs its messages in its own way.

One thing does change. The key was the purchase id, and now it's the store and the purchase id together. With the id alone, we'd take Noor's P-81 for a repeat of Maya's. Noor would pay and get nothing.

Every ledger row and owned item that points at a purchase carries both as well.

Coins from either store land in the same account.

Passes need one more rule. Maya could buy VIP in both stores, so each subscription keeps its own row and its own date. She's VIP while any of them is paid. With one date per player, the pass that ends first could overwrite the one still running.

The cost is that stores don't all allow the same things. One lets our server close a purchase, and another lets only the phone do it. Each adapter says what its store can't do, and the worker skips that part.

Every path so far starts with somebody telling us something.

## Step 10: Find what every message missed {#compare-lists}

We release a bug on a Friday. All weekend, the message receiver answers "got it" and then throws the message away. The store thinks we have them all, so it never sends them again. Some of them were refunds.

> Think first: Our server threw the store's messages away all weekend, and the store won't send them again. How do we find out what we missed?

Phones will send some purchases again, the ones still open. But we can't count on a phone to tell us about a refund. And asking the store to try for longer doesn't help, because it stops once we answer.

So stop waiting to be told, and go and look. Stores keep lists we can fetch, but not all the same ones. One may list every message it tried to send us, and another only its refunds.

Every night, a job fetches what each store has, through its adapter. It matches the list to our own rows by store and purchase id. Comparing two records of the same events and fixing what differs is **reconciliation**.

{{figure: two-lists}}

{{fig:two-lists}} shows a store that lists its messages. P-81 is refunded on both sides, so there's nothing to do. P-85 was refunded at the store but is still granted here. P-88 was bought, and we have no row for it.

A store that lists only refunds would show P-81 and P-85, but never P-88. There, a purchase whose message we lost waits for its phone. If the phone never comes, that store may pay the player back for a purchase left open. A lost renewal needs no list, because the pass job asks when the date passes.

The job doesn't fix anything itself. It puts P-85 and P-88 in the inbox, and the same workers ask the store and change what's wrong. So there's still only one way to change what a player owns.

Each night covers the last {{compare_days}}, so if one night's run fails, the next one covers it. That gives us a third way to hear.

{{figure: ways-to-hear@compare-lists}}

The cost is time: what we find this way can be about a day late. And it finds only what a store lists.

The store's sales reports help with the rest, a little. They come later, and often as totals with no player named. So we use them for one check: do the coin packs sold match the coin packs we granted? If not, a person looks.

One question remains, from the other side: did we ever grant something the store never sold? The lists can't show that, since a normal purchase may not be on them.

So each night the job also asks the store about a small sample of new grants. If the store doesn't know one, our check has a hole, and an alert goes off. A sample finds a hole that lets many bad grants through. A rare one can slip past it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

News of a purchase comes from the phone, the store's messages or the nightly job. All three lead to the same question to the store, and the same transaction in one database. The game server runs as a few copies, and none of them keeps anything of its own, so any copy can fail.

The first flow is a purchase on a normal day. Noor buys 500 coins, P-95, on a good connection.

{{figure: flow-buy}}

A little later the store's own message about P-95 arrives. A worker asks the store, finds the row already granted, and changes nothing.

The second is a refund. A week later the store refunds Noor, who hasn't spent her coins.

{{figure: flow-refund}}

The next time Noor's game loads her account, on any device, it shows the new balance and says why it changed.

Here's what the database keeps.

{{figure: stores}}

## In the interview {#interview}

Draw the happy path early: four arrows and one database. Then break it yourself, one arrow at a time, before you're asked. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who takes the money, what is sold, and what "never lost" means |
| 12 | Steps 1 to 3: coins on the server, asking the store, one grant per purchase |
| 10 | Steps 4 and 5: closing last, and the store's own messages |
| 10 | Steps 6 and 7: the ledger and refunds |
| 8 | Steps 8 to 10: the pass, the second store, the nightly check |

Don't spend long on sizes. One sum is enough: everything fits in one database, so a purchase and its coins can be saved together.

Say "at most once" and "at least once" separately. The phone and the store send at least once. The purchase row makes it count at most once. Many people say "exactly once" and can't point at the two halves.

Expect a push on one of these. Each is answered under Go deeper.

- The store is down. What does the player see?
- A refund is handled before its grant. What happens?
- Two workers save different answers. Which one wins?
- The database dies just after you say "granted". Is the purchase lost?

What each level should show:

{{levels}}

## Recap {#recap}

We drew one purchase in four arrows, and broke it a different way each time.

1. Coins live on our server, so every device agrees.
2. A phone can lie: ask the store, one server to another.
3. A phone can repeat itself: save the purchase id and the coins together, each id once.
4. A phone can go silent: close the purchase last, so it's offered again.
5. A phone can break: let the store tell us too.
6. One number explains nothing: keep a row for every change.
7. The store can take the money back: add a row that cancels, and let the balance go below zero.
8. A pass must end by itself: store a date.
9. Stores differ: put each behind an adapter, and make the store part of the key.
10. Every message can be lost: compare lists each night.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the store doesn't answer {#store-silent}

Maya's receipt arrives, our server asks the store, and nothing comes back. We wait {{store_wait}} at most. A player watching a spinner won't wait much longer.

Then the server saves the receipt in the inbox, and tells the phone "we have your receipt and we're checking it". It doesn't say "paid", because the receipt could be Leo's. And it doesn't say "granted", so the phone keeps the purchase open. From here a worker does the asking.

{{figure: slow-store}}

The worker waits longer after each failed try, as {{fig:slow-store}} shows, and adds a little random time. That's **exponential backoff**. Without it, every waiting message would be tried at the same moment, just as the store is getting back up.

Could we grant first and check later? That's tempting for a well-known player. But then an outage at the store is a gift to Leo.

Coins can be spent in seconds, and a sword given to a friend is hard to get back. So nothing is granted on hope.

### A refund that arrives before its grant {#early-refund}

Refunds and grants take different paths, so they can cross. Our game server asks about P-81, hears "paid", and then stalls for a minute. Meanwhile the store refunds P-81, and a worker handles that first.

{{figure: refund-first}}

There's no row to change to refunded yet, so the worker adds the row itself, already marked refunded, with no coins. If the id turns out to be taken, the grant has just landed, so the worker runs step 7's refund again.

Here the worker is first. When the slow server wakes up and tries to add P-81, the id is taken. It adds nothing, and replies "refunded", as the row says. Then the phone closes the purchase.

Sometimes a store cancels a refund, when the player's bank agrees the charge was right. That comes as one more message. The worker asks, hears "paid" again, changes the row back to granted, and adds a new row of plus 500. This path needs the version check in the next part, so that an old "paid" can't undo a real refund.

### Two workers and an old answer {#two-workers}

A slow worker asks about Maya's pass and hears "until 1 March", then stalls. The pass renews, and a quick worker hears "until 1 April" and saves it. The slow worker wakes up and saves its old answer over the new one. Maya loses a month she paid for.

{{figure: old-answer@versions}}

So each row carries a version number that goes up with every change. A worker reads the row's version first, then asks the store. It saves only if the version is still the one it read. This is **optimistic locking**: let both work, and refuse the one that's out of date.

In {{fig:old-answer}}, both workers read version 7. The quick one saves first, and the row becomes version 8. The slow one's save is refused, so it reads the row and asks the store again.

The order matters. If a worker asked the store first and read the version after, an old answer could travel with a new version number.

### Two devices spend the same coins {#both-spend}

Maya has 500 coins. She taps a sword on her phone, and her brother taps a shield on her tablet. Each costs 400. If both reads see 500, both spends go through.

{{figure: both-spend}}

Step 6's transaction prevents it by locking Maya's row before reading her coins. The second spend waits a few milliseconds, then sees 100 and is refused. The tablet says "not enough coins" and shows the new balance.

Spends repeat too. If the reply about the sword is lost, the phone sends the tap again. So the game gives each tap its own id, such as S-12.

With Maya's row locked, the server first looks for S-12 in her ledger. If it's there, she already has the sword, so the server changes nothing and says so again. Here a made-up id is fine, because a player who makes many only spends their own coins.

### Purchases that aren't paid yet, and test ones {#not-paid-yet}

Some purchases start before any money moves. A player may choose to pay in cash at a shop, or a child may be waiting for a parent to agree. The store calls these "pending". We grant nothing, and the game says "waiting for payment".

When the money arrives, the store sends a message, and the purchase goes through like any other.

A purchase that's never paid simply never becomes "paid". There's nothing to undo.

Each store also has a test system, where purchases look real but cost nothing. Its answers say they are tests. Our live server must refuse to grant them, or anyone with a test account gets free coins. The test server has its own database, and is the only one that accepts them.

### A player who never signed in {#no-account}

Many players start as guests. Give each guest a player id made by our server, and attach it to purchases like any other. When the guest signs in later, their id becomes the account, and everything they own is already on it.

If a guest deletes the game before that, the id is gone from the phone. The store can list what the person still owns: single items and passes. The game sends those receipts, and our server can move them to the new guest id. Coin packs usually aren't on that list once they're closed, because coins are used up.

But the store's answer still names the old guest, and step 2 uses that name to stop copied receipts. So we move a purchase only if its owner is a guest who never signed in. A copied receipt from such a guest could still take the item, and that's the risk we accept.

The purchase row then holds the new owner. A later refund follows that row, not the name in the store's answer.

So ask guests to sign in before they buy.

A few purchases carry no player id, such as one made from the store's own page with a gift code. The first signed-in phone that sends that receipt gets it. The purchase row then holds that player, so a second account can't claim it.

### When one database dies, or is too small {#more-players}

Our server says "granted", and a second later the database's machine fails. The phone has already closed P-81, so it won't send it again.

That's why step 3 waits for the standby. The database confirms a change only once the standby has it too. That goes for every change, not only grants. A store message we've answered, a refund and a spend are promises as well.

If the standby copied a few seconds later instead, those seconds would be lost. The nightly job could find the refunds, and the purchases where the store lists them. It couldn't find the swords.

The price is that a dead standby would stop every change. So keep two standbys, and wait for either one. When the first machine dies, the standby that is furthest ahead takes over, because it has everything we confirmed.

If the game grows ten times, one database is too small. Then split the players over several machines, which is **sharding**. The player id decides which one.

{{figure: split-by-player}}

A purchase, its ledger rows and the balance all belong to one player. So they stay on one machine, and one transaction still covers them. The store's answer names the player, so a worker knows where to go. If a guest's purchase was moved, the old guest's row says who has it now.

A receipt with no player id is the exception. Two accounts on two machines could both claim it. For those, one small table on a single machine records who claimed which purchase first.
