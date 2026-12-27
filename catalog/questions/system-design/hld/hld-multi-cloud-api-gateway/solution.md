## The question {#question}

Two companies buy their back office software from us. Birch is a chain of shops in the US, and Heron is a chain of clinics in Europe. Both ask for their invoices at the same address. Birch's invoices live on one cloud company's machines, and Heron's live on another's.

{{figure: question}}

Design the one front door that all our customers call. It sends each call to the right service, holds each customer to what they pay for, and keeps working when a whole cloud company is down.

Here's one problem to keep in mind. The front door keeps rows that say where each customer's calls go. Someone changes Birch's row, and picks Heron's service by mistake.

{{figure: wrong-row@leak}}

The row is well formed, and Heron's service is healthy. So Birch is sent Heron's invoices, and no alarm goes off. What could have noticed? Step 3 turns the leak into an error, and steps 10 and 11 stop the next mistake from spreading.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who calls us? | Servers and apps our customers wrote: {{clients}}. A customer may have several. Birch's all run on servers in its head office. |
| Do all customers share the same services? | Most do. Every client may ask for invoices, and {{shared_clients}} of them share one invoices service. Large customers have services of their own, on the cloud they chose. |
| What do the limits count? | Calls a second, to protect the services. A little over for a moment is fine. And calls a month, which the customer pays for. That one is hard, except for a sliver when a cloud or a site is lost. |
| Where are the callers and the services? | In the US and in Europe. Three cloud companies have data centers in both. |
| What must survive? | Losing one cloud company, in both places at once, at the busiest hour. A minute of errors for some callers is fine. |

So the front door finds the right service on any cloud, and knows who is calling. It holds both limits everywhere at once, and it survives a lost cloud and our own mistakes.

We're not copying the services' own data between clouds. Each service's team does that, and we'll say what we need from them. We're not planning for every cloud in one place failing together, or turning usage into bills.

## The numbers that matter {#numbers}

Four numbers decide this design, all of them assumptions.

- {{us_peak}} from US callers at the peak. It decides how many machines we need, and how many must stand ready for a lost cloud. Europe is a little smaller.
- {{budget_ms}}: the most we may add to 99 calls in 100, when the caller and the service are in the same place.
- {{ocean_ms}}: the time to cross the ocean and come back. It's nine times what we may add, so no call can wait for an answer from the other side.
- {{clients}}: one broken client among them is far too small to show in the total.

{{all-numbers}}

## Step 1: Send one call to the right service {#one-gateway}

Birch and Heron both call `GET /v1/invoices` at one address. Each has an invoices service of its own, so the same request must end up in two places.

> Think first: Birch and Heron both call /v1/invoices, and each must reach its own service. What does the front door have to look at?

Put one program between the callers and the services: the **gateway**. It holds a **route table**. Each row says that this customer, asking for this API, goes to that service. An API here is one kind of request we offer, such as invoices or reports.

The path isn't enough to choose a row, because both customers send the same one. So Birch's call also says who it's from, in a header, which is a named line sent with the call:

```text
GET /v1/invoices
Customer: birch
```

The gateway finds the row for Birch and invoices, and passes the call on to `birch-invoices`. The answer comes back the same way.

{{figure: same-path}}

For now the gateway is one machine on Cloud A, and the table is a file on it. Let's also say it can reach every service. Step 4 looks at how.

It costs one more stop on every call, and if this machine is down, so is everything behind it. But something simpler breaks first: the whole choice rests on a line that the caller typed.

## Step 2: Prove which client is calling {#identity}

Someone at Birch types `Customer: heron`. The gateway finds Heron's row, and sends back Heron's invoices.

> Think first: Birch could simply write Customer: heron. How does the gateway know who is really calling, without asking another system each time?

When a client is set up, we give it a secret, like a password for a program. It could send the secret with every call. But then every call waits while we look it up in a database, and nobody gets in while that database is down.

So the client shows its secret once in a while, to our token service. It gets back a **signed token**: a short note that says which client this is, which customer it belongs to, and when it ends.

