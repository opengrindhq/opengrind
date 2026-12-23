## The question {#question}

Ravi, in Mumbai, opens shop.kiln.test on his phone. Kiln is a large online shop. A phone can't connect to a name, only to an address, a number such as 203.0.113.10. So before the shop can load, something has to turn the name into its address.

Design that something, for everyone on the internet. Its answers must be right, stay right when an address changes, and keep coming while someone attacks it.

{{figure: question}}

Here's one problem to keep in mind. Noor runs Kiln's names. At noon, she moves the shop to a new server.

Copies of the old address sit in machines all over the world, and she has no list of them. How does she keep people from being sent to a dead server? Step 4 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do we build the service phones ask, the servers that hold owners' names, or both? | Both. Run a public lookup service, and hold names for owners who want us to. The top of the naming system exists already. |
| How many lookups? | {{day_lookups}}, after each phone's own small memory of recent names. The busiest hour is {{peak_factor}} the average. |
| When an owner changes an address, how soon must people see it? | The servers of ours that hold names give the new one within seconds. Copies elsewhere may last as long as the owner allowed, and no longer. |
| How sure must a phone be that an answer is real? | A forged answer could send people to a fake bank. Where an owner signs their names, never pass on a forgery. For the rest, make it as hard as you can. |
| Is "no such name" an answer? | Yes. And it's different from "we couldn't find out". A typo isn't an outage. |
| What attack should it survive? | A flood of made-up names, {{flood_rate}}, all under one owner's name. |

So we're building two things: a lookup service for anyone, and a home for owners' names. On a normal day, losing a server or a whole site should cost a short pause. A flood aimed at one owner mustn't take down anyone else.

We're not selling names, holding private names inside a company, or hiding what a phone looks up. That last one comes back in Go deeper.

## The numbers that matter {#numbers}

Three numbers shape the design.

- **{{peak_lookups}}** in the busiest hour. That's many servers, and one place can't be the plan.
- **{{walk_ms}}** for a first lookup, as step 3 shows. So an answer is worth remembering.
- **{{hit_rate}}** of lookups repeat one we already hold. So most of the load never reaches the owners' own servers.

{{all-numbers}}

## Step 1: Look a name up in one table {#one-table}

Ravi types shop.kiln.test. His phone can only connect to an address. Start with the least that bridges the two.

> Think first: What's the least we need to turn shop.kiln.test into an address?

Take one server with one table. The phone sends the name in one small packet, and gets the address back in another.

The name alone isn't enough, though. People also send mail to kiln.test, and mail goes to a different server.

So each row, called a record, has a **record type**, which says what is being asked for. Type A is an address. Type MX is the server that takes the name's mail. A lookup sends the name and the type.

{{figure: records}}

In {{fig:records}}, a browser and a mail server both ask about kiln.test, and need different answers. A table from name to address alone would send the mail to the shop's web server.

But this table would have to hold every name on the internet, and take every change to them.

## Step 2: Let each owner keep their own names {#owners}

Noor must be able to change Kiln's names herself, and nobody else's. With one table, one company makes every owner's edits, and its bad day is everyone's.

> Think first: Millions of owners change their names every day. Who should hold shop.kiln.test?

| Option | Verdict |
|---|---|
| Copy the one table to many servers | Works at a cost: the copies share the lookups, but one company still runs every name, and a bad edit reaches every copy |
| Send every owner's full list to every phone | Breaks: every edit by any owner would have to reach every phone |
| Split the names by owner, each level pointing to the next | Our pick |

A name already says who owns what, if you read it from the right. {{fig:name-tree}} splits shop.kiln.test at its dots, one level for each part.

{{figure: name-tree@pointers}}

At the top are the root servers. They know only who runs test. The servers for test know only who runs kiln.test. Kiln's own servers hold shop.kiln.test.

Each part that one owner looks after is a **zone**. Kiln runs two servers for its zone, so one can fail.

The servers above never give the shop's address. They give a pointer: the names and addresses of the servers one level down. So the phone asks three times.

1. It asks a root server, which points to the servers for test.
2. It asks a test server, which points to Kiln's servers.
3. It asks one of Kiln's servers, which gives the address.

The phone needs to know only the root servers' addresses. Those come built in, and hardly ever change.

Now Noor edits her own servers. The cost is that one lookup became three questions, one after another. And every phone asks all three, for every name.

## Step 3: Ask once for everyone {#resolver}

