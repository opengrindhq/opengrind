## The question {#question}

A courier service carries parcels across one city. A shop asks for a driver, and the parcel should be delivered within the hour. Drivers carry several parcels at once, so they pick up and drop off along the way.

Here's one small problem to keep in mind. It's 14:00, and Tess, who runs a flower shop, has a bouquet for Hill Road. Two drivers are out, and {{fig:question}} shows them.

{{figure: question}}

In every street picture here, one block is one minute. Idris is 2 minutes from the shop, with a cake for North Gate. June is 7 minutes away, with shoes for Canal Street.

Who should collect the bouquet? Step 3 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Does a driver carry one parcel at a time, or several? | Several. A bag holds {{bag_max}}, and drivers pick up and drop off along the way. |
| Within the hour from when? | From the moment the shop asks. If we can't do it, say so before the shop agrees. |
| Can a driver turn a parcel down? | No. They're on shift and take what they're given. But they can tell us they can't go on. |
| How big is the city? | {{drivers}} on the road, and {{parcels_hour}} at the busiest time. |
| What does the shop owner see? | Who has the parcel, where they are, and when it will arrive. Not the driver's other customers. |

So we choose one driver for each parcel, and give each driver an ordered list of stops. We react when a driver is late, goes silent or can't go on. And we show the shop owner each parcel until it arrives.

We're not building prices, drivers' pay or shifts. We don't make our own map either: a routing service gives us travel times, and a map to draw on.

## The numbers that matter {#numbers}

Three sums shape the design.

A parcel carried alone takes a driver about {{solo_min}}: a ride to the shop, a ride to the customer, and a few minutes at each door. At the busiest time, that would need {{solo_drivers}}, and there are {{drivers}}. So each driver has to carry several.

Trying every driver for every parcel would need {{lookups_all}}. A routing service gives us about {{routing_rate}}. So we can only try a few drivers for each parcel.

The drivers' phones send {{report_rate}} between them. One database takes that easily. So parcels and plans can live in one place, and change together.

{{all-numbers}}

## Step 1: Send the closest free driver {#closest-free}

Tess has a parcel at her shop. Someone has to come and take it to the customer. Start on a quiet morning, when every driver is free.

> Think first: Every driver is free, and Tess has one parcel. What's the simplest system that gets it collected?

One database holds a row for each parcel and a row for each driver. Tess's app calls our server, and the server saves the parcel as waiting. The drivers' apps send where they are every few seconds. Each report writes over the last place in that driver's row.

A **dispatcher** is a small program that takes waiting parcels and chooses a driver for each. It picks the closest free driver. It writes on the parcel who is coming for it, and marks that driver busy, in one save.

The driver collects the parcel, delivers it, and is free again.

The order matters: the parcel is saved before anyone looks for a driver. If the dispatcher stops halfway, it starts again and finds the parcel still waiting. If nobody is free, the parcel waits too.

For now there's one dispatcher, so nobody else is choosing drivers. The cost: a driver is busy until the parcel arrives, with an almost empty bag.

## Step 2: Carry several parcels at once {#several-at-once}

Now the busiest hour. Carried alone, a parcel takes a driver about half an hour, doors included.

> Think first: {{parcels_hour}} at half an hour each needs {{solo_drivers}}. We have {{drivers}}. What has to change?

Let a driver collect a second parcel before dropping off the first. June already has the shoes for Canal Street. {{fig:two-trips}} shows two ways to add Tess's bouquet.

{{figure: two-trips}}

One after the other, she drops the shoes, rides to Tess's shop, then to Hill Road. That's 35 minutes. If she collects the bouquet on the way, both parcels arrive in 21. We count only riding here. Each door adds a few minutes more.

So "busy" now says too little about a driver. Each driver gets a **route plan**: the stops still to make, in order, with the time we expect them at each. A stop is a pickup or a drop-off, and stops for different parcels can mix. One rule always holds: a parcel's pickup comes before its drop-off.

| Option | Verdict |
|---|---|
| Give each driver a queue of parcels, one after another | Breaks: each parcel still takes its own half hour, so the queues only grow |
| Hire more drivers | Works at a cost: half as many again, each with one parcel in a bag that holds {{bag_max}} |
| Keep a plan whose stops can mix | Our pick |