The token service signs the note with a private key that only it holds. The public key that goes with it can check a signature, but can't make one. So anyone may hold that key, and see whether the note was changed.

{{figure: token-check}}

The gateway keeps the public key in memory, so it checks each call without asking anyone. The customer's name now comes from the token. A `Customer` line sent from outside is thrown away.

Being Birch isn't permission for everything. The route table also says which clients may use which API, so changing a permission never means changing a token.

| The call has | It gets |
|---|---|
| No good token | 401, "say who you are" |
| A good token, but no permission | 403, "not allowed" |

The cost: a stolen token works until it ends, {{token_min}} at most. And if the token service is down, no new ones are given out, so every client is locked out within those {{token_min}}.

We're now sure of the caller. But the row in the table was still typed by a person.

## Step 3: Make a wrong route fail, not leak {#wrong-row}

This is the problem from the start: Birch's row now says `heron-invoices`. Birch's token is good, the row exists, and the service is healthy.

> Think first: Birch's row now points at Heron's service. Every check so far passes. What could still notice?

Something has to know that the service belongs to Heron, and it can't be the route table. With an owner column there, one careless edit could fill in both columns wrongly, and they'd agree.

So ask the service itself. When a service is deployed, the deploy system gives it a **certificate**, a signed file that proves its name. The name says whose it is: "invoices, for heron". The gateway connects with **mutual TLS**, an encrypted connection where each side shows its certificate before anything is sent.

{{figure: wrong-row@refused}}

Now there are two names, from two places: who is asking, and whose service this is. The gateway compares them on every call. Birch isn't Heron, so the call is never sent. Birch gets a 502, "the gateway couldn't get an answer".

The service checks too. It takes calls only from our gateway, and only when the customer's name that the gateway stamped on the call is its own. A shared service's certificate says "shared". It gets the customer's name with each call, and must pick out only that customer's data.

One wrong row can no longer leak between two customers' own services. Other mistakes still can. A client signed up under the wrong customer gets a token with the wrong name, and both checks agree with it. The first part of Go deeper guards against that, and three more like it.

It costs a certificate for every service, renewed before it ends. And the mistake still hurts, since Birch's invoices are down until the row is put back. We chose an error over a leak.

Birch's service is on Cloud A, next to the gateway. Heron's isn't.

## Step 4: Reach a service on another cloud {#clouds}

Heron's invoices run on Cloud B, in a **private network**: machines on one cloud that nothing outside can reach. The gateway on Cloud A has no way in.

> Think first: Heron's service sits on a private network on Cloud B, and our gateway is on Cloud A. How does the call get there?

| Option | Verdict |
|---|---|
| Give every service a public address | Works at a cost: hundreds of doors on the internet, and each must be guarded |
| Join the clouds' networks into one | Works at a cost: teams chose addresses that overlap and must be redone, and a break-in on one cloud can then try every service on the others |
| Put our gateway on each cloud, and pass calls between them | Our pick |

We call our gateway on one cloud a site. Each site can reach the services on its own cloud. Any site can pass a call to any other, over encrypted connections that they keep open. They prove their names to each other as in step 3.

{{figure: two-sites}}

The site where a call arrives is its entry site. It checks the token and finds the row. If the service is on another cloud, it passes the call to the exit site there, with the token and the name of the chosen service.

The exit site checks the token again, compares it with the service's certificate, and makes the call. It doesn't choose the route again. So two sites can never send a call round in circles.

A second gateway and the link to it add up to {{cross_ms}}, and clouds charge for data that leaves them.

All three sites are in the US. Heron's clinics are in Europe, and so are the machines that run its service.

## Step 5: Give each caller a door nearby {#near}

Heron's call leaves Europe, reaches our gateway in the US, and goes back to Europe for the service.

{{figure: ocean@there-and-back}}

> Think first: Heron's clinics and its service are both in Europe, and our gateway is in the US. What does each call pay?

It pays for the ocean twice: {{detour_ms}}, when we may add {{budget_ms}}. More machines in the US won't shorten the distance.

So run the three sites in Europe too. That makes six: two places, with three clouds in each.

