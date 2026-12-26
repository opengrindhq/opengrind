## The question {#question}

An airline wants a check-in service. From a day before the flight, passengers find their trip, pick or change a seat, get a boarding pass and drop off bags. They use an app, a website or a kiosk at the airport. The airport wants to know who has checked in.

{{figure: question}}

Here's a problem to keep in mind. It's 09:20 on Friday, and Flight 218 is boarding. Lena shows a pass that says seat 14A. Omar's pass says seat 14A too.

Both passes are genuine, as {{fig:two-passes}} shows, and the seat was never given to two people. How can that be, and who sits there? Step 9 answers it.

{{figure: two-passes@passes}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| When does check-in open and close? | It opens 24 hours before departure and closes one hour before. |
| Do passengers already have a seat? | Many do, from when they booked. They can change it for free until check-in closes. |
| Is there a system that sells the tickets already? | Yes, an older booking system. It holds each flight's passengers and seats. It sells almost until departure, so it's busy, and lends us at most {{booking_limit}}. |
| Can the booking system change to help us? | A little. Its team can add a mark on a flight, a list of what changed, and a call to our service. Nobody will rebuild it. |
| Who looks at a boarding pass? | The airport's security line, then our gate. Security isn't ours, and can't see our data. |
| What if the gate's network is down? | Boarding must go on. |
| Who else needs to know who has checked in? | Gate staff, the bag hall and the airport's screens, within a few seconds. |

So no seat goes to two people, whichever channel they use. The airport sees every change within seconds.

Seats that cost extra and passport checks come back in Go deeper. We're not selling tickets, giving refunds, or moving bags around the airport after the drop.

We'll follow one passenger. Lena flies on Flight 218, Friday at 10:00. Her check-in opens on Thursday at 10:00 and closes on Friday at 09:00.

## The numbers that matter {#numbers}

The load here is small, with one exception. Many flights leave at the same minute in the morning. So check-in opens for all of them at the same minute, a day earlier.

We assume sixty such flights, full of people who want a good seat. That makes {{rush_requests}} for the first minutes. One ordinary database takes thousands a second, so that's easy work.

But the seats live in the booking system, and it lends us {{booking_limit}}. That gap decides step 4. Nearly everything else here is decided by who may change a seat, not by size.

{{all-numbers}}

## Step 1: Check in one passenger {#one-list}

A day before her flight, Lena wants to see her trip, pick a seat and get a pass.

> Think first: Lena wants to check in and pick a seat. What's the least we can build?

The booking system already has what we need. It holds the list of each flight's passengers. And it holds a **seat map**: one row for each seat, with the passenger who has it.

{{figure: seat-rows}}

So put one check-in service in front of it. The app, the website and the kiosk all call that service, and none of them keeps seats of its own. If each had its own system, each would have its own idea of which seats are free.

1. The service finds Lena's trip by her booking code and last name.
2. It shows the seat map. She has 22B, from when she booked.
3. She picks 14A, a window seat. The service writes her name on that row, as in {{fig:seat-rows}}.
4. It marks her checked in, and shows a pass with her name, the flight and the seat.

The service keeps nothing between requests, so it can run on a few servers behind a load balancer, a machine that shares requests out. If one server dies, the others carry on.

The seat is Lena's because her row says so, not because her pass does. We'll need that at the gate.

This works for one passenger at a time. But two of them can want the same seat.

## Step 2: Give a seat to one passenger only {#same-seat}

It's Thursday, 10:02. Lena taps 14A on the app. In the same second, Omar taps it on the website.

Both requests read the row, and both find it empty. Both write a name, and both passengers are told yes.

> Think first: Lena and Omar tap 14A in the same second, on different channels. How does only one of them get it?

{{figure: same-tap}}

The fault is the gap between reading and writing. In {{fig:same-tap}}, Omar's request reads the row after Lena's has read it, and before hers has written. Reading once more just before writing makes the gap smaller, but never closes it. A lock in a server's memory won't help either, since the two taps can reach two servers.

So make the reading and the writing one statement. A **conditional update** changes a row only if the row still says what you expect. Here, that's an empty seat.

```sql
-- Lena takes 14A, if it's empty or already hers
UPDATE seats SET passenger = 'Lena'
WHERE flight = '218' AND day = 'Friday' AND seat = '14A'
  AND (passenger IS NULL OR passenger = 'Lena');
```

The first statement locks the row until it's done, so a second one on that row waits. Lena's comes first and changes one row, so the seat is hers. Omar's then finds her name there and changes no row. He's told that 14A has just gone, sees the map again, and takes 15F.

{{figure: one-statement}}

The names are for reading. The real column holds a passenger id, since two passengers can share a name.

Why "or already hers"? Suppose Lena's reply gets lost on the way, and her app sends the tap again. Without those words, she'd hear that her own seat has gone.

| Option | Verdict |
|---|---|
| Check the seat is free, then write the name | Breaks: both requests can check before either writes |
| Give the app, the website and the kiosk their own seats | Works at a cost: app users are refused while kiosk seats sit empty, and two app users still clash |
| Hold the seat for ten minutes, as a ticket shop does | Works at a cost: a hold gives a buyer time to pay, and nothing is paid here |
| Write the name only if the seat is empty, in one statement | Our pick |

It doesn't matter which channel a tap came from. They all end in this one statement, on this one row.

The cost is a small surprise. The map on Omar's screen can be a few seconds old, so a seat shown as free can be refused. He picks again.

One thing is left over. Lena has 14A now, but 22B still has her name on it too.

## Step 3: Change seats without losing one {#swap}

Moving Lena is two changes: free 22B, and take 14A. Done one at a time, either order can go wrong.

> Think first: Lena has 22B and wants 14A. In which order do we free one and take the other?

{{figure: swap-orders@two-orders}}

Free 22B first, and both may go to someone else, so she has no seat. Take 14A first, and the service may die before the second change. Then she has two seats, and one of them flies empty.

So don't pick an order. Put both changes in one **transaction**: a group of changes that the database keeps all together, or not at all.

```sql
BEGIN;

-- free 22B, if it's hers
UPDATE seats SET passenger = NULL
WHERE flight = '218' AND day = 'Friday' AND seat = '22B'
  AND passenger = 'Lena';

-- take 14A, if it's empty or already hers
UPDATE seats SET passenger = 'Lena'
WHERE flight = '218' AND day = 'Friday' AND seat = '14A'
  AND (passenger IS NULL OR passenger = 'Lena');

-- did the second one change a row? COMMIT if so, ROLLBACK if not
```

{{figure: swap-orders@together}}

If 14A has just gone, the second change touches no row. We undo everything, and 22B was hers all along. Nobody else sees 22B as free until the whole change is saved.

Add one more rule to the table: a passenger has at most one seat on a flight. Then the database refuses a second seat even if our code has a mistake.

The cost is a short wait. Both rows stay locked for the few milliseconds of the change, and anyone who wants either seat waits that long.

The seats are safe. But every one of these requests still runs on the booking system, and check-in opens for many flights at once.

## Step 4: Get ready before the rush {#rush}

Sixty flights leave on Friday at 10:00, so check-in opens for all of them on Thursday at 10:00. We also remind every passenger. That brings {{rush_checkins}}, and each one makes a dozen requests.

> Think first: Check-in opens at 10:00 for sixty flights. That's {{rush_requests}} for a booking system that lends us {{booking_limit}}. What can we do?

{{figure: rush-load}}

More check-in servers won't help, since they all ask the same booking system. {{fig:rush-load}} shows the gap.

But we know a day ahead which flights will be busy. So do the slow work before anyone asks, which is called a **prefetch**. A loader, a small background program, asks the booking system for a flight's whole list. It puts that in a database of our own, the check-in database.

{{figure: copy-ahead}}

Copying all sixty at the same minute would be a rush of its own. So the loader spreads them from 08:30 to 09:30, one a minute, as {{fig:copy-ahead}} shows. Flight 218's turn is at 09:00.

Even the last copy has half an hour to try again. If it keeps failing, someone is called, and at 10:00 that flight's passengers see "check-in opens soon".

At 10:00, Lena's reads and writes all go to our database. The booking system's data still changes, though. A trip is cancelled, or a ticket is sold.

So every {{feed_s}}, the loader asks one question for all copied flights together: what has changed since the last time? Asking flight by flight would cost more with every flight that opens.

The loader saves its place in that list of changes. If it dies, another one starts and carries on from there. After a minute with no answer, an alarm calls someone.

Someone may buy a ticket and check in before that next question. We look that one booking up directly.

These lookups count against the same limit, so we cap them. Past the cap, the app says to try again in a few seconds. By then the loader has brought the booking.

| Option | Verdict |
|---|---|
| Cache each trip the first time it's asked for | Breaks: a cache keeps answers ready for the next reader, and each trip has only one reader |
| Let passengers in slowly, through a line | Works at a cost: people wait for a check-in that should take a minute |
| Spread the reminders over an hour | Works at a cost: we do this too, but people who want a window seat come at the opening anyway |
| Copy each flight's list before it opens | Our pick |

A second rush comes on Friday at the kiosks, before the closing. It meets the same database.

The cost is a second copy, a few seconds behind. Worse, two places now hold a seat map for Flight 218, and both can still give out a seat.

## Step 5: Let one system give out the seats {#one-owner}

It's Thursday, noon. Priya buys a ticket for Flight 218. The booking system's own seat map still shows 14A empty, so it gives her 14A. Lena took 14A in our database two hours ago.

> Think first: Priya buys a ticket while check-in is open. The booking system and check-in both have a seat map. Who gives her a seat?

{{figure: two-maps@both}}

Each database can stop a clash between its own rows. Neither can stop this one.

So a flight's seats get a **single writer**: one system that makes every change, while the others ask it. For Flight 218, that's the booking system until Thursday 09:00, and our check-in service after that. We call it the flight's owner.

The loader's copy is the moment of the handover. In one transaction, the booking system marks Flight 218 as handed over and reads out its list. So no seat can slip in between. If the loader dies halfway, it asks again and gets the same seats, because the booking system no longer gives any out.

{{figure: owners@check-in}}

From then on, the booking system still sells the ticket. Then it asks us for the seat. Priya's request meets the same conditional update as everyone's, and she's told that 14A is taken. She picks 9D. A cancelled trip works the same way round: the booking system reports it, and we free the seat.

{{figure: two-maps@asks}}

We keep the owner on the flight's own row, and every seat change starts there:

```sql
-- first, in the transaction of every change to Flight 218
SELECT owner FROM flights
WHERE flight = '218' AND day = 'Friday'
FOR UPDATE;      -- hold this row until the transaction ends
```

So the flight can't get a new owner halfway through a change.

| Option | Verdict |
|---|---|
| Copy seat changes both ways, every few seconds | Breaks: both systems can say yes to 14A between two copies |
| Sell late tickets with no seat until check-in | Works at a cost: only one system gives seats, but late buyers can't choose as they buy |
| Hand the flight over, and have the booking system ask us | Our pick |

The cost is that a sale now leans on our service. It waits at most {{seat_wait_s}} for our answer. If none comes, the ticket is sold without a seat, and Priya picks one later.

Our yes may only have been late. Then the seat is already hers, and asking for it again does no harm.

Lena has 14A, and only one system can say so. Now she needs something to show at the airport.

## Step 6: Issue a pass nobody can fake {#pass}

A pass is a picture with a name, a flight and a seat, and anyone can edit a picture. The airport's security line has to spot that. It can't ask our database.

> Think first: The security line can't see our data. How can it tell a real pass from an edited one?

Start with the facts, written into the pass's barcode: passenger, flight, date and seat. Add a change number. Flight 218 counts its changes from 1 up, and Lena's pass says that number 212 gave her this seat. So of any two passes, we can tell which is newer.

Then add a **digital signature**. It's a short code worked out from those facts with a private key, a secret number that only our service holds.

Every scanner gets the matching public key. With it, a scanner can check that the facts and the signature fit. It can't make a new signature.

{{figure: pass-parts}}

In {{fig:pass-parts}}, someone changes 14A to 1A on their copy. The signature was made for 14A, so the two no longer fit, and the scanner refuses. The check needs no network and no list. Security can do it alone.

| Option | Verdict |
|---|---|
| A random code, looked up on each scan | Works at a cost: it can't be guessed, but every scan needs our database, and security can't ask it |
| A code made with one secret that every scanner shares | Works at a cost: it needs no network, but one stolen scanner can make passes |
| Sign with a private key, check with a public one | Our pick |

If our private key ever leaks, we make a new pair, send scanners the new public key, and issue the passes again.

A signature has a limit, and it matters here. It proves that we issued this pass. It doesn't prove the pass is still right, or that the person holding it is Lena. A copied picture passes the check too.

So a pass can be genuine and out of date. First, Lena has a bag.

## Step 7: Tag a bag once {#bag}

It's Friday, 08:05. Lena puts her bag on the drop machine. The service saves a bag and sends back a tag number, but the reply is lost.

The machine asks again, and now the list says two bags. At departure, the crew looks for one that doesn't exist.

> Think first: The drop machine never got its answer, so it asks again. How do we avoid tagging one bag twice?

{{figure: two-tags}}

The machine can't just stay quiet, since the first request may be the one that got lost. And we can't answer "Lena already has a bag, here's its tag". She may be dropping a second one.

So the service must tell a repeat from a new bag. Before it asks, the machine makes up an id for this drop, and sends the same id every time it asks. That's an **idempotency key**: a name for the request, so a repeat is recognised.

{{figure: one-id}}

1. The machine sends the bag with the id `drop-c4`.
2. The service saves the bag with that id and its tag number. The bags table allows each id once.
3. The reply is lost.
4. The machine sends `drop-c4` again.
5. The database already has that id, so nothing is saved.
6. The service sends the same tag number back. Only now does the machine print, so every tag on the belt is one we know.

The cost is that the machine must keep the id until the drop is finished, even through a restart. If it loses the id, an agent looks up Lena's bags and removes the extra one.

The bag is on the belt. But the bag hall, the gate and the airport's screens have heard nothing about it.

## Step 8: Tell the airport who has checked in {#airport}

The obvious way is to save the bag, then call each of them. But the service can die between the two, and then the bag hall never hears about Lena's bag.

> Think first: The bag hall, the gate and the screens all want each change. The service can die right after it saves. How do they still hear about it?

{{figure: tell}}

Telling them first is no better. If the save then fails, they expect a bag that isn't on our list.

So save the news together with the change. The transaction that saves Lena's bag also adds a row to an **outbox**: a table of messages still to be sent. Either both are saved or neither is.

A small program, the sender, looks in the outbox every second. It puts each new row on a log, such as Kafka: a list of messages that only grows, which each reader works through at its own pace. If the sender dies, another one starts and carries on from the rows still unsent.

{{figure: tell-saved}}

Each row says how things stand now: "Lena, seat 3C, bag BA-7315". It also carries the flight's next change number, the same number we print on passes. We keep the last number on the flight's row, which every change already holds. So the numbers have no gaps, and they're in the order the changes were saved.

{{figure: flight-log@changes}}

The handover writes rows too, as {{fig:flight-log}} shows. They're the flight's first numbers: the plane's seats, then every passenger as copied. So a reader who starts at number 1 knows everyone, even a passenger who never changes anything.

The sender can send a row twice, if it dies before ticking it off. So each reader keeps the highest number it has seen for each passenger, and skips anything older. A message like "one more checked in" would count someone twice. The screens count passengers, not messages.

The booking system reads the log as well, so its own pages now show Lena's real seat. It still never gives one out.

| Option | Verdict |
|---|---|
| Call each system after saving | Breaks: a crash in between loses the news, and one slow system keeps Lena waiting |
| Let each system read our database every few seconds | Works at a cost: simple, but every new reader adds load and depends on how our tables look |
| Save the news with the change, and send it from there | Our pick |

There are two costs. The airport is a second or two behind. And a flight's changes are saved one after another, since each holds the flight's row. That's fine: even in its own rush, one flight gets a check-in only every {{flight_gap_s}}, and a change takes milliseconds.

Everyone knows where Lena sits now, except the pass on her phone.

## Step 9: Believe the list, not the pass {#trust-list}

Here's the problem from the start. At 07:40, Lena moved from 14A to 3C at a kiosk. At 07:45, Omar took 14A.

At 09:20 she opens the pass she saved on Thursday, and he shows his new one. Both say 14A, and both signatures are good.

> Think first: Two genuine passes say 14A. How does the gate know who sits there?

{{figure: two-passes@list}}

The seat map was right all along: Lena has 3C, and Omar has 14A. The pass on her phone is a copy from Thursday. We can refresh the app, but we can't call back a screenshot or a sheet of paper.

So the gate uses the pass only to learn who is standing there. The check-in service then looks that passenger up on the flight's list. That list is the **source of truth**: the one copy we believe when two copies disagree.

Lena's scan shows "3C", and the gate prints her a slip with the new seat. The same step marks the passenger boarded, but only if they weren't yet. That's the conditional update again. If someone copied Omar's pass, the second person to scan it gets a red light, and staff check both against an ID.

Every scan also carries its own id, as the bag drop did. So one scan sent twice stays green.

| Option | Verdict |
|---|---|
| Seat people by what the pass says | Breaks: Lena sits in 14A, and Omar is turned away from his own seat |
| Refuse any pass that's out of date | Works at a cost: Lena has a seat, and is sent back to a desk 40 minutes before departure |
| Read the passenger from the pass, and the seat from the list | Our pick |

The cost is that the gate needs the list for every passenger, so it needs its link to our service. And that link can drop in the middle of boarding.

## Step 10: Board with the link down {#gate-offline}

At 09:25, a few minutes into boarding, the gate's link drops. The doors close at 09:45, so a passenger must pass every {{board_gap_s}}. Nobody knows when the link will be back. Each minute of waiting puts {{queue_a_minute}} behind.

> Think first: The gate's link drops at 09:25, just as boarding gets going. What must the gate already have?

The gate needs the list, not only the signatures. So keep a **local replica**: a full copy of the list, on the gate's own computer. It has read Flight 218's rows from the log since number 1. But a copy can go out of date while others change the list.

The answer is a second handover. On Friday at 09:00 check-in closes, and the gate becomes the flight's owner. From then on, only the gate may change it.

{{figure: owners@gate}}

The closing is a numbered change like any other. It takes the flight's row first, so it waits for a change that's halfway through, and then it gets the last number.

{{figure: flight-log@closing}}

In {{fig:flight-log}}, that's 431. Once the gate's computer has 431 and every number before it, its list is complete. The copy at the gate is now the one to believe.

{{figure: gate-copy}}

So the link can drop, and boarding goes on:

1. Both scanners ask the gate's computer, over the gate's own network. Two scanners with a copy each would let one pass board twice.
2. It checks the signature with our public key, finds the passenger, and marks them boarded only if they weren't yet.
3. It saves that on its disk, and on a spare computer beside it. Then the light turns green.
4. It can give an empty seat to someone, since nobody else can give out the same one.
5. When the link is back, it sends its changes to the check-in service. Until then, the airport's screens show the last count they had.

The booking system still sells tickets, though, and trips are still cancelled. Check-in can't put these on the list any more. So it saves each one, and sends it to the gate as a request.

The gate's computer makes the change. A buyer gets an empty seat, if one is left. A cancelled passenger's pass now turns the light red. If they've already boarded, the gate says no, and the trip stands.

While the link is down, the requests wait. The buyer gets a ticket with no seat, and reads "go to the gate, staff will seat you". The airline's desk sees them waiting and phones the gate, and staff add the buyer or block the cancelled passenger by hand. Each request names its booking, so when it does arrive, the gate sees it's already done.

| Option | Verdict |
|---|---|
| Check only the signature until the link is back | Breaks: Lena's old pass says 14A, and a copied pass boards twice |
| A second network link at the gate | Works at a cost: worth having too, but it doesn't help when our service is what's down |
| A full copy at the gate, which only the gate may change | Our pick |

The gate's computer can die too. Then staff switch the scanners to the spare by hand, so the two never decide at the same time. If both die, staff tick names on the paper list, printed at the 09:00 closing.

The cost is that after 09:00, everyone goes through the gate. A passenger who comes late, or a manager who wants a seat, asks there. If the flight is delayed before the closing, the closing just moves.

And only boarding works like this. If a kiosk loses its link at 08:00, it says so, and sends people to the app or a desk. It can't promise a seat without asking the owner.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a normal check-in. Priya was given 9D when she bought her ticket.

{{figure: flow-checkin}}

The second is the closing, then a scan.

{{figure: flow-board}}

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Get through the seat clash quickly. What's special to check-in comes after it. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the opening and closing, the booking system, who checks the pass, a gate with no network |
| 8 | Steps 1 to 3: one service, one statement for a seat, one transaction for a swap |
| 12 | Steps 4 and 5: the rush, the copy, and one owner at a time |
| 8 | Steps 6 and 7: the signed pass, and the bag |
| 12 | Steps 8 to 10: telling the airport, the old pass, and boarding with the link down |

One sum is enough: what the opening needs, against what the booking system lends.

Expect a push on one of these. Each is answered under Go deeper.

- What if the gate's link drops before check-in closes?
- A bag is on the plane and its owner never boards. What now?
- The plane is swapped for a smaller one. What happens to the seats?
- There are more passengers than seats. Who gets one?
- The check-in database dies during the rush. What's lost?

What each level should show:

{{levels}}

## Recap {#recap}

Each part came from a place where Lena got stuck.

1. One service and one seat map, for every channel.
2. Two taps on one seat: one statement that writes only if the seat is empty.
3. A seat change: both rows in one transaction.
4. The rush: copy each flight's list before it opens.
5. Two seat maps: one owner at a time, with a handover.
6. A pass anyone could edit: sign it, and let security check it alone.
7. A bag sent twice: one id for each drop.
8. An airport that must hear everything: news saved with the change, and numbered.
9. An old pass: believe the list.
10. A gate with no link: a full copy, which only the gate may change.

Two ideas did most of the work. Change a row only if it still says what you think. And let one owner change a thing at a time.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The link drops before check-in closes {#late-link}

Step 10 needs the closing to reach the gate. Suppose the link drops at 08:40 instead. Check-in is still open on every phone, and seats keep changing until 09:00. The gate's list stops at change 425, and the closing never comes.

The gate knows that its list is good up to 425, and may be missing later changes. So it can still board people, with a more careful rule. For each passenger, compare the change number on the pass with the one on the list, and believe the newer.

{{figure: newer-wins}}

Theo moved from 20C to 12D at 08:50, after the link had dropped. His pass says change 428, and his row at the gate is much older. The pass is newer, so he sits in 12D.

Lena's pass says 212. Her row says 402, from her bag drop, so the list is newer, and she sits in 3C.

This rule can still be wrong. Theo might have moved twice and shown the first of his new passes. Then someone else may hold a pass for the same seat. The gate marks each seat as people board, so the second person is stopped, and staff sort it out by phone.

Two more limits apply. The gate gives out no empty seat without a phone call, because it may have been taken in a change the gate missed. And a trip cancelled in those last minutes still looks good. That's why staff should know, before boarding starts, that the closing never came.

### A bag whose owner never boards {#absent-owner}

A bag must not fly without its passenger. The check happens at the gate, just before the doors close.

Each passenger's row on the gate's list has the tag numbers of their bags, and the gate has marked who boarded. So at 09:45 it lists the bags of everyone who hasn't boarded. The people loading the plane take those bags off, and the doors close.

If the closing arrived, this works with the link down too. No bag is missing, and none can be added without the gate. Staff read the tag numbers out over the radio.

If the link dropped before the closing, a bag dropped after that isn't on the gate's list. The bag hall has it, though. So staff give the bag hall the names of the people who haven't boarded, by phone or radio, and it looks up their bags.

What if Lena checks in, drops a bag, and cancels her trip at 08:30? The cancellation reaches us with the loader's next question. Her seat is freed, and the bag hall reads on the log that her bag must not be loaded.

### The plane is swapped for a smaller one {#plane-change}

At 06:00 on Friday, Flight 218 gets a smaller plane. Some rows don't exist any more, and people are sitting in them on our list.

{{figure: reseat}}

One job does the move. It takes the flight's row and marks seat changes as paused, so taps get "seats are changing, try again in a minute".

Then it goes through the passengers. Anyone whose seat still exists keeps it. The others get an empty seat of the same kind, a window for a window where it can. Families stay together first. Then it opens seat changes again.

The job may die halfway. So it writes each passenger's new seat as a normal numbered change, and notes the time beside the pause. If that time is over a minute old, a program that watches for this starts the job again. It carries on from whoever has no seat on the new map.

Many saved passes are now wrong, and that does no harm, since the gate reads the seat from the list. We still tell each passenger who moved, and their app fetches a new pass.

If not everyone fits, some passengers have no seat. That's the next problem.

### More passengers than seats {#more-passengers}

Airlines often sell a few more tickets than there are seats, because some people don't come. So check-in must work for someone who has no seat.

Being checked in is a mark on the passenger's row, not on a seat's. When the map is full, Mei still checks in. Her pass says "seat at gate". Her row goes on a waiting list, in an order the airline chooses, such as fare first and then time of check-in.

At 09:00 the gate becomes the owner, and it knows two things: who hasn't checked in, and which seats are empty. It gives those seats to the waiting list in order. Later, shortly before the doors close, it does the same with the seats of people who checked in and never came. Each one is the usual conditional update, on the gate's own list.

If there are still too many people, staff ask for volunteers to take a later flight.

### Families, and seats that cost extra {#groups-and-paid}

A family of four wants to move together, or not at all. That's step 3 with more rows: undo everything if one seat is gone.

Two families could block each other here, one moving from row 12 to row 14 and the other from 14 to 12. Each would wait for the other. But since step 5, every change takes the flight's row first. So the second family waits a few milliseconds.

A seat with extra legroom costs money, and paying takes a minute or two. So here a hold makes sense.

The seat's row gets two more columns: held by Lena, and until when, ten minutes away. Her name doesn't go in the passenger column yet. She still has her old seat, and step 3 allows her only one.

Every take now also checks that nobody else holds the seat, by the database's clock. When the payment is confirmed, one transaction frees her old seat and makes the held one hers.

If the payment comes in after the hold ran out and the seat is gone, she gets her money back and keeps her old seat. A hold also never lasts past the closing.

### When a passport check is slow {#slow-check}

On some flights, a border agency must say yes before a passenger flies. Its answer can take a second or several minutes, and its system is sometimes down.

Don't keep the seat waiting for it: Lena's seat and her check-in are saved at once. Her pass isn't issued yet, and her row says "waiting for the border check". The app waits up to {{border_wait_s}}, then says: "Your seat is safe. Your pass will come when the check is done."

The question to the agency goes through the outbox, so a crash doesn't lose it. A worker sends it, and tries again more and more slowly. The answer is one more numbered change. If it's yes, the pass is signed and sent to her phone.

If it's no, or there's still no answer some hours before the flight, Lena is asked to see a desk. She has no pass, so she can't reach the gate by accident.

### When the check-in database dies {#database-dies}

Every seat goes through one database, so its death stops every change. What must not happen is losing one we already said yes to.

So keep a **standby**, a second database that saves each change before we answer yes. If the main one dies, the standby takes over.

Run two of these, and wait for either one, so losing a standby doesn't stop the work. The one with the newest change takes over. The old main database is shut out before the switch, so two never take changes at once.

{{figure: standby}}

During the switch, a tap gets "try again". A ticket is sold without a seat. A gate that already has its closing notices nothing. The log's readers are a little late, and then catch up from the outbox.

{{fig:standby}} shows the awkward case: Lena's change was saved, and the reply was lost. Her app sends "22B to 14A" again.

22B isn't hers any more, so nothing is freed. 14A is already hers, so the answer is yes. The repeat did no harm.

What if the repeat arrives much later, when she has moved to 3C? Then 14A may be empty, and the change would give her a second seat. The rule from step 3 refuses it: one seat for each passenger.

On a storm day, many flights are moved, and everyone opens the app. Even {{storm_times}} the usual rush is {{storm_requests}}, which one good database still takes. And because each open flight's list is already ours, almost none of that crowd reaches the booking system.