The cost is that the order of stops now matters. A poor order can take longer than two separate trips. And every driver has a plan, and nobody is simply free. Which plan should a new parcel join, and where in it?

## Step 3: Choose the plan it adds least to {#fewest-added}

Back to the problem from the start. Idris is 2 minutes from the shop, and June is 7. Idris looks right, and is the wrong choice.

> Think first: Idris is 2 minutes from Tess's shop, June is 7. How do we decide who collects the bouquet?

{{fig:streets}} shows where each one is going.

{{figure: streets@as-they-are}}

Idris is taking a cake across town. June's way to Canal Street passes a block from the shop, and Hill Road is just past Canal Street.

So ask how many minutes the parcel adds to each driver's plan. {{fig:fits}} lists every place the bouquet can go.

{{figure: fits}}

June's plan takes 14 minutes now. Her best order is the shop, Canal Street, Hill Road, which takes 21. So the bouquet adds 7.

Idris's plan takes 12 minutes now, and his best order takes 36. So it adds 24. June takes the bouquet.

{{figure: streets@two-plans}}

For one plan, try the pickup in every gap: before the first stop, between any two, or after the last. Then try the drop-off in every gap from there on. The other stops keep their order.

The fewest minutes we find are that plan's price for the parcel. The driver with the lowest price gets it.

This is **cheapest insertion**. It settles the driver and the order together.

The travel times come from a routing service. For two places, it gives the minutes between them, and the way: which streets to ride.

| Option | Verdict |
|---|---|
| The closest driver to the shop | Breaks: it picks Idris, and costs 24 minutes where June costs 7 |
| Try every order of every stop, for each driver | Works at a cost: sometimes finds a better order, but a long plan has thousands, and a driver's stops could reshuffle at every new parcel |
| Fit the new stops in, and keep the others in their order | Our pick |

Does this give us enough drivers? Say a well-placed parcel adds about {{added_min}}, doors included. Then the busiest hour keeps {{fitted_drivers}} busy, and the rest is room for bad luck. Check that assumption against real plans.

The cost is that we can miss a slightly shorter order, because the old stops never swap places. And so far we've only counted minutes. Is the cheapest place always one we may use?

## Step 4: Refuse a fit that breaks a promise {#keep-promises}

Look again at Idris's cheapest order. His cake was promised at North Gate by 14:30. That order brings it at 14:36.

> Think first: Suppose only Idris could take it, and his cheapest order adds 24 minutes. Do we use it?

No. The shop that sent the cake was promised a time too. {{fig:cake-late}} puts his two best orders beside both promises.

{{figure: cake-late}}

With the bouquet first, the cake is 6 minutes late. With the cake first, it arrives at 14:16 and the bouquet at 14:38. That adds 26 minutes rather than 24, and keeps both promises.

So give every drop-off its latest time, which is the time we promised. The stretch of time in which a stop has to be made is its **time window**. A fit is allowed only when two things hold:

- Every stop in the new plan is still on time, including the parcels that were already there.
- The bag never holds more than {{bag_max}}.

We take the cheapest fit that passes, across all the drivers we tried.

Tess learns the time before she agrees. Her app shows that fit's time as a quote, an offer she can take or leave. It lasts a minute, and holds no place in the plan. Until she agrees, the bouquet's row says `quoted`, and no driver can be given it.

When she agrees, the row turns to `waiting`. We check that the fit still works, and only then save it.

If another parcel took the place meanwhile, we fit the bouquet in again. If that makes it later, Tess gets a new quote first. And if no fit passes at all, she sees the earliest time that would, and decides.

There are two costs. Some cheap fits are refused, so drivers ride a little further. And our times are forecasts, so we keep a few minutes spare in every promise. Go deeper says how many.

One parcel now needs a price from every plan in the city. How much work is that?

## Step 5: Try only the drivers who pass near {#zones}

Trying one parcel in one full plan takes dozens of travel times. Doing that for every driver, at the busiest time, takes {{lookups_all}}. The routing service gives {{routing_rate}}, as {{fig:lookups}} shows.

> Think first: Pricing every plan in the city needs {{lookups_all}}, and we get {{routing_rate}}. Which drivers are worth trying?

{{figure: lookups}}

Most drivers are nowhere near Tess. So cut the city into zones, each a few minutes wide. A first idea is to try the drivers in the shop's zone and the eight around it. {{fig:zone-grid}} shows what that misses.