All six keep the one address. **DNS** is the service that turns a name into a machine's address. Ours answers with a site in the caller's own place. It shares callers evenly over the three sites there, and one caller's network keeps getting the same site.

{{figure: ocean@near}}

Heron's call now enters in Europe and never leaves it. That works only if the site can finish the call alone. So each site holds the whole route table and the public keys in memory, and has its own copy of the token service and of the secrets it checks.

Later steps keep to this rule: *a site decides from what it already holds*.

The cost is six sites to run, and six copies of one table. A US caller who needs a service in Europe still pays {{ocean_ms}}.

Routes and keys are easy to hold, since each site can have them in advance. But Birch pays for a set number of calls a month. No site can know in advance how many the other five have let through.

## Step 6: Hold a monthly quota across six sites {#quota}

Birch pays for {{birch_quota}}. If each site counts on its own, each allows all of it. Nothing stops Birch's apps calling through all six, and that would let {{quota_alone}} through.

{{figure: quota-alone}}

> Think first: Birch has one balance for the month, and its calls can enter at six sites. How do they share it, if no call may wait for the ocean?

| Option | Verdict |
|---|---|
| Ask one shared count on every call | Breaks: from the other side of the ocean that is {{ocean_ms}} a call, and we may add {{budget_ms}} |
| Give each site a sixth | Breaks: Birch calls from one office, so nearly all its calls enter at one site, and it's refused after a sixth of what it paid for |
| Count at each site, and swap totals every second | Works at a cost: only a second or two over, until a site is cut off, and then nothing tells that site when to stop |
| Hand out the balance in blocks, in advance | Our pick |

Keep one balance for Birch in a limit service. A site asks it for a block of {{block}}. The limit service takes the block off the balance first, and then hands it over.

A small counter at the site spends the block for all its machines. It's kept in memory, in a store such as Redis. No call leaves the site to be counted.

Try it with a small balance.

{{figure: blocks}}

The US site takes a block, and then a site in Europe does. Once half of its block is spent, the US site asks for the next one in the background. That leaves 40.

Three blocks are out, 60 calls in all, and ten of those are spent. All 60 are already off the balance. So together the sites can't spend more than it held.

Such a block is a **lease**: a loan of part of the quota, with an end time, here {{lease_min}} away. Then the site stops using it, gives back what's left and asks for another. When the balance reaches zero, Birch gets a 429, "too many requests", which says when the month ends.

One block is {{block_share}} of Birch's month, so what an idle site holds hardly shows. And half a block lasts {{half_block_s}} at Birch's fastest, far longer than the next one takes to come.

The balance itself is kept in the customer's own place, on all three clouds. A change counts once two of them have saved it. So losing a cloud doesn't lose the balance.

If a site dies holding a block, those calls count as spent until the lease ends and we've read its call records. Birch could be refused a little early, by a few hundredths of a percent.

Every call needs the counter, so it has a standby that starts with a fresh block. For the second or two in between, each machine spends a small slice of the block that it took beforehand.

A block says how many calls Birch may make. It doesn't say how fast.

## Step 7: Hold a limit of calls a second {#rate}

A bug makes Birch's app call in a loop. It can spend a whole block in seconds, and Birch's service takes only {{birch_limit}}. So each site also needs a speed to hold to.

> Think first: Birch may send {{birch_limit}}, and today it all comes through one site. What should each of the six sites allow?

An equal split gives {{even_share}} to each site. Birch is sending {{birch_busy}}, all through one, so most of its calls are refused while it's well inside its limit.

{{figure: shares@even}}

The full limit at every site fails the other way: a flood through all six reaches the service at {{limit_alone}}. Swapping totals doesn't save it, because the second is over before they arrive.

A **rate limit** is the most calls allowed in a second. Hand it out as we handed out the quota, but move the shares to where the calls are. Each second, every site tells the limit service how many Birch calls arrived. The answer is that site's share for the next second: enough for what arrived, plus an equal part of what nobody is using.

{{figure: shares@moved}}

One site sees 60 calls and five see none. That leaves 60 unused, 10 for each site. So the busy site may take 70, and the others 10 each, which adds up to 120.

