## The question {#question}

A cloud provider runs other people's code. A customer uploads a small function, and we run it each time a call comes in. The customer owns no servers, and pays only for the time the function runs. Design the platform for thousands of businesses.

{{figure: question}}

We'll follow Loaf, a small online bakery with two functions. When Mira orders bread, the shop calls `place-order`, and she waits for the answer. The shop then sends an event for `add-stamp`, which puts one stamp on her loyalty card some time soon. Nobody waits for that.

Encore sells concert tickets on the same platform. At 10:00 its sale opens, and its calls jump from almost none to a flood. Loaf shouldn't notice.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does every caller wait for the answer? | Some do, like a shop with a customer at the till. Others hand us an event, get told it's accepted, and leave. |
| How long may a function run? | Most take about a tenth of a second. Each has a time limit its owner sets, up to {{max_run_min}}. |
| May one call ever run twice? | A call someone waits for, only if they send it again. An event may, after a failure, but its owner must be able to make that harmless. |
| How exact must the bill be? | Never charge twice for a run. If a fault of ours loses a record, that run is free. |
| A function fails and we try again. Do we charge for the second try? | Yes, if the customer's own code failed. A repeat caused by us is free. |
| One customer suddenly wants more than we have. What then? | They get a clear "too busy" for the calls that don't fit. The others shouldn't notice. |

So the platform must:

- run a function for each call, and start a place for it when none is ready;
- keep every event we accepted until it has run, or its owner can see that it failed;
- charge for each run by the time it took, and never twice;
- keep one customer's surge, bug or crash away from the others.

It serves {{businesses}}, and gets {{peak_calls}} in the busiest hour. One of our buildings can go dark, and live traffic must carry on.

We're not building long workflows of functions, databases for them to use, or functions that need a graphics card. And we run in one part of the world.

## The numbers that matter {#numbers}

Three numbers steer the design.

- **{{fresh_start_ms}} to make a private place for a function.** A typical call runs for {{run_ms}}. Making the place takes far longer than using it, so places must be ready ahead of time.
- **{{busy_calls}} running at any moment.** That takes hundreds of machines, and a quick way to find a free place on them.
- **{{surge_places}} wanted by one customer.** That's more than we have free, so someone must decide who gets the next one.

Here "ms" is a millisecond, a thousandth of a second.

{{all-numbers}}

## Step 1: Run a function when a call comes {#run-one-call}

Loaf wants its `place-order` code to run when someone orders bread. It wants to pay nothing while nobody does, so a server of its own, always on, won't do.

> Think first: Loaf uploads a function. What is the least we need to run it when a call comes, and cost Loaf nothing in between?

One server of ours is enough to start. Loaf uploads its code once. We keep the file in a code store, and a row in a function table that says how to run it.

```json
{
  "function": "place-order",
  "version": 7,
  "code": "loaf/place-order-7.zip",
  "memory_mb": 256,
  "time_limit_s": 10
}
```

When the shop calls `place-order`, our server looks up the row and fetches the code file. It starts the code as a program, passes the call in, and sends the answer back. Then the program ends. Between two calls, Loaf uses a little storage and nothing else.

The cost is that the program starts again for every call. And there's a bigger problem. The same server runs Encore's code, next to Loaf's, and we have never read either.

## Step 2: Keep strangers' code apart {#wall-off}

A stranger uploads a function that looks for other customers' files. File permissions stop it. Then it uses a bug in the server's kernel, and reads Loaf's code, with the password of Loaf's database in it.

> Know first: the **kernel** is the core of the operating system. Every program on a machine asks it for files, memory and the network. A bug in it can open the whole machine.

> Think first: Strangers' programs share our server. What should stand between them?

Scanning the code first won't do: no scan can tell every harmful program from a harmless one. We need a wall.

| Option | Verdict |
|---|---|
| Each function as its own user, or in a container, a fenced-off group of programs | Works at a cost: files and memory are kept apart, but every function still talks to one shared kernel. Fine for one company's own code, thin for strangers |
| Whole machines for each customer | Works at a cost: a strong wall, and a mostly idle machine for every small bakery |
| Each function in a small virtual machine of its own | Our pick: a kernel each, and one real machine still holds hundreds |

