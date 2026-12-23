## The question {#question}

Design a service that runs machine learning models for callers all over the world, and answers each within a tight time. A caller sends some facts and gets back a score. There are many models, traffic peaks in each place's evening, and one day a whole region goes down. New versions of the models must go live everywhere, without one caller ever getting a mix.

{{figure: question}}

We'll follow one payment. Loge is a shop that sells concert tickets, and tonight's big sale starts at 20:00. Ines, in Nantes, wants two.

Loge's checkout asks our service twice. At 20:04, when Ines has typed her card, it asks whether her bank should run an extra check. At 20:06, when she presses Pay, it asks again.

Each time it names two models. **Risk** scores how odd the payment looks. **Cutoff** says how high a score Loge should still accept. The two are trained together, so each expects the other's numbers.

The models themselves answer in a few milliseconds. The hard part is everything around them.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How fast must an answer be, and where is that measured? | {{target_ms}} for 99 requests in 100, from the shop's server sending the request to having the answer. The network counts. |
| Where are the regions? | You may use {{regions}}, three to a continent. A round trip to the nearest takes up to {{rtt_near_ms}}. Another on the same continent is {{sibling_extra_ms}} further, and one on another continent {{cross_extra_ms}} further. |
| How much traffic, and when? | {{global_rps}} on average, worldwide. In its evening a region gets {{evening_peak}} its own average. A sale can double one region's evening for some minutes. |
| What are the models like? | About 400, mostly small trees that take a core {{tree_ms}} a score. A neural network takes {{core_ms}}. Four of those are busy, Risk among them, with {{risk_rps}} each in one region's evening. {{quiet_models}} more are quiet, with {{quiet_rps}} each. |
| How long may a request queue? | Allow {{queue_ms}}. Our load tests keep to that until the servers are {{max_util}} busy. Call a region at that load *full*. |
| What does "no mix of versions" mean to a shop? | Models named in one request come from one release. So do the requests of one checkout. Every answer says which release made it. |
| What if we can't answer in time? | Each shop has a simple rule of its own. It would rather hear "busy" at once than get a late answer. Shops mark each request critical, such as a payment, or best-effort. About {{best_effort_share}} are best-effort. |
| What must we survive, and what does hardware cost? | Any one region lost at its evening peak. A core is {{core_price}}, and an accelerator {{acc_price}}. |

A few words first. A **region** is a group of data centres in one area, such as Paris. A **core** is one worker inside an ordinary processor. An **accelerator** is a chip built for a model's sums, such as a GPU. It costs as much as many cores.

So the service must do five things:

- Answer requests for many models from a healthy region near the caller.
- Change models everywhere, and change them back, without a mix.
- Keep answering in time when a region is full, or lost.
- Say "busy" at once to what can't be answered in time, best-effort first.
- Never give one shop another shop's answer, and catch a fault that keeps mixing them.

It should hold its target at every region's evening peak, and take back a bad release within seconds. We should also know what a million answers costs.

We leave out training the models, and deciding whether a new version is good. Copying model files to each region is done for us: we're told when they have arrived. The store we look inputs up in is someone else's design too.

## The numbers that matter {#numbers}

A few numbers decide this design, and most of them are distances.

{{figure: parts}}

**{{target_ms}} for everything.** We judge each design by what it leaves of this.

**{{rtt_near_ms}} to the nearest region and back.** A third of the time is gone before any work starts.

**{{inside_ms}} inside a region.** That covers a wait in a queue, looking up the inputs, and running the model, each at its slow end. The rest is spare.

**{{sibling_extra_ms}} more for the region next door.** That can be paid from what is spare.

**{{cross_extra_ms}} more for another continent.** That can't.

**{{risk_rps}} for Risk.** This is one region's evening for one busy model. It decides which hardware Risk runs on, and how long a payment may wait for company there.

{{all-numbers}}

## Step 1: Answer from a region near the caller {#near}

The simplest design is one data centre, say in Virginia. Ines's request leaves France and comes back {{far_rtt_ms}} later, without any work done on it. Loge waits {{target_ms}} at most.