Each question to a far server takes about {{fetch_ms}} to come back. Three in turn take about {{walk_ms}}, before the shop can even start to load. And since every phone repeats them, the root gets a question for every lookup in the world.

> Think first: Ravi's phone just asked three servers for shop.kiln.test. A second later, his neighbour's phone wants the same name. What should change?

If each phone remembers its own answers, that doesn't help the neighbour. So put a helper between the phones and the tree: a **recursive resolver**. A phone asks it one question, and it does the asking.

The resolver keeps what it learns in a cache, a store in memory that keeps answers ready. {{fig:walk}} follows three lookups through it.

{{figure: walk}}

The first is Ravi's. The resolver asks the root, then a test server, then one of Kiln's. It replies to Ravi's phone, and keeps the answer and both pointers.

The second is his neighbour's, for the same name. The resolver answers from memory, and no other server hears of it.

The third is for mail.kiln.test, a name the resolver hasn't seen. It already holds the pointer to Kiln's servers, so it skips the root and test.

Keeping the pointers matters as much as keeping the answers. The root now hears from a resolver only when a pointer is missing, not once for each lookup. In all, about {{hit_rate}} of lookups repeat one we already hold.

The cost is that everyone now leans on the resolver. If it's down, or wrong, its phones are lost. And the first person to ask still waits for the whole walk.

For now, the resolver keeps an answer for good. That can't be right for long.

## Step 4: Let the owner say how long to keep it {#ttl}

At 12:00, Noor moves the shop to 198.51.100.20, and turns the old server off. The resolver still gives Ravi 203.0.113.10. To him, the shop looks dead.

> Think first: The shop moves at 12:00, and caches we can't reach hold its old address. How do we keep people from being sent to a dead server?

Noor can't tell every cache to drop the old address. She doesn't know which caches hold it, and other people run most of them. So each record carries its own end: a **time to live**, or TTL, which says how long a copy may be kept. Noor sets it.

```text
name            type   value          TTL
shop.kiln.test   A      203.0.113.10   3600 seconds
```

The resolver counts the TTL down, passes on only the time that's left, and asks again when it reaches zero. So the TTL is the longest that an honest cache, one that obeys it, gives out the old address.

| TTL | Verdict |
|---|---|
| Always an hour | Works at a cost: few questions, but every move leaves up to an hour of old answers |
| Always a minute | Works at a cost: moves are quick, but each cache asks up to 60 times as often. And if Kiln's servers stop, copies run out within a minute |
| An hour, lowered ahead of a move | Our pick |

The common mistake is to lower the TTL at the moment of the move. {{fig:move}} shows why that's too late. A resolver that asked at 11:59 took a copy good for an hour, so it holds the old address until 12:59.

{{figure: move}}

Instead, Noor lowers the TTL to five minutes at 10:30, well over an hour ahead. The last hour-long copies are gone by about 11:30.

A resolver that asks at 11:59 now keeps its answer only until 12:04. By about 12:05, no honest cache gives out the old address. Afterwards, Noor raises the TTL again.

So a quick move must be planned one old TTL ahead. An unplanned move still leaves old answers for up to an hour. And some caches run by others keep answers too long, so Noor leaves the old server answering for a day.

That covers names that exist. Many lookups are for names that don't.

## Step 5: Remember "no such name" too {#no-such-name}

An old version of Kiln's app asks for api-v1.kiln.test each time it opens. That name is gone. There's no address to keep, so every one of those lookups goes to Kiln's servers.

> Think first: Phones keep asking for api-v1.kiln.test, which doesn't exist. What should the resolver do after the first time?

"No such name" is an answer too. It comes from the zone's own servers, so the resolver can keep it, for a time the owner sets: the zone's "no" time. This is **negative caching**.

A failure is different. If Kiln's servers don't reply, the resolver has learned nothing about the name. {{fig:four-answers}} puts four lookups side by side.

{{figure: four-answers}}

- An address is kept for its TTL.
- "No such name" is kept for the zone's "no" time.
- "No such record" means the name exists, but has no record of that type. It's kept for that name and type only, so shop.kiln.test still gives its address.
- No reply says nothing about the name. The resolver tries the zone's other server, then tells the phone "failed". The phone may ask again.

Suppose the resolver kept a failure as "no such name". Kiln's servers go silent for thirty seconds, and the shop stays missing for minutes after they return. So the resolver remembers only that the servers are silent, for a few seconds, and leaves them alone that long.