A **microVM** is a very small virtual machine: a computer made by software, with its own memory, disk and kernel.

{{figure: walls}}

In {{fig:walls}}, a container puts a wall round the files, but the kernel under it is shared. With a microVM each, a bug in the stranger's kernel opens only the stranger's own machine. The layer between microVMs can have bugs too, but it's far smaller than a kernel, so there is much less to attack.

We call one such microVM, set up for one function, an environment. It belongs to one version of one function, and is never handed to another. Its memory and its share of the processor are fixed. So a function stuck in a loop slows only itself.

The wall has a price. Before Loaf's code can run, we must start the microVM, start the language, fetch the code, and run the function's own setup. That's {{fresh_start_ms}}, on every call.

## Step 3: Keep the environment for the next call {#keep-it}

Mira waits {{fresh_start_ms}} for code that runs for {{run_ms}}.

> Think first: Starting takes over ten times as long as running. How can the next call skip the start?

Don't throw the environment away when a call ends. Pause it with the program still loaded, and give it Loaf's next call for the same function. That call starts almost at once.

A call that finds no free environment still has to wait for a new one. That's a **cold start**. {{fig:reuse}} follows three orders.

{{figure: reuse}}

Mira's order is the first of the day, so it gets a new environment, E1, and waits. The second order comes after hers is done, and E1 answers it at once. The third comes while E1 is still busy. It can't share, so we start E2, and that shopper waits as Mira did.

It could share, and we'd have fewer cold starts. But then calls share memory, one crash ends them all, and customers must write code that allows it.

We pick one call at a time. If the code crashes, or runs past its time limit, that one environment is thrown away, and no other call is touched.

When Loaf uploads new code, that's a new version. New calls ask for the new version, so environments with the old one get no more of them, and are soon removed.

Two costs come with this. A paused environment holds memory that earns nothing. And the program's memory outlives the call, so Loaf's code must not leave one shopper's details lying in it.

So far this is one server. How many calls run at once, and do they fit?

## Step 4: Find a free environment on many machines {#find-one}

In the busiest hour we get {{peak_calls}}, each running for a tenth of a second. Calls a second, times the seconds each one stays, gives how many are running at once: {{busy_calls}}. This sum is called **Little's law**.

One machine has room for {{envs_per_host}}. So the environments spread over hundreds of machines, which we call hosts. In front of them, routers take the calls and pass each one on.

> Think first: Hundreds of machines hold environments. A call for `place-order` arrives. How do we find a free one that already has Loaf's code?

| Option | Verdict |
|---|---|
| Send each call to any host | Breaks: few hosts hold a `place-order` environment, so most of Loaf's calls would start a new one |
| Let each router remember the environments it used | Works at a cost: no extra ask, but a free environment one router knows is hidden from the others |
| Keep the list in a database | Works at a cost: two disk writes for every call, for facts that are stale in a tenth of a second |
| Keep it in the memory of one assigner for each function | Our pick |

An assigner is a server that keeps the list in memory: each environment, its host, and whether it's free. The router asks it. The assigner picks a free environment and marks it busy in one step, as {{fig:one-claim}} shows. If looking and marking were two steps, two calls could look before either one marks, and both would get E1.

{{figure: one-claim}}

When the call ends, the host tells the assigner that E1 is free again. If nothing is free, the assigner asks a host with room to start a new one.

One assigner answers {{assigner_rate}}, so we need {{assigners}}. The function's id picks which one, through a small table that every router has a copy of. A function too busy for one assigner is split over a few. Each has its own environments, and the router picks one of them at random.

The host has the last word. It refuses a second call for a busy environment. So when the assigner's list is a moment out of date, a call asks again. It doesn't share an environment.

The cost is one extra ask on every call, about a millisecond. An assigner can also stop. Its standby, a spare server that hears the same news from the hosts, takes over. Calls for those functions wait a few seconds.

Hosts die or hang too. So each host sends a sign of life every second, to the assigners and to every router with a call on it. After {{host_silence_s}} of silence we give up on that host. The assigners take its environments off their lists, and the routers tell the waiting callers that their calls failed.