{{figure: zone-grid@nine-read}}

Idris is in a zone beside the shop's. June is two zones away, so we'd never ask her. Yet she's on her way through.

So for each zone, we list the drivers who are in it now, and those whose plan goes through it soon. The routing service gave us the way, so we know which zones each plan crosses. June is listed in the shop's zone before she gets there.

A lookup by place like this is a **spatial index**. We'll call ours the zone index.

{{figure: zone-grid@plans-listed}}

For the bouquet, the dispatcher reads the shop's zone and the eight around it. It ranks the drivers listed there by a rough sum, as if they could ride in straight lines, and keeps the best {{shortlist}}. It asks for real travel times only for those. That takes {{lookups_short}}, well inside what we get.

| Option | Verdict |
|---|---|
| Give each zone its own drivers and its own parcels | Breaks: June crosses five zones with one parcel, and a driver just over an edge is never asked |
| List each driver only where they are now | Works at a cost: finds Idris, and misses June, who is on her way |
| List each driver in every zone their plan crosses | Our pick |

The cost is that the zone index changes with every plan. And a good fit is missed when the rough sum ranks it too low. If nobody on the short list passes, the dispatcher also reads the zones just outside those nine.

There's still only one dispatcher. If it stops, no parcel in the city gets a driver.

## Step 6: Change a plan without losing a parcel {#two-writers}

So we run a second dispatcher. Now two programs can change June's plan at once, and one of the parcels can vanish.

> Think first: Two dispatchers read June's plan in the same second, and each adds a parcel. What happens, and what stops it?

At 14:00, a bakery sends a loaf to Mill Lane, in the same second as Tess's bouquet. Each dispatcher takes one parcel. Both read June's plan, fit in their own parcel, and save. {{fig:lost-parcel}} shows what the second save does.

{{figure: lost-parcel}}

It writes over the first. June's plan has the loaf and not the bouquet, while the bouquet's row still says June is coming.

So put a version number on every plan. A dispatcher reads version 7 and works out its fit. It saves only if the plan is still at 7, and that save makes it 8.

{{figure: checked-save}}

The bouquet's save lands first, so the loaf's save is refused. That dispatcher reads version 8 and works out its fit again. On the old plan, the loaf added 12 minutes. On the new one it adds only 7, since June now goes on to Hill Road anyway.

Saving only if the version hasn't moved is called **optimistic locking**. Nothing is locked while anyone is thinking. A quote is checked the same way when Tess agrees: if the plan is still at the version it was priced on, the fit still works.

The parcel must also say that June is coming, and it must never disagree with the plan. So both change in one **transaction**: a set of changes that all happen, or none do.

```sql
-- the program fills in each name that starts with a colon
BEGIN;
UPDATE plans SET stops = :with_bouquet, version = 8
 WHERE driver = 'June' AND version = 7;
UPDATE parcels SET coming = 'June', status = 'given'
 WHERE id = :bouquet AND status = 'waiting';
-- unless each changed exactly one row, ROLLBACK and fit again
COMMIT;
```

The second check matters too. If both dispatchers pick up the same bouquet, only one finds it still waiting. So a parcel never gets two drivers.

| Option | Verdict |
|---|---|
| Lock June's plan while a dispatcher works on it | Works at a cost: each parcel tries {{shortlist}}, so it would hold up all their plans while it waits for travel times |
| Check the version when saving, and try again if it moved | Our pick |

This works because parcels, plans and the zone index sit in one database. One is enough here. The biggest stream of writes is the phones' {{report_rate}}, and a database takes about {{db_rate}}.

The cost is a lost race now and then, which means fitting a parcel in twice.

June's plan in the database is now right. But June is riding by the plan on her phone.

## Step 7: Get the new plan onto June's phone {#phone-behind}

June's phone had no signal when the two parcels joined her plan. It still says Canal Street. She's about to ride past the flower shop.

> Think first: June's plan changed while her phone had no signal. How does she find out, and how do we know that she has?

June's app keeps a connection open to a gateway, a server that can send to phones. When her plan changes, the gateway sends it. But that message can be lost, and nobody would know.

So the app also says which plan version it shows, each time it reports its place. {{fig:old-plan}} follows one.

{{figure: old-plan}}