The cost is that a name asked for too early stays missing for a while. If Noor adds sale.kiln.test just after someone looked for it, that cache keeps saying no until its time runs out. So Noor sets the "no" time to a few minutes.

One resolver now answers well. It can't answer the whole world.

## Step 6: Answer millions of lookups a second {#sites}

At peak, {{peak_lookups}} arrive. One server answers about {{server_lookups}}. And a phone on the far side of the world waits about {{far_trip_ms}} for each trip, longer than the walk we just saved.

> Think first: The peak needs about {{fleet_servers}}. Where do we put them, and how does Ravi's phone find one?

| Option | Verdict |
|---|---|
| All in one data centre | Works at a cost: it can carry the load, but far phones wait on every lookup, and one power cut stops everyone |
| Many sites, each with its own address | Works at a cost: each phone must work out which site is near, and wait on a dead one before it tries the next |
| Many sites, one address | Our pick |

So we spread the resolver over {{sites}}, close to people. Every site announces the same address to the internet. The internet's routers, the machines that pass packets on, carry each packet to a site near the phone. This is **anycast**.

{{figure: one-address}}

Ravi's phone knows one address, and reaches Mumbai. If Mumbai goes dark, the routers notice that its announcement is gone. His next lookups go to London, once the routers have caught up, usually within a minute.

An average site has {{site_servers}}. Two carry its share of the peak, one is a spare for a crash, and one is a spare for a restart. Busier sites get more by the same sum.

At peak, such a site gets about {{site_lookups}}, and can take {{site_takes}}. Even with one server down, it can also carry a lost neighbour of its own size.

Inside a site, the building's own routers share lookups out between the servers that say they're well. That's called load balancing. Each server looks up a test name in its own cache every second, and drops itself out after three failures. A site with too few servers left stops announcing.

But a fault that every site shares, such as a bad update, would make them all drop out at once. So only a few sites may stop by themselves at a time. The rest stay up, and an engineer is called.

The cost is a fleet that mostly waits for a bad day. The internet's routers pick a near site by their own rules, which isn't always the fastest one. And when a site stops announcing, all of its phones move together.

## Step 7: Keep each name in one place per site {#one-fetch}

Any server in Mumbai may get any lookup. So each one slowly fills up with the same names: {{site_names_bytes}} of its {{server_memory}}. And each asks Kiln's servers for itself, so fewer lookups find a kept answer than we counted on.

> Think first: Every server in Mumbai keeps its own copy of the same names, and its memory is nearly full. Where should the answer for shop.kiln.test live?

| Option | Verdict |
|---|---|
| Each server keeps every name | Works at a cost: no passing between servers, but the same names fill every server, with no room for more |
| A separate shared cache for the site | Works at a cost: one copy of each answer, but another set of servers to run |
| One keeper for each name | Our pick |

Any server still takes Ravi's lookup. But it then hashes the name, which turns the name into a number, and the number picks one of the site's servers. That server is the name's keeper, and the lookup is passed to it.

So each answer is kept once per site. Split this way, a day of names takes {{keeper_bytes}} on each server.

Pointers are the exception. Every keeper needs to know who runs test, so each keeps its own copy. There are few of those.

The keeper solves a second problem too.

Kiln has a sale, and its answer runs out in Mumbai. While one fetch is on its way, {{pile_fast}} arrive. If Kiln's servers are slow that minute, it's {{pile_slow}}. If each sent its own question, servers already in trouble would get thousands more.

{{figure: expiry@everyone}}

All of those lookups are now at one keeper. So it sends one question, and lets the others wait for the same reply. This is **request coalescing**.

{{figure: expiry@one-asks}}

A lookup waits {{wait_max}} at most. Then its phone is told "failed", and can ask again.

One keeper is enough, even for a very popular name. In the sale, shop.kiln.test gets {{hot_at_site}} at Mumbai, a small part of what one server takes.

The cost is that most lookups make one more short trip, from server to server inside the building.

A keeper can also die. The site's servers check each other every second, and give up on one after three misses. Until then, lookups for its names get no reply, and phones ask again. After that, its names go to the other servers, and are fetched again.

Next, the other half of the job: holding owners' names.

## Step 8: Put a change on every zone server {#publish}