When no environment is free, a shopper still waits for a whole start.

## Step 5: Do most of the start before the call {#start-early}

A call that finds nothing free still waits {{fresh_start_ms}}. That start has four parts, and {{fig:start-parts}} draws them to scale.

> Think first: A start has four parts. Which of them can be done before we know whose call it is?

{{figure: start-parts}}

- **The microVM and the language** are the same for every customer. So each host keeps a **warm pool**: a few environments already started, with nobody's code in them. A call takes one, and the host starts another to replace it.
- **Fetching the code** is mostly distance. So we keep a copy in a cache close to the hosts. A cache is a fast store for copies that are used often, and we fill this one when the code is uploaded.
- **The function's own setup** is Loaf's code. It might load a price list, or connect to a database. It needs Loaf's code in the environment, so it still runs while the shopper waits.

Taking an environment from the pool and loading the code from nearby takes {{near_done_ms}}. Loaf's own setup adds {{init_ms}}. So the new start takes {{quick_start_ms}}, and nearly all of it is Loaf's. A function with a slower setup starts slower, and only its owner can fix that.

Keeping one free for every function would skip all this. But most functions are hardly ever called, so most of our memory would sit unused.

The pool takes memory on every host, for each language we offer. It also comes in a few memory sizes, such as 128 and 256 MB, and a function's memory limit is rounded up to one of them. And once an environment has had Loaf's code in it, it never goes back in the pool.

All this needs hosts with room. What if they're full?

## Step 6: Add machines before they are needed {#grow-shrink}

A new environment takes about half a second. A new machine takes {{host_join_min}} to join, and no shopper waits that long.

> Think first: A new machine takes {{host_join_min}} to join. How much empty room should we keep?

Call the room for one environment a place. Every place on a host is in one of three states: busy with a call, holding a paused environment, or empty. One from the warm pool counts as empty, since any function may still take it.

{{figure: places}}

The two things we grow move at different speeds. Environments can follow the calls. We start one when none is free, and remove it after {{idle_minutes}} without a call, or sooner if room is short. Machines can't follow the calls, so they must stay ahead of them.

{{figure: spare-room}}

In the first half of {{fig:spare-room}}, we order machines only when the last empty place fills. Calls don't fail yet, because paused environments can make way. But each new environment then pushes out a paused one, and some quiet function has a cold start later. Once the paused ones are gone too, calls fail.

So order earlier, while there are still empty places for the growth that comes in the meantime.

At our fastest, we grow by {{growth_per_min}}. Over the {{host_join_min}} it takes to join, that's {{spare_places}}. This is the empty room to keep. Without it, that growth would push out most of our paused environments.

A scaler watches that room. When it drops below the line, the scaler adds machines. When there is far more than we need, it empties one: no new environments go there, the calls on it finish, and the machine is given back. Adding and removing machines like this, by itself, is called **autoscaling**.

Why watch the room, and not how busy the processors are? A paused environment uses memory and no processor. A machine can be full while it looks idle.

We can also add machines by the clock, before the evening rush. That doesn't help with a surprise, so it goes on top of the empty room.

The empty places earn nothing. We pay for them to have fewer cold starts, and a margin when growth is faster than we expect. A machine may take up to {{max_run_min}} to empty, the longest a call may run.

This room covers ordinary growth. It belongs to nobody, so the first to ask can take it all.

## Step 7: Share the free room when it runs short {#share-fairly}

At 10:00, in our busiest hour, Encore's sale opens with {{surge_calls}}. Each of those calls holds a seat, and takes {{surge_run_s}}, much longer than most. So Encore wants {{surge_places}}.

Even if every paused environment makes way, we have only {{free_room}}. A minute later Loaf needs two, and there is nothing left.

{{figure: surge-room}}

> Think first: Encore wants half as much again as the room we have free. Loaf wants two places. Who gets the next free one?

| Option | Verdict |
|---|---|
| First come, first served | Breaks: Encore asks first, and for more than there is |
| A cap for each customer, and nothing else | Works at a cost: our usual cap is {{usual_cap}}, and all the caps add up to {{caps_total}}, far more than we own. A cap small enough to guarantee room would be {{equal_cap}} each, useless to Encore |
| The next place goes to whoever holds the fewest | Our pick |