{{figure: budget@virginia}}

> Think first: The model answers in a few milliseconds. Why can't one data centre serve the world?

A faster model won't help. The trip alone is too long, and light in a cable doesn't get faster. So the work has to come to the caller.

Run the whole service in {{regions}}, and answer each caller from the nearest. Everything a request touches must be there too. That means the models, and the inputs we look up, such as how often this card was used today. If the models were in Paris and the inputs in Virginia, each request would still wait for the ocean.

Inside each region stands a **gateway**, the region's front door. It takes a request, looks up its inputs, and hands them to a server that runs the model.

Now lay out the time, part by part. This is a **latency budget**: the time an answer may take, shared out part by part.

- The round trip to Paris: {{rtt_near_ms}}.
- A wait in a queue, the line of requests at a busy server: up to {{queue_ms}}.
- Looking up the inputs: {{feature_ms}}.
- Running the slowest kind of model: {{model_ms}}.

{{figure: budget}}

Ines's answer is back in {{near_ms}}, with {{near_spare_ms}} to spare. Few requests meet the slow end of every part, so this is a careful sum, not a typical one. We'll come back to that spare time in almost every step, because everything we add is paid from it.

The cost is nine regions to run where there was one. Each holds every model and a fresh copy of the inputs.

And Loge's server knows only one name for our service. Something must send each request to Paris, and notice when Paris is gone.

## Step 2: Let a nearby edge pick the region {#edge}

The usual first answer is DNS, the internet's phone book. Loge looks up our name and gets the address of Paris. Then Paris goes dark. Loge keeps that address until it expires, a minute later here, and some callers keep it longer.

{{figure: dark@old-address}}

> Think first: Paris goes dark at 20:06. How soon is Loge's next payment answered somewhere else, and who decides that?

The choice must be made for each request, by something that knows how the regions are right now. And it must be close to the caller, or we cross an ocean to ask.

So put small **edge sites** in dozens of cities, all answering at one shared address. The internet's own routing takes each caller to a site close by. This is **anycast**: one address announced from many places. An edge site holds no models. It keeps connections open to the regions of its continent, measures how long each takes, and picks the nearest healthy one for every request.

| Option | Verdict |
|---|---|
| DNS that answers with the nearest region | Works at a cost: nothing of ours sits in the path, but a caller keeps an old address for a minute or more |
| One shared address, answered by the regions themselves | Works at a cost: no old addresses, but routing moves all of a caller's traffic or none, and never looks at how full a region is |
| One shared address, answered by edges that choose per request | Our pick |

An edge checks each region once a second, and three missed checks take it out. It also counts its own requests that get no answer, which can show a dark region sooner.

{{figure: dark}}

Suppose Paris goes dark at 20:06, with Ines's Pay request inside. The edge that serves Loge misses three checks. By {{detect_s}} later, Loge's requests go to Amsterdam.

Ines's own request is lost. Loge hears nothing within {{target_ms}}, so it uses its own rule for her. That is the cost: for up to {{detect_s}} some requests still go to a dark region, and their shops fall back. We also have dozens of small sites to run.

Now all of Paris's callers go to its neighbours. Those have evenings of their own.

## Step 3: Keep room for half a neighbour {#room}

Say each region was built to be just full in its own evening. Paris is lost at the peak, and its callers split between Amsterdam and Frankfurt. Each is asked for {{no_room_load}} of what it can take, so the callers of all three go late.

{{figure: lost@no-room}}

> Think first: Paris is lost at its evening peak. How full may its two neighbours have been a minute earlier?

Could we borrow room when we need it? A new server needs minutes to start and load its models, and Amsterdam is over full within seconds. Could a region where it's night help? It's on another continent, and an answer from there ends at {{cross_total_ms}}. So the room has to be running already, and it has to be next door.

All three regions of a continent serve all the time, and each keeps room for half of a neighbour's peak. This is **active-active**: every region serves, with room to take over from a lost one. Each is built for {{room_factor}} its own evening. With everybody up, it's {{own_load}} full.