June's phone shows 7, and her plan is at 9. So the answer to her report carries the newest plan. We don't try to make every message arrive. We compare the two sides and mend the difference, which is called **reconciliation**.

June's taps go the other way: collected, delivered, running late. The app saves each tap on the phone, and sends it until we answer. Each tap has an id, so a repeat changes nothing.

A tap says what June has already done, so an old plan version doesn't make it wrong. But the parcel must still be hers. If it went to another driver while her phone was away, we refuse the tap and send her the newest plan. A tap we accept moves the version on, so a dispatcher halfway through a fit has to look again.

The cost is time. With no signal, June keeps riding by an old plan. With signal, she catches up within {{report_s}}.

June knows where to go. Tess, in her shop, still knows nothing.

## Step 8: Let Tess follow her parcel {#follow-parcel}

Tess wants to know who has the bouquet, where it is, and when it will arrive. Until now, the parcel's row says only who is coming for it.

> Think first: Tess opens the bouquet's page. Where does its arrival time come from?

Start with who has it. Give the parcel's row a second name: the driver who has it. When June collects the bouquet, her name moves from "coming" to "has it".

It's tempting to save the arrival time on the parcel when June is chosen. That would say 14:21. Then the loaf joined her plan, and she gets there at 14:25. So we read the time from the plan, whenever Tess's page asks.

{{figure: parcel-page}}

A small program of its own, the tracking service, reads three rows, as {{fig:parcel-page}} shows. The parcel's row names the driver. That driver's plan has a time for Hill Road. And the driver's own row has their last place.

Which driver's plan, if the row has two names? The one who is coming, since they make the delivery. If nobody is coming, the one who has it. The service keeps no copy, so when the loaf joined June's plan, Tess's page moved to 14:25 by itself.

The page shows June's first name, the time, and how many stops come first, but never whose. Her dot appears on the map once she's on her way to the shop.

Next to that row, we add an event for each thing that happens: asked for, given to June, collected, delivered. Events are only ever added, so the parcel's whole story can be read later.

Tess's page asks again every {{page_poll_s}}, which is called **polling**. Say every parcel of the last hour is watched at once. That's {{page_loads}}, or {{row_reads}}.

Add the phones' reports, a look at the plan's version for each, and what the dispatchers read. In all it's {{db_load}}, and one database takes {{db_rate}}.

| Option | Verdict |
|---|---|
| Save the arrival time on the parcel when the driver is chosen | Breaks: the next parcel that joins the plan makes it wrong |
| Send every change to Tess's page over an open connection | Works at a cost: fresher by a few seconds, for a connection held open per watcher |
| Read the parcel, its driver and that driver's plan each time | Our pick |

The cost is a page that can be a few seconds old. And its time is only as good as the plan's. Those times are what we expected. What if June falls behind them?

## Step 9: Act when a delay breaks a promise {#running-late}

At the flower shop, June finds a puncture. She taps "12 minutes late". Her shoes were due at Canal Street by 14:30, and now they'd get there at 14:32.

> Think first: June will leave 12 minutes late. What should the system do, and how does it know whether to do anything?

Another small program, the plan watcher, works out every plan's times again each minute, and at each tap. It starts from where the driver really is. For each drop-off, it looks at the **slack**: the minutes between when a stop will be made and when it was promised.

{{figure: june-late@puncture}}

In {{fig:june-late}}, the bouquet and the loaf still have plenty of slack. For them, only the time on the page changes. But the shoes are 2 minutes past their promise.

When slack runs out, the watcher acts. It tries the cheapest change first.

1. It puts the driver's own stops in a better order, which touches nobody else's plan.
2. If that isn't enough, it moves parcels not yet collected to other plans. Both plans change in one transaction.
3. If nothing helps, it tells the shop the new time now, not after the promise has passed.

Here the first one works. June goes to Canal Street before the bakery.

{{figure: june-late@reordered}}

The shoes arrive at 14:28, and every promise holds. Her last stop is now at 14:48 rather than 14:40, so she rides 8 minutes more. Tess's page now says 14:45.

The watcher saves with the same version check as a dispatcher. A new order of stops moves the version on. New times alone don't. If they did, every phone would look out of date each minute, and dispatchers would lose races all day.

It also needs fresh travel times for every ride still ahead. That's {{retime_rate}}, on top of the {{lookups_short}} for new parcels. The routing service gives {{routing_rate}}, so there's room.