Until now each assigner chose a host by itself, and none of them saw a customer as a whole. So put one part, the placer, in charge of every new environment. It knows the room on each host, and how many environments each customer holds.

While there's plenty of room, everyone gets what they ask for. When it runs short, the next free place goes to the waiting customer who holds the fewest.

Try it with 12 free places. Loaf wants 2, Paws, a pet clinic, wants 3, and Encore wants 30. Nobody holds any yet.

{{figure: share-rounds}}

The numbers in {{fig:share-rounds}} are the order the places are given in. After two rounds Loaf has its 2. After three, Paws has its 3, and Encore holds 3 as well. Encore takes the last 4, and ends with 7.

This is **max-min fairness**: small wants are met in full, and the big ones share what's left. First come, first served would have given Encore all 12.

Places must also come free again. When an Encore call ends, its environment would take Encore's next call. While others wait, the placer takes some of those environments back instead.

But we never stop a running call to make room, and some run for minutes. So we hold a little back: the last {{reserve_share}} of the free room goes only to customers who hold less than an equal share. Loaf doesn't have to wait for Encore's calls to end.

A call that gets no place within {{place_wait_s}} is refused with "too busy, try again later". The usual cap stays, as a guard against a runaway bug, and Encore had its own raised before the sale.

The cost is that part of Encore's sale is turned away until more machines join. A customer who knows its hour can pay to have room held. And paused environments made way for Encore, so some quiet functions elsewhere have a cold start.

Encore's callers were told no, and can try again. The sender of an event has already left.

## Step 8: Keep every event we said yes to {#accept}

The shop sends the event for Mira's stamp. A router says "accepted", and the shop moves on. Then the router restarts, with the event in its memory. The stamp never comes, and nobody knows.

> Think first: Nobody waits for an event's answer. When may we say "accepted"?

Write first, then say yes. The router puts the event in a queue, a list of work waiting to be done, with a copy in each of three buildings. It answers "accepted" once two of them have the event on disk. So losing any one building loses no accepted event.

{{figure: event-path@accept}}

A dispatcher takes it from there. It's a server that works through the queue. It claims the event, gets an environment just as a router does, and runs it.

The claim lasts {{claim_s}}. The dispatcher renews it while the call runs and the host still sends signs of life. If the dispatcher dies, or the host goes silent, the claim runs out and the event is claimed again.

An event leaves the queue in only two ways:

- Its run finished.
- We set it aside, in a list its owner can see. That happens after three tries in which the customer's code failed, with a longer wait before each. It also happens after {{event_life_h}} of waiting. This list is called a **dead-letter queue**.

An event that finds no place isn't refused. It stays in the queue and is tried again later, and that doesn't count as one of its three tries.

Events can also crowd each other out. So each customer's events wait in a line of their own, and dispatchers take from the lines in turn. Encore's million don't hold up Mira's one.

The write adds a few milliseconds before "accepted". And there's a bigger cost: a claim that runs out tells us only that we heard nothing. The run may have finished.

## Step 9: Run it again without doing the work twice {#run-again}

`add-stamp` put the sixth stamp on Mira's card. Then its host died, before it could say so. The dispatcher heard nothing, the claim ran out, and the event ran again. Now Mira has seven, one too many.

> Think first: The host went silent during `add-stamp`. Should we run the event again?

Did the host die before the work, or after it? From outside, the two look the same.

If we don't run it again, a stamp may be lost. We can't promise that the code runs exactly once either. After a silence nobody can tell whether the work was done, so no platform can promise that for work outside it.

So we run it again, and make the repeat easy to recognise. Every event gets an id when we accept it, and every run of it gets the same id. Mira's is `e-41`. An id used like this is an **idempotency key**: it stays the same when the work is repeated.

The function saves the id together with its work, in one database transaction. A transaction is a group of changes that all happen or none do.

```sql
BEGIN;
-- event_id is the table's primary key, so a second e-41 is refused
INSERT INTO done_events (event_id) VALUES ('e-41');
UPDATE cards SET stamps = stamps + 1 WHERE shopper = 'Mira';
COMMIT;
```