Noor is tired of running her own two servers, so Kiln now hosts its zone with us. We keep zone servers at several of our sites. Resolvers everywhere ask them over the internet. When she saves a new address, all of them must give it within seconds.

Many sites share one address, as in step 6. But one bad announcement could cut that address off, and every zone with it. So each zone gets two, announced separately. A resolver that hears nothing from one tries the other.

> Think first: Noor saves a new address for shop.kiln.test. How does it reach our zone servers all over the world within seconds?

| Option | Verdict |
|---|---|
| Zone servers read one central database for each question | Works at a cost: changes show at once, but every question crosses the world, and when the database is down so is every zone |
| Each server copies all the zones again every few minutes | Breaks: a change waits minutes, and each round copies {{zones_bytes}} to find a few new records |
| Every server holds a copy, and follows a feed of changes | Our pick |

Noor's change is one call. A zone editor checks that kiln.test is hers, then passes the change on.

```json
{ "zone": "kiln.test", "seen": 41,
  "name": "shop.kiln.test", "type": "A", "value": "198.51.100.20" }
```

The zone store, a database, saves the change and gives the zone its next **serial number**, its version: 41 becomes 42. It saves only if the zone is still at 41, the version Noor was looking at. The check and the save are one step, so two editors can't overwrite each other.

In that same step, the store adds the change to one ordered list. That list is the feed. So no change can be saved and then left off it.

{{figure: change-feed}}

Each zone server reads the feed from where it stopped, and swaps in version 42 whole. A server that was restarting knows its place, so it reads on from there.

The feed goes back a few days. A server that was away for longer, or is new, first copies all the zones from another zone server, along with its place in the feed. Then it reads on. Every server answers from its own copy, never from the store.

All our zones come to {{zones_bytes}}, which one server's disk holds, with the busy zones in memory. The feed sends each server only {{feed_rate}}.

The cost shows when a server is cut off from the feed: it goes on giving old answers. So each one watches how far behind it is.

A site that's too far behind stops announcing its zone servers, and questions go to the next one. Again, only a few sites may do that at once. If the feed itself breaks, every site falls behind, and an old answer everywhere beats no answer anywhere.

Our zone servers now give the right address. But a resolver still believes anyone who claims to be one of them.

## Step 9: Make a forged answer hard to land {#forgery}

The resolver in Mumbai asks Kiln's zone servers, across the internet, for shop.kiln.test. Before they reply, a stranger sends a packet that says "I'm Kiln's server, it's at 192.0.2.66". The resolver keeps it, and all of Mumbai goes to a fake shop.

> Think first: A stranger can send us packets that claim to come from Kiln's zone servers. How does the resolver tell the real reply from theirs?

Getting a false answer into a cache is called **cache poisoning**. Checking the sender's address won't stop it. Whoever sends a packet writes the "from" address on it, and can write Kiln's.

So make the stranger guess. Each question carries a random id, and the reply must repeat it. The question also leaves from a random port, a number on our side that the reply must come back to.

The resolver takes a reply only if the id, the port, the server and the question all match one that's open. And it keeps only names in the zone it asked.

{{figure: race}}

In {{fig:race}}, the first two forgeries each miss one number. The real reply matches, and closes the question. The last forgery finds nothing open to answer.

The stranger doesn't have to wait for shop.kiln.test to run out. Each time they ask us for a made-up name under kiln.test, we send Kiln a new question. So there's nearly always an open one to aim at. And a forged reply to it can carry a false pointer for all of kiln.test.

Say the stranger can send {{forge_rate}}. The id is {{id_bits}} long, which gives about {{id_count}}. With the id alone, a forgery lands after about {{id_guess_ms}} of trying, on average.

A random port is one of {{port_count}}, and the stranger must now get both right at once. That takes about {{pair_guess_min}}, on average.

A patient attacker can keep going, so we count the replies that don't match. When a zone gets many, we ask its servers over a connection instead. To open one, each side must first repeat a random number the other just sent. A stranger who can't see ours can't do that.

We don't do that for every question, because it adds one more trip there and back to each.

All of this hides two numbers. Someone on the path between us and Kiln's zone servers can simply read them.

## Step 10: Prove the answer is Kiln's {#signatures}

A network between Mumbai and Kiln's zone servers has been taken over. The attacker there reads each question, id and port included. Then they send back a perfect match with the wrong address.

> Think first: The attacker can see every question we send to Kiln's zone servers. What could be in the answer that they can't make up?