{{figure: lost}}

When Paris is lost, the edges split its callers between the other two by the room each has. Both land exactly full, with their queues still inside {{queue_ms}}.

Suppose Ines presses Pay just after. Her request goes to Amsterdam, a little further, and ends at {{moved_ms}}. That leaves {{moved_spare_ms}} to spare.

| Option | Verdict |
|---|---|
| Pairs of regions, each able to carry both | Works at a cost: half the fleet waits, where threes keep a third waiting |
| Threes, each with room for half a neighbour | Our pick |
| Spread a lost region over all the others in the world | Breaks: very little room each, but most of those regions are an ocean away |

The cost is plain. With all three up, a third of each region is spare even at its evening peak. Go deeper puts a price on it.

The room is there every evening, and most evenings nobody is lost. Tonight Loge's tickets go on sale.

## Step 4: Send only the excess next door {#spill}

At 20:00 the tickets go on sale, and Paris gets twice its usual evening. It's asked for {{sale_load}} of what it can take. Its servers can't keep up, and every second adds about {{sale_wait_ms}} to the wait.

> Think first: Paris is asked for a third more than it can take, and its neighbours have room. Which requests move, and how many?

The tempting answer is to send every new request to Amsterdam until Paris calms down. Watch what that does.

{{figure: excess@all-swing}}

Amsterdam gets two regions' work and is far over full. A second later every edge sees that, and sends everything back. The load swings to and fro, and both regions go late in turn.

Instead, move only the part that doesn't fit. All the edges read one small **load table**, renewed every second. For each region it holds what its own callers ask for, against what it can take. The gateways report what they serve, and the edges what they moved away.

While Paris is under full, its callers stay at home. Above that, each edge sends just the excess share of its requests to the neighbours, by the room they have. This is **spillover**: sending a neighbour only the part of the load that is above full.

{{figure: excess}}

Paris is at {{sale_load}}, so moving {{spill_share}} of its requests brings it back to full. Amsterdam and Frankfurt take half of those each, and go from {{own_load}} to {{after_spill_load}}.

Why don't the edges all jump at once? They read the same table and do the same sum, so they move about the same share without asking each other. They change it a few points at a time. And the table counts what Paris's callers *ask for*, including what was moved away. Otherwise Paris would look just full a second later, and the edges would bring it all back. Only a dark region is left at once.

The cost falls on the moved requests: each pays {{sibling_extra_ms}} more. Three in four of Paris's payments still end at {{near_ms}}, and a moved one at {{moved_ms}}. And since the share climbs in small moves, Paris is over full for the first seconds of a sale. Step 10 says who hears "busy" then.

A moved payment has only {{moved_spare_ms}} to spare. Whatever we add to the work inside a region now comes out of that.

## Step 5: Wait two milliseconds for company {#window}

Look inside Paris now, at Risk. It's a neural network, and each score keeps a core busy for a while. For this one model Paris needs {{risk_cores}}, at {{risk_cores_cost}}, and every other region needs as many.

An accelerator scores a payment in about a millisecond. But one payment at a time, Paris would need {{solo_accs}}, at {{solo_cost}}. That's far worse.

{{figure: window@alone}}

> Think first: Several payments can share one run on an accelerator. If a payment waits a little for company, what tells us when to stop waiting?

One run of the model on the accelerator is a **pass**. A pass has a fixed cost of about a millisecond, and each payment in it adds only a fiftieth of that. So a pass for one payment is nearly all waste, and a pass for thirty costs little more.

So the server holds the first payment for a moment, and takes those that arrive meanwhile into the same pass. That moment is the **batching window**: how long the first request waits for others, before one pass runs them all.

{{figure: window}}

How long should it be? A longer window needs fewer accelerators and spends more of the budget. At home there's plenty of room for that. But the last step left a moved payment with {{moved_spare_ms}}, and the window must leave some of it.

{{figure: window-cost}}