{{figure: stamps}}

Run 1 saved the id and changed 5 stamps to 6. Run 2 tries to insert the same id and is refused, so it changes nothing. The function takes that as "already done" and finishes normally. If the host had died before the commit, nothing would be saved, and run 2 would do all of it.

This holds even if both runs are alive at once. The database lets only one of them insert the id. Checking first and adding later wouldn't be safe: both runs could check before either one adds.

If the work happens elsewhere, such as a payment, the function passes the id along.

A waiting caller is different. Once the code may have started, we don't run it again. We answer that the call failed and may have run, and the caller decides. If the caller sends an id of its own with each call, the function can recognise a repeated order in the same way.

The customer has to do their part here. A function that ignores the id can do its work twice, and our docs must say so plainly.

Mira has six stamps. But our machines ran `add-stamp` twice. How many times do we charge Loaf?

## Step 10: Charge for each run once {#bill-once}

Take a case where both runs finish. The first run of `e-41` takes 120 ms. The dispatcher writes down the time used, then dies before it takes the event off the queue. The event runs again, for 90 ms, and that repeat was our fault.

> Think first: One event, two finished runs, and the second was our fault. What do we write down so that Loaf pays once?

The host times each run, and reports the time with the answer. The router or dispatcher writes one usage record to a log, a file that only grows, with a copy in each building. Only then does it pass the answer on, or take the event off the queue.

{{figure: event-path@bill-once}}

Each record has a key: the call's id and its try number. The queue keeps the try number with the event, on disk. It goes up only after the customer's code failed. When we are to blame, the repeat keeps its number, and so its key.

{{figure: one-charge}}

A billing job adds up the records of each hour, and counts each key once, by its first record. That's **deduplication**. In {{fig:one-charge}}, the two records of `e-41` share a key, so Loaf pays for 120 ms.

The repeat may run hours later. If each record went on the bill of the hour it was written, the two could land on different bills, and Loaf would pay twice. So a record also carries the time we accepted the event or took the call, and goes on that hour's bill. The bill stays open for a day, so records with the same key meet there.

The function behind `e-52` threw an error on its first try. Its second try has a new key, so its owner pays for both, as agreed.

A run cut off by a dead host has no record at all, and is free.

Why not keep a total for each customer on each host? A dead host takes its totals with it, and a total sent twice counts twice.

The write costs about {{log_write_ms}} on every call. Answering first would hide that, but a router that stops would lose the records it hadn't written.

If the log is slow, we don't fail a customer's call over our own bill. After {{log_wait_ms}} we answer anyway, or take the event off the queue, and keep sending the record.

If the log stays down, each router and dispatcher keeps only so many unsent records. It drops the rest, and those runs are free. We'd rather lose a charge than make one twice.

One host, one router or one dispatcher can now die. What if a whole building does?

## Step 11: Keep running when a building goes dark {#lose-a-zone}

A third of our machines sit in one building, and its power fails. {{lost_zone_calls}} were running there, and as many need a place elsewhere at once. The other two buildings have {{two_zone_room}} that aren't busy, even with every paused environment gone.

> Think first: A building with a third of our machines loses power. What must already be true for live traffic to carry on?

New machines take {{host_join_min}} to join. A second copy of everything, switched off, would work. But it's twice the machines, and a switch nobody has tried under load.

So don't plan to add anything at the moment something fails. Have it there already. This is **static stability**: the system carries on through the failure without changing anything first.

Each building, called a zone, gets its own routers, assigners, placer and hosts. In front sits a load balancer, which spreads calls over the zones. So a function has an assigner in each zone, and each placer shares out its own zone's room.

{{figure: zones}}

Any two zones must hold every running call, plus the usual empty room. That's {{zone_places}} in each zone, where {{zone_today}} would do on a normal day. The extra room is kept for this. The placer never gives it to a surge, or it would be gone when we need it.

When a zone stops answering, the load balancer notices. Within about {{notice_s}} it sends every call to the other two.