If twice the limit arrives, each site may pass half of the calls that reached it. Either way, the shares handed out never add up to more than the limit. A site that has used up its share answers 429, "try again in a second".

Shares run a second behind. When Birch's calls jump to another site, some are refused for a second or two.

A site that can't reach the limit service keeps its last share. The total can then pass the limit, by at most the shares of the sites cut off. For a speed limit, that's fine.

Every part now works, on a day when all three clouds do.

## Step 8: Keep serving when a cloud goes down {#lost-cloud}

Cloud A stops, in the US and in Europe, at the busiest hour. Every site there is gone, and its callers arrive at the sites that are left.

> Think first: The US peak needs {{nodes_need}}, and any cloud may stop. How many do we run on each cloud?

We call one gateway machine a node. A call may enter on any of three clouds, and its service runs on one, so two calls in three need a second site. That turns {{us_peak}} from callers into {{us_passes}} for the nodes to handle.

A node takes {{node_rps}}, so the peak needs {{nodes_need}}.

Four on each cloud would be just enough, until a cloud goes. With two clouds left, half of the calls still need a second site. Each of the eight nodes is then asked for {{lost_load}}, and they go down too.

{{figure: cloud-loss}}

So any two sites must be able to carry the whole peak. Each US site gets {{site_nodes}}, {{us_nodes}} in all. With a cloud gone, each node handles {{full_load}}. That leaves a little room, because DNS never splits callers quite evenly.

Machines added on the day take minutes to come, and everyone else leaving Cloud A wants the same ones. *The room has to be running already.*

Callers also need a way over. A **health check** is a small test call, and ours goes to each site every {{probe_s}} from three outside networks. When two of them get no answer three times in a row, DNS stops giving that site's address.

An old DNS answer can still be used for a short time. But each answer also lists a second site, on another cloud, and many clients try that one by themselves.

{{figure: move-time}}

{{fig:move-time}} adds it up: most callers have moved within {{move_s}}. The sites they reach need nothing from Cloud A. They hold the table and the keys, and two clouds can still change a balance.

There's one gap. The limit service needs some seconds to choose a new leader, the copy that takes changes. Meanwhile a site may meet a customer it holds no block for. So it starts one block on trust, which comes off the balance when the service is back.

That can pass a quota, by {{trust_over}} at most. Go deeper has the only other way, which is smaller. A few calls may also get a 429 until the customer's share for each second has followed it.

The cost is half as many machines again as the peak needs. And a client that holds on to an old address sees errors for longer than the rest.

Birch's call gets in through Cloud C. But its invoices service was on Cloud A.

## Step 9: Reach a service whose cloud is down {#standby}

Birch's call enters on Cloud C, and its row says `birch-invoices`, on Cloud A. Nothing there answers.

> Think first: Cloud A is silent, and Birch's invoices have a copy on Cloud C. Birch wants to save a new invoice. Do we send it to Cloud C?

A gateway can only send a call to a copy that exists. Birch's invoices have one on Cloud C, and the row lists both. Each site tells the others every second which services on its cloud are up, so {{quiet_s}} of silence is enough to look elsewhere. Moving to the other copy is called **failover**.

Reading is easy: send the call to Cloud C. Writing isn't. Cloud A may only be cut off from us, and still be saving new invoices. If both copies took writes, Birch would have two different sets of books.

So the gateway never picks the copy that takes writes. We ask two things of every service that must survive.

1. Its database has a machine on each of the three clouds: the two copies, and a small voter on Cloud B. Each has one vote on which copy is in charge, and only a copy with two votes may take writes. Lose any one cloud, and two votes are left. If Cloud A is cut off from the other two, it has only its own, so it stops by itself.
2. A write counts as saved only once two clouds hold it. Those may be Cloud A and the voter. So the voter keeps each write until both copies have it.

{{figure: read-write-move}}

Until Cloud C has its two votes, a new invoice gets a 503, "try again later". Reads go on, though the list may lack Birch's newest invoice until Cloud C has caught up from the voter. Losing one cloud loses nothing that Birch was told is saved.