The cost is June's: her order changed while she was working.

June told us she was late. What if she can't tell us anything?

## Step 10: Take back what a silent driver hasn't collected {#gone-silent}

At 14:29, just after dropping off the shoes, June's phone dies. The bouquet is in her bag. The loaf is still at the bakery, waiting for her.

> Think first: June's phone has been silent for {{silent_min}}. Which of her two parcels do we give to someone else, and what if she turns up anyway?

June has the bouquet, so nobody else can bring it. She's only coming for the loaf, so another driver could.

Treat a parcel she hasn't collected as held on a **lease**: a hold that ends by itself unless the holder keeps showing they're alive. June's reports keep it going. We time them by our own clock, since a phone's can be wrong. After {{silent_min}} without one, the watcher gives her uncollected parcels to other plans.

{{figure: silent}}

That write checks again that June is still the one coming. Once she collects the loaf, nobody is. At 14:31 it goes to Nia, who is 7 minutes from the bakery.

The bouquet can't move, but it mustn't be forgotten. So at 14:31 the watcher also tells the operations desk, the people who look after drivers. They ring June, and nobody answers. Tess's page keeps June's name, and says when we last heard from her.

The desk doesn't wait for ever. After {{desk_min}} without a word, or sooner if the promise is at risk, it tells Tess. Then it sends a driver to June's last place, in the way step 11 shows.

But June may be fine, and riding to the bakery. Her phone is dead, so we can't tell her to skip it. Taking the loaf back is only safe if the bakery won't hand it to her.

So each driver who's chosen for a parcel gets a code for it, on their phone. A new driver gets a new code, and the old one stops working. The shop's app shows who is coming, and asks for the code. The parcel changes hands only if the code matches.

```sql
-- a code is typed in at the bakery
UPDATE parcels SET has_it = coming, coming = NULL, status = 'collected'
 WHERE id = :loaf AND code = :typed AND status = 'given';
```

{{figure: bakery-door}}

June gets there first, at 14:34, as {{fig:bakery-door}} shows. The bakery's app says Nia, so June doesn't get the loaf, and rides on to Hill Road. A minute later her phone is back, on a spare battery. It takes the new plan, and the desk can stop ringing.

Nia collects at 14:38, and is due at Mill Lane at 14:52. The loaf's promise holds.

The cost is a wasted trip now and then, as June's was. That's cheaper than a parcel nobody comes for.

What about a driver who can't go on, with a parcel in the bag?

## Step 11: Rescue the parcel in the bag {#rescue}

At 14:38, on her way to Hill Road, June falls. She taps "I can't go on". The bouquet is with her, at the side of the road.

> Think first: June can't ride on, and the bouquet is in her bag. How does it still reach Hill Road by 15:00?

Putting it back to waiting at Tess's shop won't do. The next driver would find nothing there.

A parcel waits wherever it is. So the bouquet leaves June's plan, and becomes a parcel to collect again. June's place is its pickup, and its promise is still 15:00.

Its status turns to `stranded`: a driver has it, and can't go on. Dispatchers look for `stranded` parcels as well as `waiting` ones, and price them into the plans near by, as in step 3. If no plan can keep the promise, Tess is told the earliest time.

Nia has just collected the loaf, and is riding from the bakery to Mill Lane. {{fig:handover}} shows her way.

{{figure: handover}}

June and Hill Road are both on it. Nia meets June at 14:42 and drops the bouquet at 14:49. So the bouquet adds 0 minutes of riding. The two extra doors take a few minutes, and the loaf, due at 14:52, has 8 to spare.

The bouquet's row now holds two names. June has it, and Nia is coming. If we wrote that Nia has it at once, our record would be wrong whenever the two never meet.

June does what a shop does. Her app shows who is coming, and asks for the code. The write is the bakery's, except that it looks for `stranded` in place of `given`.

Nia's name moves to "has it", and the status goes back to `collected`. So exactly one driver has the bouquet at every moment.

A record of who had a parcel at every moment, checked each time it changes hands, is a **chain of custody**.

Tess's page said June, 14:45. Until someone is chosen, it says we're finding a driver. Now it says that June has it, Nia is coming, and it arrives at 14:49.

All the while, the operations desk rings June. If her phone is dead, she can't tap or check a code. Then the desk marks the bouquet `stranded` at her last place, and records it when Nia rings to say she has it.