The same rule covers our own smaller parts. Routers keep a copy of the function table. A free environment is found without the placer, the scaler or the upload service. If those three stop, nobody can upload or grow for a while, but ready functions keep answering.

The cost is the machines that stand by, and a rough minute:

- Calls running in the dead zone are cut. Waiting callers get an error, and events run again when their claims run out.
- The room elsewhere is ready, but the environments aren't. So for a few seconds many calls have a cold start.
- A free environment in one zone is no use to a call in another. So quiet functions have a few more cold starts on any day.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is the common one: Mira orders bread, and an environment is free.

{{figure: flow-order}}

If none is free, the placer finds a place, and a host fills it.

{{figure: flow-new}}

Then the shop sends the event for her stamp. From the third message on, only the queue remembers it.

{{figure: flow-stamp}}

{{fig:stores}} shows what each part keeps. What's on disk must survive, so it has a copy in each zone. The hosts can rebuild what's in memory, and the code store refills the cache.

{{figure: stores}}

## In the interview {#interview}

Spend your time on cold starts, one customer's surge, and a machine that dies halfway. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: who waits, how long functions run, repeats, what the bill promises |
| 8 | Steps 1 to 3: one server, a wall between customers, keeping environments |
| 14 | Steps 4 to 7: finding a free one, starting early, growing, sharing |
| 13 | Steps 8 to 10: events, repeats, the bill |
| 5 | Step 11: losing a building |

Say early how long a start takes against a call, since that gap drives the first half.

Expect a push on one of these. Each is answered under Go deeper.

- An assigner stops, or a host goes silent. Who notices, and what do callers see?
- A customer uploads new code. When do calls switch to it?
- How big is the warm pool, and what happens when it's empty?
- What else can one customer use up, besides places?
- A record arrives late, after the bill was added up. Then what?

What each level should show:

{{levels}}

## Recap {#recap}