We could encrypt a link: scramble what's sent, so nobody on the way can read or change it. But there are two links. Encrypting the one from Ravi's phone to the resolver doesn't help, because the forgery comes in on the other, from Kiln's zone servers to the resolver. The resolver believes it, and passes it safely on to Ravi.

Encrypting that second link would stop this attacker, but many zone servers don't support it. And it can't show that a pointer we already hold is false.

What helps is a signature on the answer itself.

Kiln has a pair of keys. The private key signs its records, and the public key lets anyone check them. We host Kiln's zone, so we hold its private key for it. A new part, the signer, now sits between the store and the feed.

The store still adds each change to its own ordered list, in the same step as the save. But zone servers no longer read that list. The signer does, from its own place in it. It signs each change, and puts it on the feed in the same order. A change to a zone that doesn't sign goes on as it is.

If the signer crashes, a spare reads on from the same place within seconds, so no change is lost. It may put one on the feed twice, and zone servers skip a version they already have.

> Know first: Only the private key can make a signature. Anyone with the matching public key can check it, and a change to one letter of the signed text makes the check fail.

Kiln's reply can't simply bring its own public key, though. A forger would send a key too, their own, and it would match their signature. Someone else must vouch for Kiln's key.

The zone above does that. The servers for test publish a signed fingerprint of Kiln's key, a short code worked out from it. The root does the same for test.

The resolver comes with one key built in, the root's, and checks down from there. This is **DNSSEC**.

{{figure: vouching}}

{{fig:vouching}} checks one answer. The root's key, which we already have, signed the fingerprint of test's key. Test's key signed the fingerprint of Kiln's key. And Kiln's key signed "shop.kiln.test is 198.51.100.20".

The forged 192.0.2.66 has no signature by Kiln's key, so it's refused. An answer that fails is never kept or passed on, and the phone is told "failed".

Two tricks remain, and both fail. The attacker can strip the signature off, but test's fingerprint still says that Kiln signs. Or they can claim there's no such name. That answer is signed too, so one without a signature is refused.

The cost: answers get bigger, and each fetch has signatures to check. One mistake with a key makes the whole zone fail, at every resolver that checks. The signer holds the private keys of every zone we host, so it's the machine to guard most.

It helps only zones whose owners sign: for the others, step 9 is all there is. And it ends at our resolver, so the last hop to Ravi's phone needs its own encryption.

Answers are now right. One thing left can stop us from giving them: sheer load.

## Step 11: Survive a flood of made-up names {#flood}

Someone sends {{flood_rate}} for names like x7q2.kiln.test, each one new. No kept answer helps, because no name comes twice. This is a **random subdomain attack**.

A lookup we hold no answer for is a miss. It costs about {{miss_cost}} as much as a hit, one we do hold, because we have to ask, wait and check.

Say the senders are spread evenly. Counted in normal lookups, each site then has the work of {{flood_site_load}}. It can take {{site_takes}}.

{{figure: flood-load@uncapped}}

> Think first: Every name in the flood is new, and all of them are under kiln.test. What keeps the rest of the world's lookups working?

| Option | Verdict |
|---|---|
| More cache | Breaks: no name comes twice, so nothing kept is ever asked for again |
| More servers | Works at a cost: more than twice as many at each site, idle on every other day, and the whole flood still goes on to Kiln's zone servers |
| Limit each sender | Works at a cost: it stops one heavy sender, but not a million phones that each ask five times a second |
| A budget of open questions for each zone | Our pick |

Refusing everything under kiln.test would make the shop go dark, which is what the attacker wanted.

So cap what one zone can cost. Each keeper allows {{zone_budget}} to a zone at a time, counted in its own memory. While there's a place free, a new name under kiln.test is looked up as usual. When there isn't, it gets "failed" at once, which costs about as little as a kept answer.

{{figure: budget}}

Names we already hold don't need a place, so shop.kiln.test goes on working. When its answer runs out, it has to be fetched again in the middle of the flood. So a quarter of the places are held for names we answered in the last day. The keeper remembers those names for a day after they run out.

On a normal day, one keeper still lets hundreds of new names a second through, since each fetch is quick. A zone that's always busy, such as test, gets a budget sized from its usual load.

In the flood, the work at a site falls to {{capped_site_load}}. It can do that with one server down.

{{figure: flood-load@capped}}