| Option | Verdict |
|---|---|
| No window | Breaks: {{solo_accs}} for Risk in Paris |
| A window of {{window_ms}} | Our pick: {{risk_accs}}, and a moved payment ends at {{moved_window_ms}} |
| A window of {{wide_window_ms}} | Works at a cost: one accelerator fewer, but a moved payment has nothing left for a slow moment |

So the slowest path sets the window, not the usual one. With {{window_ms}}, one accelerator scores {{acc_rate}}, about 30 to a pass when it's full.

{{risk_accs}} carry Risk's evening in Paris with the room of step 3, for a third less than the cores cost. If one of them fails on an ordinary evening, the other three still carry it.

What if we waited for 30 payments, however long that took? At night 30 take far longer to come, and the first one would wait past its time. A window has a clock, so nobody does.

The cost is that every payment waits up to {{window_ms}}, at home and away. Risk is now cheaper on accelerators. Should the other neural networks move too?

## Step 6: Give each model the cheaper hardware {#place}

Accelerators saved a third on Risk, so somebody asks to move the {{quiet_models}} quiet ones as well. On two accelerators each, those cost {{quiet_accs_cost}} in one region. On cores they cost {{quiet_cores_cost}}.

> Think first: Risk was cheaper on accelerators. How do you decide for the next model?

Look at what each kind of hardware charges for. Cores cost in proportion to the traffic: half the requests, half the cores. Accelerators come whole, and a model needs two in a region, so that one can fail. A model with little traffic pays for both and hardly uses them.

So below some rate of requests, cores win. For our networks the two cost the same at {{breakeven_rps}} in one region's evening. Risk gets three times that. A quiet network gets less than a sixth of it.

{{figure: cheaper}}

A quiet network needs 22 or 23 cores with its room for a neighbour, which is under a dollar an hour. Two accelerators are six dollars. Risk is the other way round: {{risk_cores_cost}} on cores, and {{risk_accs_cost}} on accelerators.

Couldn't several quiet models share an accelerator? A pass runs one model. A quiet one, built for 3,000 requests a second, puts only about seven in each pass, and those half-empty passes keep an accelerator about half busy. Even packed with no waste, the {{quiet_models}} would cost {{packed_cost}}, twice what the cores do.

So each busy network gets accelerators of its own. The rest share **core servers** in two groups, called pools: one for the quiet networks, and one for the small trees, Cutoff among them. Every server in a pool holds all of the pool's models, so any of them can take any request for the pool.

The load table changes with this. One pool can be full while another is idle, so the table now has a row for each pool in each region. A request counts as the fullest pool it needs. If Paris is short of accelerators but not of cores, only requests that need Risk move.

The cost is two kinds of servers to run, and a sum to repeat when a model's traffic grows or prices move.

Risk and Cutoff now run on different servers, in every region. Tomorrow both get a new version.

## Step 7: Stamp each request with one epoch {#stamp}

Risk 8 and Cutoff 8 are going live, and servers switch when they are ready. Ines presses Pay. A server with Risk 8 scores her 0.63. A server still on Cutoff 7 says to accept up to 0.60. Loge refuses a good payment.

{{figure: mix@ready-first}}

The sevens together would accept her: Risk 7 gives her 0.41. So would the eights. Risk 8 gives everybody higher numbers, and Cutoff 8 knows that and accepts up to 0.80. Only the mix refuses her.

> Think first: Risk and Cutoff run on different servers. What makes sure Ines gets both from the same release?

Switching the two at the same moment isn't enough. Her card check may reach a server before the switch, and her Pay check one after it.

So decide the versions once for each request, before anything runs. An **epoch** is a number that names one version of every model. Epoch 41 names the sevens, and 42 the eights. The edge stamps the number on the request, and every server, in any region, uses the version it names.

{{figure: mix}}

A server that doesn't hold that version says so, and the gateway tries one that does. It never answers with another version. The answer carries its epoch, and the gateway logs it, so we can always say which versions judged a payment.

That covers one request. A checkout is two. So Loge sends the number back with the next request of the same checkout, and the edge keeps it instead of stamping a new one.