Sometimes only our gateways lose Cloud A, and Cloud B still reaches it. Then Cloud A keeps its two votes, and new invoices get a 503 until our link is back.

Birch's reports have no copy, so those calls get a 503 at once.

The cost is a second copy, sized to carry everything, and about {{link_ms}} more on each write. A team can skip that wait by copying afterwards. Then a failover loses the last few seconds: Birch was told that an invoice was saved, and it's gone. For invoices, we'd pay the wait.

A cloud can go down now, and most customers hardly notice. One thing still reaches all three clouds at once: a change of our own.

## Step 10: See what a change moves before it goes {#compare}

Our invoices team builds a new shared service. Heron wants to give up its own for it, and agrees to go first. For Heron, the new service uses the same database as the old one, so there's one set of books whichever answers.

The engineer who adds the row leaves the customer blank. Blank means "everyone else".

> Think first: A row was changed for Heron alone, but it is about to move {{shared_clients}}. Every row is valid. How could we find out before it goes live?

The new service exists, and it's shared, so step 3's check passes too. {{shared_clients}} would move to a service sized for one.

A stricter check of the row won't help, since on another day it's exactly what someone wants. A test system won't show it either, because it has a few made-up customers. What's wrong is who it moves.

So a change no longer goes straight to the sites. It goes to a publisher, with a note of who it's for: Heron. The publisher never edits the live table. It builds a complete new one beside it, with the next number.

Where a call goes depends only on the table, the client and the API. That means the publisher can work out every answer ahead of time: every client, and every API it may use. It does so in the old table and in the new one, and lists the answers that differ.

{{figure: answers}}

{{fig:answers}} shows three clients and one API. One answer changed, and it's Wren's, a customer on the shared service. Heron has a row of its own, so the blank row doesn't touch it.

The change was for Heron, and Heron isn't on the list. It's refused, and the engineer gets the list.

For our size that's {{pairs}} in each table, a small job for one machine. The publisher also refuses a row that points one customer at another's service. It takes the owner from the deploy system's record, as the certificate does. So the mistake from the start now stops here.

The side of the system that changes the rules is called the **control plane**. No call ever waits for it. If the publisher is down, routes stay as they are.

The cost: a rule such as "a tenth of calls, at random" couldn't be compared this way, so we don't allow one. And a change that is meant for many needs a second person to approve the list.

The list says where calls will go. It can't say whether they'll work when they get there.

## Step 11: Roll out one cloud at a time {#stages}

The corrected change moves only Heron. But Heron writes its dates day first, and the new service refuses them. Every one of its calls will fail.

> Think first: The change moves only Heron, as meant, and may still break. In what order do six sites on three clouds get it, and what do we watch?

Sent to all six sites, it leaves Heron no way in that works. A worse table could crash the gateway itself, and stop all three clouds together. Then nothing would be left to serve with, however fast we went back.

So send a new table in stages. First one node, at the site where Heron's calls enter. Then every site on one cloud, then the second cloud, then the third, with a wait of {{wait_min}} after each. This is a **staged rollout**.

During each wait, don't watch the total. An average client is {{client_share}} of all calls, so it can fail completely and the total hardly moves. The publisher already has the list of clients that change. It compares each one's errors and times on the new table with the same client's on the old.

{{figure: heron-errors}}

Table 41 is the live one, and table 42 is the new one that moves Heron. One node on Cloud C in Europe gets 42. Within a minute, every Heron call there has failed, and none on the other nodes. The publisher puts the node back on 41 and tells the team.

{{figure: tables@first-node}}

Had it gone well, both sites on Cloud C would be next.

{{figure: tables@one-cloud}}

So a table that breaks within its wait has reached one cloud at most, and step 8 already paid for losing one. While a cloud is down, no table goes out.

Each node keeps the last good table in memory and on its disk. Told to go back, it does so in seconds. If it crashes on a new table, it starts again on the last good one, without being told.

In {{min_calls}}, a break that hits one call in twenty shows up about ten times. One that hits one in a thousand most likely doesn't show.