It protects Kiln's zone servers too. All our keepers together now send them at most {{budget_total}}, less than one of our servers can answer. If they slow down, each place is held longer, so we send fewer.

The cost falls on Kiln. During the flood, a real name under kiln.test that nobody asked for lately will mostly get "failed". Nobody else's names are touched.

And one bad day isn't covered. Suppose a whole site is lost at peak, in the middle of the flood. A neighbour that takes all of its load is over its limit. It drops about one lookup in six until that site is back, and those phones ask again.

## The final design {#final}

Here's the whole system. The keepers are the site's own servers, each doing a second job.

{{figure: map}}

Two flows run through it. The first is a lookup, on a morning when Mumbai has nothing kept for it.

{{figure: flow-lookup}}

The second is a change: the planned move from step 4.

{{figure: flow-change}}

What each part stores:

{{figure: stores}}

If a server restarts, its kept answers are gone, and it fetches them again. The zones, the store's list, the feed and the keys are on disk.

## In the interview {#interview}

Spend your time where the interviewer will push: how long an old answer lives, how an answer is trusted, and what a flood does. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: resolver, zone servers or both, how fresh, how trusted, which attack |
| 6 | Steps 1 to 3: one table, a tree of owners, one resolver that remembers |
| 8 | Steps 4 and 5: the TTL, a planned move, and "no such name" |
| 9 | Steps 6 and 7: many sites, one address, one keeper for each name |
| 5 | Step 8: a change on every zone server |
| 12 | Steps 9 to 11: forged answers, signatures and the flood |

Say early that nobody can call a copy back. Much of the design follows from that one fact.

Expect a push on one of these, each answered under Go deeper.

- A zone's servers are all down. What do people see?
- Could we answer a flood without asking anyone?
- Someone uses our answers to attack a third party. How do we stop that?
- An owner publishes a wrong address. How fast can they take it back?
- How do you change a zone's key without breaking it?

What each level should show:

{{levels}}

## Recap {#recap}

Each thing that happened to one name added one part.

1. A name needs an address: one table, with a type for each kind of answer.
2. Millions of owners: split the names at the dots, each level pointing to the next.
3. Three questions for every lookup: one resolver asks for everyone, and remembers.
4. The shop moves: the owner sets how long copies live, and lowers it ahead of a move.
5. Names that don't exist: keep the "no", and never keep a failure as one.
6. The whole world asks: many sites behind one address.
7. The same names in every server's memory: one keeper for each name, and one fetch.
8. Noor saves a change: one store, one feed, and a copy on every zone server.
9. A stranger's reply: a random id and a random port.
10. An attacker who sees everything: signatures, checked down from the root's key.
11. A flood of made-up names: a budget for each zone.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A zone's servers are down for an hour {#zone-down}

Say Kiln still ran its own two servers, and both lose power at 14:00. Mumbai fetched the address at 13:40, so its copy lasts until 14:40. After that, by our own rule, Ravi gets "failed", though the shop itself is fine.

So we bend the rule, on purpose. When an answer has run out and every server of its zone is silent, the keeper may give out the old one. This is **serving stale**. An address from an hour ago is probably still right, and "failed" certainly helps nobody.

{{figure: stale-hour}}

It ends after a day at most. The old answer goes out with a TTL of about thirty seconds, so phones soon ask again, while the keeper goes on trying the zone.

And it's only for silence. If the zone says "no such name", or an answer fails its signature check, the old answer isn't used. It breaks the promise of step 4, so we say openly that we do it.

For a name still busy near the end of its TTL, the keeper also fetches it again a little early. Then nobody waits, and a short outage goes unseen.

### Answering a flood without asking {#signed-gaps}

For a signed zone, we can do better than a budget.

A signed "no such name" can't be made for each made-up name in advance. Instead, the zone signs each gap between two names that exist: "after mail comes shop, and nothing in between".

{{figure: gaps}}

The first made-up name in a gap costs a question. Every later one in that gap is answered from the proof we kept, until the proof's "no" time runs out. Kiln has few names, so a few questions cover them all. A site's keepers share these proofs, because made-up names land on all of them.

Some owners don't want strangers to list their names this way, so they sign gaps between hashes of names. That works too, more slowly. After three times as many questions as the zone has names, about 6% of the flood still misses. After nine times as many, it's about 1%.

Some zones sign a tiny gap around each name asked for. Those proofs never cover the next name, so there we're back to the budget. The same goes for zones that don't sign.