Ines's card check at 20:04 was stamped 41: Risk 7, Cutoff 7, no extra check needed. By 20:06, when she presses Pay, the edge stamps new checkouts 42. Hers comes back with 41. Suppose it's one of those moved to Amsterdam. It is scored there by the sevens again, and she's accepted.

A checkout can't hold an old number for ever. The edge writes down when it gave the number, and after half an hour it stamps a new one.

The cost is memory. Two versions of a model stay loaded side by side until the last checkout on the old number is over. Step 8 checks that they fit.

One thing is open. Regions don't load at the same pace. Paris has the eights already, and Frankfurt hasn't. When may an edge start to stamp 42?

## Step 8: Load it everywhere, then switch once {#switch}

Paris loads the eights in a minute, and Frankfurt takes nine. Suppose the edges start stamping 42 when Paris is ready. Paris is lost a minute later, and its checkouts on 42 arrive in Frankfurt, which has never heard of it.

{{figure: switch@prepare}}

> Think first: Regions finish loading at different times. When may the first request be stamped 42?

When every region can answer it. So split the release in two parts, called **prepare and commit**: load the new versions everywhere first, then switch with one write.

1. **Prepare.** Every region loads the new versions beside the ones in use, and warms them up on recorded requests. It reports ready when enough servers hold them to carry a neighbour's share too.
2. **Commit.** A release job makes one write to a small store that is copied across continents: make 42 current, if 41 still is.

Edges read the current number every two seconds. For a moment some stamp 41 and some 42. That does no harm, since every region holds both.

{{figure: switch@commit}}

At 19:57 Paris is ready, and at 20:05 Frankfurt, the last of the {{regions}}. The write makes 42 current, and within two seconds new checkouts get the eights everywhere.

Going back is the same write. Suppose 42 turns out bad at 21:00. Epoch 43 names the sevens, which stay loaded for a day. The write for 43 lands, and within two seconds every edge that can reach the store has stopped stamping 42. It also marks 42 as bad, so checkouts that hold it are stamped again.

{{figure: switch}}

| Option | Verdict |
|---|---|
| One region after another | Works at a cost: a bad version hurts one region first, but until the last is done a moved checkout meets a region without its epoch |
| Every region at an agreed time | Breaks: a region that isn't ready at that second must mix versions or refuse |
| Load everywhere, then one write | Our pick |

Do two versions fit in memory? The tightest case is a core server for the quiet networks, which holds all {{quiet_models}}. Two versions of each, the copy being loaded and the server's own needs come to {{two_versions_gb}} of its {{server_gb}}. An accelerator holds only one model, so two versions of Risk are easy.

Three versions would need {{three_versions_gb}}, which doesn't fit. So a server holds two at most. Before the next version of a model loads, the older one goes, once its last checkout is over. That gives up the quick way back to it.

There are other costs. The slowest region holds up every release, so there's a deadline: past it the release is dropped, and nobody switches. A dark region is left out of the count, and loads the current epoch before it takes callers again.

A checkout caught by a rollback does see two epochs, on purpose: better that than a version we know is bad. And a bad version reaches every region at once. Go deeper gives it to a few checkouts first.

Ines now gets the right versions, in the right region. But now and then the server that has her request stops for a moment.

## Step 9: Send a slow request a second time {#second-copy}

Now and then a server stops for {{stall_ms}}. It may be cleaning up its memory, or another program on the machine is in the way. {{stall_share}} of requests meet one of these stops, and end near {{stalled_ms}}. Our promise lets only 1 in 100 be late.

{{figure: second@one}}

> Think first: One request in fifty is caught by a server that has stopped for a moment. How do you save it inside the budget?

Health checks can't help. They run once a second, and the stop is over long before. Waiting for the slowest a region should be, and only then trying again, is too late: a second try as slow as that ends at {{retry_ms}}.

But most requests are quick, so we can tell early. Half are through a region within {{typical_ms}}, and 95 in 100 within {{hedge_delay_ms}}. A request that takes longer than that has probably met trouble.