A quiet client makes too few. So its team replays that client's own recent reads, with its own way of writing dates. Writes can't be replayed on real data, so a break there waits for the client's next write.

It costs time. A change takes {{rollout_min}} to reach the last cloud, and the next one waits its turn. A fault that shows only at the evening peak gets past every wait, so going back is one command, with no stages. New versions of the gateway's own code go the same way, a cloud at a time, since they can stop everything too.

## The final design {#final}

Here's the whole system. Each gateway box stands for that cloud's two sites, one in the US and one in Europe. Any site can pass a call to any other, though the map draws only the links to Cloud B.

{{figure: map}}

Three flows run through it. The first is Heron's call on a normal day.

{{figure: flow-call}}

We may add {{budget_ms}}. {{fig:call-time}} lays the parts end to end, each at its slowest one call in a hundred. They come to {{added_ms}}, even if every part is slow at once. A call that needs no second site skips the last two parts.

{{figure: call-time}}

The second flow is Cloud A going down.

{{figure: flow-outage}}

The third is a change to a route. The new service now reads Heron's dates, and the team tries again.

{{figure: flow-change}}

{{fig:site-memory}} lists what a site holds, which is what lets it work alone.

{{figure: site-memory}}

## In the interview {#interview}

This question is mostly about mistakes and failures, not load. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who calls, what the limits count, what must survive |
| 10 | Steps 1 to 3: the route table, the token, the wrong row |
| 5 | Steps 4 and 5: a site on each cloud, in both places |
| 10 | Steps 6 and 7: the quota and the rate limit |
| 8 | Steps 8 and 9: losing a cloud, and the service behind it |
| 7 | Steps 10 and 11: a change, compared and then staged |

Expect a push on one of these, each answered under Go deeper.

- Where else could one customer see another's data?
- A client's secret is stolen. How fast can you cut it off?
- A service is slow, not down. What does it do to the others?
- What happens to a write whose answer is lost?

What each level should show:

{{levels}}

## Recap {#recap}

We broke what one call relies on, a thing at a time.

1. One address, many services: a route table.
2. A name anyone can type: a signed token.
3. A wrong row: two names compared.
4. Another cloud's private network: a site there.
5. An ocean: the same three sites in both places.
6. One quota, six sites: blocks handed out in advance.
7. One limit a second: shares that follow the calls.
8. A lost cloud: any two carry the peak.
9. A lost service: reads move at once, writes after a vote.
10. A change that moves too many: every answer compared.
11. A change that breaks: one node, then a cloud at a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Other ways one customer sees another's data {#other-leaks}

**A saved answer.** To save work, a gateway may keep an answer and give it to the next caller who asks for the same thing. If it's filed under the path alone, Heron is handed Birch's invoices.

{{figure: saved-answer}}

So every saved answer is filed under the customer too.

**An open connection.** Many customers' calls travel on each open connection. So the names are compared on every call, and not only when the connection opens.

**A shared service that forgets to filter.** One query without "for this customer" returns everyone's rows. A database can be told to refuse any query that doesn't name the customer.

**A wrong name at the source.** Someone signs up Birch's new client under Heron. Its token says Heron, and every check agrees. So each customer creates its own clients, from inside its own account.

A service joined to the wrong database is a mistake of the same kind. So the database holds its owner's name, and a service with another name refuses to start.

### When two sites run different tables {#two-tables}

During a rollout, some sites are on table 42 and others on 41. The entry site alone chooses the route, so one call never follows two tables. But the exit site can still be told of a service that its own table has never heard of. It refuses, because it only calls services it knows.

{{figure: two-tables}}

So a move is three changes. Add the new service everywhere, with no calls going to it. Then move the calls. Remove the old service last, when nobody would want to go back.

Until the last change, both services take writes for the same customer. So they share one database, and each can read what the other wrote. Copying Heron's invoices across once would give two sets of books. A team that can't share a database must keep one side as the only place that saves.

A site that is cut off goes on serving with its last table, so old services stay up until every site has reported the new one.

### Cutting off a stolen client {#stolen-client}