If Nia finds nothing there, the desk tells Tess so.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Everything in it reads or changes a plan. Two flows run through it. The first starts when a shop asks.

{{figure: flow-send}}

The second goes from the shop to the customer's door.

{{figure: flow-deliver}}

Tess's page keeps asking until the parcel is delivered, so messages 4 and 5 repeat along the way.

Everything is kept in one database.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the plan: how a parcel joins it, what may refuse it, and what happens when it goes wrong. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: several parcels at once, the hour, the size of the city |
| 6 | Steps 1 and 2: one database and one dispatcher, then a plan for each driver |
| 12 | Steps 3 to 5: the plan it adds least to, promises kept, a short list of drivers |
| 9 | Steps 6 to 8: two dispatchers, the phone, the tracking page |
| 13 | Steps 9 to 11: a delay, a silent driver, a rescue |

The load fits one database, and saying so with a sum is worth more than a queue nobody needs.

Expect a push on one of these.

- What if no driver can make it within the hour?
- How sure are you of the hour you promised?
- Your own gateway goes down, and every driver looks silent. What then?
- What if Tess cancels as the driver collects?

What each level should show:

{{levels}}

## Recap {#recap}

One idea carries the whole design: a driver's plan, a list of stops with a time on each.

1. Too few drivers: let each carry several parcels, on a plan whose stops can mix.
2. A new parcel joins the plan it adds least to, if every promise there still holds.
3. Too many travel times: try only drivers who pass near.
4. Two dispatchers: save only if the plan hasn't changed.
5. A phone out of reach: compare versions at every report.
6. Tess's page: read the plan, and keep no copy.
7. A delay: act only when a promise would break.
8. A silent driver: take back what they haven't collected, check a code at the door, and have people ring about the rest.
9. A fall: the parcel waits where it is, and joins another plan.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### When no driver fits {#no-fit}

It rains, and every plan near Tess is full. No fit keeps every promise. The dispatcher reads the zones around the first nine, then the ones around those, and then it stops. Past that, the ride to the shop alone eats too much of the hour.

Then it looks for the earliest time that some plan could bring the parcel, with every promise already made still kept. {{fig:no-fit}} shows what Tess sees.

{{figure: no-fit}}

If she says yes, that time becomes the promise, and the parcel is fitted in like any other. We never squeeze it in and let an older parcel slip without a word.

If this happens often, the city needs more drivers. So watch the share of parcels with no fit, zone by zone.

### Better plans, given more time {#better-plans}

Fitting parcels in one at a time is quick, and a little greedy. The first parcel takes the best place, and the next may need it more.

One fix is to wait a few seconds, and decide the parcels of those seconds together. Price each one against its drivers, then pick the pairs with the smallest total. Tess waits a little longer for her quote.

Another is to improve plans after they're saved. A job in the background tries moving an uncollected parcel between two plans that pass near each other. It uses the same version checks. And it acts only to save several minutes, since every change moves stops on someone's phone.

We could also try every order of stops. For a new parcel and a full plan, we try {{tries_per_plan}}. Every order comes to {{all_orders}}. That suits the background job, where a second of thinking is fine.

Fewest minutes isn't always fair, since a driver in a busy street may get every parcel. Add a small cost for drivers who already have a lot, and the work spreads.

### How sure is the hour? {#spare-minutes}

Travel times are guesses. If we promise on the usual ones, about half of all trips are slower than we said.

So sum a slow trip rather than a usual one. Use a **slow percentile**: a time that most trips beat, such as the one 95 trips in 100 come in under. Do the same for the minutes at each door.

{{figure: spare-minutes}}

In {{fig:spare-minutes}}, one plan takes 48 minutes on a usual day. On a slow one it takes 68. So we don't promise the hour on that plan.

Adding the slow time of every ride is too careful, since not every ride goes badly on the same day. So measure whole plans, not single rides.

We keep those spare minutes when we quote. Once a parcel is in a plan, a delay may use them up. The watcher acts only when a promise itself would break.

More spare means more refused fits, so more shops hear "no". Each week, compare what we promised with what happened, by area and hour. That tells us how much spare to keep.

### When every driver goes silent at once {#city-silent}

Our gateway goes down for five minutes. No reports arrive, so after {{silent_min}} every lease in the city looks expired. The watcher would take back every uncollected parcel at once.