So the gateway watches the clock. After {{hedge_delay_ms}} without an answer it sends a second copy to another server, and takes whichever answer comes first. This is a **hedged request**: a second copy of a slow request, where the first answer wins.

{{figure: second}}

Ines's request lands on a server that has just stopped. {{hedge_delay_ms}} later a copy goes to a second server, which answers in the usual {{typical_ms}}. Loge has the answer after {{rescued_ms}}. Even a copy that meets the slow end of every part is back in {{rescued_slow_ms}}.

If servers stop independently of each other, both copies are caught in only {{both_stall}} of requests. A score changes nothing, so running it twice is safe.

What does it cost? Only about 5 requests in 100 wait that long, so the copies add about that much work. We make that a hard limit: 5 copies for every 100 requests, and no more. In a sale every request is slow. Without the limit we would copy them all, and double the load at the worst moment.

Why not send every request twice from the start? That doubles the work too. A region that is two thirds full would be asked for a third more than it can take.

The copy stays in the region, since next door is {{sibling_extra_ms}} further. A payment that was already moved is usually rescued as well, but not if its copy is slow too. And the limit means copies save nobody when the whole region is slow.

With a neighbour lost, each region is exactly full, with no room even for the copies. What if a sale comes on top?

## Step 10: Say busy before it is too late {#refuse}

Suppose Frankfurt is lost, and then Loge's sale starts. Paris is asked for {{worst_load}} of what it can take, and Amsterdam is full with nothing to lend. In one second the wait in Paris grows by about {{worst_wait_ms}}. Soon every answer is late, Ines's too.

{{figure: door@everyone}}

> Think first: There is more work than this region and its neighbour can do. Who is answered, who isn't, and when do they find out?

If we queue everything, everyone gets a late answer that no shop can use. The servers stay busy doing work nobody will read. So some requests must be refused, and early enough for the shop to use its own rule.

The edge writes on each request how much of its time is left, and every hop takes off what it used. The gateway knows how long the wait at its servers is. If the wait and the work don't fit in the time left, it says "busy" at once. This is **load shedding**: refusing some work early, so that the rest is answered in time.

{{figure: door}}

Who goes first? Best-effort requests may join only while the queue is short, so they are the first refused. Critical ones may use the whole {{queue_ms}}. Second copies are kept for critical requests too.

Paris refuses {{refused_share}} of its requests, which leaves room for the critical ones and their copies. {{best_effort_share}} are best-effort, if the sale keeps the usual mix, so the critical ones still fit. Loge's page shows no "people also booked" list. Ines's payment is scored in time.

One rule follows from this. A shop that marks everything critical would push the others out. So each shop has an agreed amount of critical work, and past it its requests count as best-effort.

Count that amount in server time, not in requests. A score from a neural network takes a core {{cost_ratio}} as long as one from a small tree. A shop inside a limit on requests could still fill the servers.

What if all the sale's extra traffic were payments? The critical work alone would come to {{all_pay_load}}. Then a shop past its agreed amount hears "busy" for some payments too, and uses its own rule for them.

The cost is that some of what we refuse could have made it, since a wait is a guess. And shops must keep a rule of their own that works. In the first seconds of a sale, before the excess has moved next door, this same door refuses the best-effort requests in Paris.

Ines is answered, whatever the evening brings. Is the answer always hers?

## Step 11: Keep one shop's answer from another {#isolation}

Ines's payment shares a pass with customers of Brume, a perfume shop that uses the same models. Her second copy may answer after the first has gone back. Each is a place where a score could reach the wrong shop.

{{figure: crossings@places}}

> Think first: Where could Brume be handed Ines's score, and how would you find out?

Close each place first.

- **Who is asking.** The edge knows the shop from its key, and writes the shop's name on the request. Nothing in the request's body can change it.
- **Inputs.** They are looked up under that name. So Loge can't ask for a Brume customer.
- **The shared pass.** Request id, copy number and shop travel through the pass beside the inputs, row by row.
- **Late answers.** The gateway passes on only an answer that matches a request it still waits for. The first copy of Ines's request answers when her payment is done. Nobody waits for that id, so the answer is dropped.