### Floods that aim at someone else, or at our links {#other-floods}

In a **reflection attack**, someone sends us small questions with a victim's address in the "from" field. Our answers, many times larger, all go to the victim.

{{figure: reflection}}

Two habits make us a poor weapon.

First, we never send a large answer in a single packet to a sender we haven't checked. We send a short "ask again over a connection". That note goes to the victim, who never asked, so nothing more is sent. Second, we slow down when the same answers go to the same group of addresses again and again.

Another flood is plain junk, meant to fill our links. The one address shares it out over all the sites. When it lands mostly on one, going dark only sends it to a neighbour. So that site stays up, and the network companies upstream drop the junk.

A third comes through honest resolvers run by others, all asking our zone servers for made-up names. We can't block them, because real people use them. We answer "no such name" from memory, which is cheap. And the signed gaps let those resolvers stop asking.

### Noor publishes a wrong address {#wrong-address}

Noor saves a wrong address as version 43, and every zone server has it in seconds. How does she take it back?

She doesn't go back to 42. Our zone servers, and other people's copies of the zone, only move to a higher number. So the last good records are published again, as version 44.

The store keeps the last few versions, which makes this one click. It takes seconds, like any change.

Caches that picked up the wrong address keep it for up to its TTL, and nothing can recall it. So Noor also makes the wrong address harmless. If a server of hers is at that address, she sets it to redirect visitors to the shop.

If an attacker takes over the server itself, a new address helps only as copies run out. So she also has the company that runs it cut it off.

Before a change goes out, the zone editor tries the new address, and asks Noor to confirm if nothing answers there.

### Changing Kiln's key {#new-key}

Keys get old, or leak. But resolvers keep copies of keys and fingerprints too, each for its TTL. Swap the key in one go, and a resolver holding the old key refuses every new signature. Kiln goes dark there until that copy runs out.

So the new key goes in beside the old one, as {{fig:key-change}} shows. Here every TTL involved is a day.

{{figure: key-change}}

1. List the new key beside the old one, and have test publish both fingerprints.
2. Wait for longer than the longest TTL, so every resolver has seen both.
3. Sign with the new key.
4. Wait again, until no copy signed with the old key is left. Then take the old key and its fingerprint out.

A leaked key can't wait that long, so Noor may choose a short outage over a long risk.

Signatures also run out on a date, so that an old one can't be used for years. The signer renews each one days ahead, and raises an alarm if any gets close. A resolver with a wrong clock may refuse good ones, so we watch our clocks too.

### A keeper dies, or a whole site restarts {#losing-servers}

Step 7 picks a keeper by hashing the name. If the pick were "hash, divided by the number of servers", losing one would move nearly every name. Every cache in the site would be cold at once.

**Consistent hashing** avoids that. Put the keepers and the names on a ring. Each name belongs to the next keeper round the ring.

{{figure: keeper-lost}}

When keeper B dies, only its names move. In practice each keeper has many places on the ring, so B's names spread over all three others. Those names start cold, so more questions go out for a while. The other three have room for that, even at peak.

So restart one server at a time, and let each fill up before the next. A whole site that comes back is colder still. It asks its neighbours for their busiest names, fills up, and only then announces itself.

### Aliases, several addresses and the nearest server {#more-answers}

A **CNAME** says that one name is another name for a second one. The resolver looks up that name too, perhaps in another zone. It follows at most about ten in a row, because two aliases can point at each other.

A name may also have several addresses. The resolver returns them all, and the phone picks one. If one server dies, the owner takes its address out, a change like any other. Phones may try the dead one until the TTL runs out.

A zone server can also answer by where the question comes from, and send people to a near shop server. It sees the resolver's site, not the phone, so it guesses wrong for a phone that uses a far resolver.

Moving a zone's own servers takes more care. Their addresses are in the zone above, as part of the **delegation**, the records that hand kiln.test over. Those have the upper zone's TTL. Add the new servers, keep the old ones answering for at least that long, and only then stop them.

### Who can see what Ravi looks up? {#privacy}

Plain lookups can be read by anyone on the way: the café's network, or the phone company. Encrypting the link from the phone to our resolver hides them there. It also stops changes on that last hop, which signatures don't cover.

The servers we ask see something too. So the resolver asks the root only about test, and test's servers only about kiln.test.

That leaves us. We see every name that every phone asks for. So keep the logs for hours, not months, and count names without the phones' addresses.