It would send drivers to shops where another driver already stands. One silent phone tells us about a driver. A silent city tells us about our own system.

{{figure: city-silent}}

So the watcher counts first. If more than one driver in twenty goes quiet within the same few minutes, it takes nothing back and calls a person. A rule that stops an automatic action when too much goes wrong at once is a **circuit breaker**.

It also stops giving out parcels, since no phone could hear about a new stop. Shops are told we can't take a parcel just now. The desk rings the drivers whose plans changed in the last few minutes. On a normal day the same rule covers one driver: nobody silent for {{silent_min}} gets a new parcel.

Drivers ride on by the plan on the phone, and their taps wait there. A shop's app calls the server, not the gateway, so codes still work at the door. When the gateway is back, everyone gets a fresh {{silent_min}}. Phones reconnect after a random wait of a few seconds, so they don't all arrive together.

The watcher itself runs as a pair. If the one at work stops, the other reads the plans and carries on. If both ever work at once, the version check keeps them from undoing each other.

### When the database stops {#database-stops}

One database holds everything, so it needs a standby: a second copy, ready to take over. A standby taking over from a main copy that has stopped is a **failover**.

A copy that lags a second behind isn't good enough. If the main one dies in that second, June has a stop on her phone for a parcel that the new one still calls waiting. A second driver would be sent.

So every change to a plan or a parcel reaches the standby before we answer. That adds a few milliseconds. Position reports don't need it. If we lose a second of those, the next ones arrive in {{report_s}}.

The old one must also stop writing once it's replaced. A small lock service, which picks one main copy at a time, gives each new one a higher number. The standby refuses changes sent under a lower one.

The switch takes up to a minute. Shops can't send parcels, and their pages show the last answer and how old it is. Drivers ride on by the plan they have. Doors work as they do with no signal, in "At the door".

### When travel times stop {#routing-stops}

The routing service is slow, or down. So the dispatcher waits half a second for an answer, and then does without.

It works out a time from the distance in straight lines and the usual speed at that hour, and keeps more minutes spare. Tess's app says the time is a rough one. If the rough time doesn't fit the hour, she's offered a later one, as when no driver fits.

The watcher keeps the last times it had, and moves them on by each tap. It reorders nothing on a guess. Tess's page says how old its time is. When answers come back, every plan is timed again within a minute.

### At the door {#at-the-door}

*No signal at the shop.* While it has signal, the shop's app keeps the name and code of whoever is coming. Without signal it checks against those, and tells us later. If the loaf has gone to Nia since, June's old code still works there.

The usual write would refuse that late news, because the code has changed. So it has a write of its own: if nobody else has the loaf, June has it, and Nia's stops are removed. What happened wins over what we planned.

If Nia comes first, the app doesn't know her code. The bakery rings the desk, which says who is coming.

*Nobody home.* The driver waits a few minutes and rings. Then the parcel gets a new drop-off: a neighbour the customer names, or back to the shop. It joins the driver's plan like any new stop.

*Proof.* The driver takes a photo at the door. It goes to file storage, and the delivered event keeps its name.

*Tess cancels.* While nobody has the bouquet, that's easy: its stops leave June's plan, in one transaction. Once a driver has it, even a hurt one, cancelling means bringing it back. The hard case is both at once, in {{fig:cancel-race}}.

{{figure: cancel-race}}

Each change is made only if the other hasn't been. Whichever the database takes first wins, and the other side is told so.

### Ten times the city, and more cities {#more-cities}

No plan crosses between two cities, so each gets its own copy of the system. A failure in one stays there.

Inside a city, keep plans together. June's plan crosses five zones. If each zone had its own database, most plans would have to change in several at once.

What gives first when one city grows? Two things, at about the same size. The database fills at {{db_growth}}, and the routing service at {{routing_growth}}.

For the database, move the drivers' last places into memory, in a fast store such as Redis. Losing them costs only the next report. Tess's page can read the place from there, and the plan from a copy that may lag a second.

For the routing service, keep recent travel times between busy streets for a few minutes, and reuse them. Then run more copies of it.

At ten times the size, crowded plans come next. Dozens of dispatchers would fit parcels into the same few plans in the centre, and lose race after race. So give the parcels of each area to one dispatcher at a time. It may still change any plan, and the version check still protects it.