Could each shop just have its own servers? Most shops are small, so their servers would stand idle, and no pass would ever be shared. That suits only a shop that pays for it.

These checks can't see everything. Suppose a bug hands out the scores of a pass one row off. The names are right, and the scores are wrong.

So we also plant **test payments**, from a made-up shop. We know what each version should score them. They run in every region all day, in the same passes as real ones, and every score is compared.

{{figure: crossings}}

With that bug, a test payment that should score 0.12 comes back 0.63, and the alarm rings. An older epoch wouldn't help here. It names models, and this fault is in the server's own code. So the servers that gave wrong scores are taken out, and their last code release is taken back. If the model's own file were wrong, we would take back the epoch.

The cost is one request in 1,000 spent on tests. A rare mix-up can pass about 1,000 times before one touches a test. So this catches a bug that keeps happening, and can't rule out a single one.

That's the whole design.

## The final design {#final}

{{figure: map}}

First, Ines's Pay request on an evening when nothing goes wrong for her.

{{figure: flow-pay}}

And a release, from loading to the way back.

{{figure: flow-release}}

## In the interview {#interview}

Start with the clock. Write the target on the board and take off the network, the queue, the lookup and the model. What's left decides most of the choices that follow. Here is one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the target and where it's measured, the regions, what a mix of versions means |
| 8 | Steps 1 and 3: the budget, and how much room each region keeps |
| 12 | Steps 2, 4 and 6: edges, moving the excess, hardware for each model |
| 9 | Steps 7 and 8: one epoch for each request, loaded everywhere before one write |
| 9 | Steps 5, 9 and 10: the window, second copies, refusing in time |
| 7 | Steps 3 and 11: losing a region, isolation, and the cost |

Say early that another continent is too far. It rules out half the ideas people offer for a lost region.

Expect pushes on a region that is slow but not dead, on data that lags after a move, on a bad release that reaches everyone, and on the price of the spare room. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one payment against the clock, and answered each thing that got in its way.

1. An ocean is too far: run the whole service near each caller.
2. A cached address outlives its region: nearby edges choose for each request.
3. A lost region's callers need somewhere close: every region keeps room for half a neighbour.
4. A sale overfills Paris: move only the part above full.
5. One payment wastes a pass: wait a moment for company, as long as a moved payment can afford.
6. Quiet models waste accelerators: work out the cheaper hardware for each.
7. Two models, two releases: one number decides the versions before anything runs.
8. Regions load at their own pace: load everywhere, then one write.
9. A server stops for a moment: send a second copy, within a limit.
10. More work than room: refuse early what can't be in time.
11. Two shops meet in one pass: check names on every row, and plant payments with known scores.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the pushes that come after the core.

### A region that is slow, not dead {#slow-region}

Paris passes every health check, but its lookup store has gone slow. Requests there now end at 55 ms. A check that asks "are you there?" never sees it.

So each edge measures for itself. For every region it keeps how long its own requests took, and looks at the slow end: the time that 99 in 100 stay under.

When should it move traffic away? A moved request ends at {{moved_window_ms}} at its slow end. So home must be worse than that before a move helps.

{{figure: slow}}

At 55, Paris loses callers to its neighbours. At 45 it is slower than usual, yet still sooner than a move, so it keeps them.

The edges move them a few points at a time, by the room next door, as in a sale. They keep sending a few requests to Paris to see how it does, and bring callers back only after some calm seconds. If the neighbours have no room, moving would only make them slow too, so Paris keeps its callers and refuses what won't be in time.

### The same card in two regions {#fresh-inputs}

Risk looks at how often a card was used in the last minute. Someone uses a card in Paris, and a second later the next payment with it is moved to Amsterdam. What does Risk see there?

Each region writes to its own store and copies to the others in the background, usually within seconds. So Amsterdam's count can miss the newest uses.

{{figure: two-counts}}