1. Strangers' code needs a wall: a microVM each.
2. The wall takes long to build: keep it for the next call, and start most of it early.
3. Many machines: an assigner knows which environment is free.
4. Machines join slowly: keep room for the growth that comes meanwhile.
5. One customer wants everything: the next place goes to whoever holds the fewest.
6. A machine dies halfway: save the event first, run it again with the same id, and bill each key once.
7. A building goes dark: the room is already there.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Sizing the warm pool {#pool-size}

On most days the pool can be tiny. Starting a microVM and the language takes well under a second. So a host that starts one or two environments a second needs only a few ready. They sit in the host's empty places.

A surge is different. If Encore's sale takes all the places it may, each host is asked for {{rush_per_host}} at once. {{fig:pool-level}} sets that against a pool of {{pool_ready}}, on a host that can start {{host_starts}} in a second.

{{figure: pool-level}}

The first calls get a pooled environment. The rest wait their turn, and the last one waits about {{rush_wait}}. So an empty pool means a longer start, not a failed call.

That wait comes on top of step 7's {{place_wait_s}}, which is only for getting a place. It has a limit too. The placer knows the line on each host. When every line is as long as this one, new calls are refused until they shorten.

A pool big enough for the surge would hold a quarter of every host, for something rare. Growing the pools before a known sale is cheaper. A language that few people use gets a pool on a few hosts only.

### When Loaf uploads new code {#new-version}

The code cache, the assigner's list and the environments are all keyed by function and version. So old and new code don't mix, and going back is just another switch.

The upload service saves the file first, then the row that names it as the newest version. Routers copy that row within a few seconds. Until then, some calls still get the old version.

{{figure: switch-over}}

A busy function has a problem here. At the switch, every one of its environments is for the wrong version, and all its callers would have a cold start. So we start some of the new version first, then switch. Calls already running finish on the old code.

A careful customer can put one call in a hundred on the new version, watch the errors, and move the rest later. The row says how to split them.

### Skipping the function's own setup {#snapshots}

Loaf's own setup does the same work each time, so do it once. When the code is uploaded, we start an environment, let the setup finish, and save its memory to a file: a **snapshot**. A new environment loads the file, and carries on from after the setup.

{{figure: snapshot-parts}}

In {{fig:snapshot-parts}}, the start falls from {{quick_start_ms}} to {{snapshot_start_ms}}. But every copy wakes up with the same memory, and three things must be made fresh:

- Random seeds, or two environments will make the same "random" ids.
- Connections, since the other end closed them long ago.
- Passwords and tokens that only last a short time.

So we run a small piece of the customer's code after each load, to put these right. Snapshots also take storage for every version, so rarely used ones go.

### Other ways to crowd out a neighbour {#other-surges}

Places aren't the only thing one customer can use up.

- **Routers.** A flood of calls costs work even when each one is refused. So each router also limits calls a second for each customer.
- **Network and disk.** Each environment gets a fixed share of its host's.
- **Long calls.** The placer takes environments back only as their calls end. So a customer whose calls all run for {{max_run_min}} can hold its places that long, and the held-back room has to last until then.
- **The held-back room.** Hundreds of small customers can surge at once and use it up. Then they wait in turn, and the scaler adds machines.
- **A cap across zones.** Each placer sees one zone. They tell each other what every customer holds once a second. So a customer can go over its cap for about a second.
- **An event that kills its host.** Our own faults don't raise the try number, so such an event could come back until its {{event_life_h}} are up. So the queue also counts our repeats, and sets the event aside after a few.

### When an assigner or a host stops {#assigner-stops}

Each assigner has a standby that hears the same news from the hosts. If the assigner is silent for a few seconds, the standby takes over, and routers are told to ask it instead.

{{figure: standby}}

The standby may have missed the last few claims. In {{fig:standby}} it thinks E1 is free. The host knows better, refuses the call, and the standby corrects its list. The router asks again.

The old assigner may only have been slow, and could come back. So each one works under a number that goes up at every handover. Hosts ignore orders with an older number.

A router can also die between claiming an environment and using it. A host that sees a claimed environment with no call for a few seconds tells the assigner it's free.

If both copies are gone, a new assigner asks every host what it's running. That takes a few seconds, and calls for those functions wait or are refused.

The placer has a standby too, and rebuilds its counts from the hosts in the same way. Until it takes over, nothing new starts. Calls that find a free environment don't notice.

**A silent host.** The placer hears the signs of life too, and gives out no places on a host that has gone quiet. The host may still be running, only cut off from us. So a host that gets no reply for {{host_silence_s}} stops everything on it. A report that still arrives late is ignored.

The event's claim lasts longer than that silence. So the old run has normally stopped before the next one starts. If it hasn't, the event's id keeps the work from being done twice.

### Edges of the bill {#exact-bill}

**Late records.** An event accepted at 10:59 may run at 15:00, and still goes on the bill of the hour from 10:00. An event waits {{event_life_h}} at most, so a day is long enough. A record that comes after the bill has closed isn't charged.

**A caller who hangs up.** The function runs on, and its owner pays.

**A router that dies after the record, before the answer.** The caller sees an error, and Loaf pays for the run, since it did run. An order sent again is a new call and a new charge.

**Lost records.** Hosts also send in how many runs they finished each hour. If the log has fewer, someone should look.

### The first minute after a zone goes dark {#zone-storm}

The room is there, but our own rush to use it can still hurt. {{lost_zone_calls}} were cut, and most of their callers try again at once. Many need a new environment.

- **Starts.** They wait in line on each host, for a few seconds at most. A call whose caller has gone is dropped from the line.
- **Retries.** Callers that all try again together make waves. So our client library waits a random moment before each new try, and longer each time.
- **Events.** They come back when their claims run out, all within about {{claim_s}}. Dispatchers let waiting callers go first.
- **The zone's return.** Its hosts are empty. The load balancer sends it a few calls first, then more each minute. A third of all calls at once would be a second storm.

### Other ways {#other-ways}

**Many calls in one environment.** This suits functions that mostly wait, such as on a slow database. Offer it as a setting, for customers whose code allows it.

**Isolates.** An isolate is a walled-off space inside one shared program. It starts in a few milliseconds. But it runs only a few languages, and the wall is thinner than a microVM's.

**Environments kept ready for a fee.** They cover calls up to the number paid for. The next one has a cold start as before.

**No functions at all.** For a service that's busy all day, a server that's always on is cheaper.