A client's secret turns up in public. Waiting {{rollout_min}} for a new table is too long.

So the sites also hold a short block list, which reaches every connected site within seconds. It skips the stages, so it's kept weak: it can only refuse, and never route. Refusing more than a handful at once needs a second person.

But the thief and the customer look like one client. Block it, and both are out. So each token also carries the id of the secret that bought it, and the list names secrets.

The customer makes a second secret from its own account, and its app switches to that. Then we block the old secret's id, which stops its tokens, and remove it from every token service. If the customer can't switch yet, it must choose: leave the thief in, or block now and be down until it switches.

The signing keys change the same way: the new public key goes everywhere first, and the old pair goes once its last token has ended.

### When a service is slow, not down {#slow-service}

A slow service does more harm than a dead one. Each node has a set number of places for calls it's waiting on. If reports start to take thirty seconds each, every one holds its place until we give up on it. Soon they fill every place, and calls for invoices are turned away.

{{figure: open-calls}}

So each service gets a cap on its open calls at each node. At the cap, a call gets a 503 at once, and only that service suffers.

A **circuit breaker** goes further. When most calls to a service fail, the node stops sending them for a few seconds. Then it lets one or two through, and starts again if they work.

Many customers can also overload a shared service together, each inside its own limit. So the service has a total limit too. Past it, the largest customers are cut first.

The exit site gives up on a service after {{exit_wait_s}}, and the entry site gives up on the exit site after {{entry_wait_s}}. We ask clients to wait {{client_wait_s}}. Each waits a little longer than the one behind it, so the caller hears which part failed.

### Clients that hold on to an old address {#old-addresses}

Some programs look a name up once, and keep the address for days. Others hold a connection open for hours.

Tell customers to try the second address when the first fails. Then test it with them: once a quarter, close one site for a minute, on a known day.

The test calls can be wrong too. If they say that two clouds are gone, the fault is more likely theirs. So DNS never drops more than one cloud by itself.

DNS can fail too, and then nobody finds us. So two DNS companies answer for our name, each with the same addresses.

When Cloud A is up again, load the live table there first. Then bring its callers back slowly. A voter keeps a few days of writes at most. A copy that was away for longer is rebuilt before it may vote.

### The last calls of the month {#last-calls}

Birch has a few thousand calls left. One site takes them all and goes quiet, while another refuses Birch. So blocks shrink as the balance does: never more than a hundredth of what's left. An idle site then holds very little.

{{figure: last-blocks}}

Now the block on trust from step 8. A site may start one for a customer, and no second one until the limit service has taken the first off the balance. If the first runs out, the customer gets a 503. A customer already known to be at zero gets none.

A site that is cut off can't renew its lease. It spends its block until the lease ends, then its one block on trust, and then it refuses. No lease runs past the end of the month.

After a failure, the call records put a balance right. Each node writes a line for every call it let through, and sends its lines each second to storage on two clouds.

If a cloud is lost, the last {{lines_s}} of its lines can go with it. We don't charge for calls we can't show, so they go back on the balance. That's the second way past a quota, by {{lines_over}} at most.

### When a call may be tried again {#retries}

Birch saves a new invoice. It's saved on two clouds, and then Cloud A stops before the answer gets out. Birch's app never hears, so it tries again on Cloud C. Without care, Birch now has the invoice twice.

{{figure: lost-answer}}

So the client gives each write an id of its own, an **idempotency key**. The service saves the id together with the invoice, so both copies have it. A second try with that id gets the first answer back.

The gateway may try a read again by itself, once, on the other copy, if the client is still waiting. It never repeats a write that has no id. And clients wait a random moment before trying again, so they don't all come back in the same second.

### Other ways, and what they cost {#other-ways}

**Each cloud's ready-made gateway.** It's quick to start with. But you keep three sets of rules, limits and logs the same by hand, and the quota still has to be shared between them.

**Two clouds, not three.** That's one network less to run, and fewer calls need a second site. But when the two lose touch, neither can show that it holds most of the votes. So writes stop, for invoices and for our own balances, until a person picks a side.