Could every write wait until all regions have it? Then each payment would wait for trips between regions, and that spends the budget. So we accept the gap, and make it small where it matters.

Loge knows its own checkout. It can send what it knows in the request, such as "third try in this checkout", and that needs no store at all. And a fast run of uses still shows in the region where most of them land. What's left is a short time in which a moved payment is judged on slightly old counts. Say so to the people who train the model, and train it on the same kind of counts.

### A new release for a few checkouts first {#few-first}

One write changes every region within seconds. If 42 is bad, every shop gets it within seconds too. Tests on recorded requests catch a lot, but not all.

Once both epochs are loaded everywhere, the current record can name a share as well: 1 checkout in 100 gets 42, and the rest get 41. A hash of the checkout's id picks them. A hash turns the id into a fixed number, so the same checkout always falls on the same side.

{{figure: few}}

Now compare the two groups: the scores, the share of payments refused, the time taken. If they look alike, widen the share by the same write, until it's everyone. A rollback sets the share to none.

How many checkouts are enough? Say 2 in 100 payments are refused today. To notice that it became 3 in 100, a few thousand checkouts in the small group will do. At our traffic that takes seconds. A shift in one small shop, or in real fraud, takes days to show, and no early look will find it.

### Rolling back while a release waits {#two-releases}

Epoch 42 is live, with the eights. The next release, 44, is loaded and waiting for its write. It's built on 42, and adds a new model for Loge's "people also booked" list. Then 42 turns out bad, and 43 brings back the sevens.

If the write for 44 landed now, it would bring the bad eights back. It doesn't, because of its condition. It says "make 44 current, if 42 still is", and 42 isn't. The write fails, as it should. The release is prepared again on top of 43, and everything it names is already loaded.

The same condition covers a release job that stalled and wakes up late: its write names an epoch that has passed.

What if the waiting release held a Risk 9? Loading it would have pushed the sevens out of memory, and with them the quick way back. So a new version of a model isn't loaded until the last one has proved itself, for a day here.

### What a million answers costs, and the idle room {#cost}

One region's model servers cost {{region_cost}}. The four busy networks take the largest part.

{{figure: money}}

All the regions together come to {{fleet_year}} a year. At the average load that's {{cost_per_million}} for a million answers. Edges, gateways, input stores and traffic between regions come on top.

A third of the fleet is spare at the evening peak, which is {{spare_year}} a year. That is what surviving a lost region costs. Can we make it earn something?

At night, give cores back: a region then needs far fewer, though never less than half of what its neighbours need at that hour. Keep the accelerators, since getting new ones may take days. Run best-effort work on the spare ones, such as scoring old payments again, and stop it the moment a neighbour is lost.

A fourth region on each continent helps too. A lost region would then split three ways, and only a quarter of each would be spare. It costs one more region to run.

### When an edge, the table or the store is lost {#lost-parts}

**An edge site.** A site that is taken down stops announcing the shared address, and routing hands its callers to the next one. A site that dies silently takes longer. So shops keep a second address, answered by other sites, and try it when the first doesn't answer.

**The load table.** Each continent has one, with a standby. If new loads stop coming, edges keep the last table and still do their own checks and timings. Gateways still refuse what won't be in time. So a sale is handled less evenly, but nothing stops.

**The epoch store.** Edges keep the last number they read, and serving goes on. Until the store is back, no release starts, and none can be taken back.

What about one edge that can't reach the store, while the others can? It may still stamp 42 after it was marked bad. The gateways read the store as well. One that knows 42 is bad stamps the request again before any model runs, so both models agree.

### Data that may not leave a country {#must-stay}

Some shops' payments must be handled inside one country. The edge reads that from the shop's record, and offers only the regions that are allowed.

Where only one region is allowed, nothing can stand in for it. If it's lost, those shops hear nothing and use their own rule. If that's not acceptable, they need a second region in the same country, and someone has to pay for it.

Their share of the load is counted apart, too. It can't spill next door, so in a sale it stays, and other shops' requests move first.
