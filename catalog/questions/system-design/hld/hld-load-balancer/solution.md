## The question {#question}

Fenwick is an online shop. Mina shops there in the evening: she browses lamps, puts one in her cart and checks out. Her browser talks to one address, and behind it are Fenwick's web servers. Design the load balancer that sits between them.

{{figure: question}}

The servers have names: Ash, Birch, Cedar, Elm, and later Fir, which joins during a sale. We follow Mina's requests through every step.

Here's one problem to keep in mind. After a bad release, Elm answers every request with an error within a millisecond. Its status page still works, so it looks alive to anyone who asks.

Once the balancer sends each request to a less busy server, does Elm get more traffic than the others, or less? Step 6 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much traffic, and how fast does it change? | {{peak_rps}} at the daily peak, {{quiet_rps}} in quiet hours. A sale can take it from quiet to peak in {{ramp_min}}. |
| What does one web server take? | About {{server_rps}} before it slows down. A request takes {{resp_ms}} on average, but exports and uploads take seconds. |
| Do servers keep sessions in their own memory? | Most routes keep them in a shared store. A few older ones, like the cart, keep them in the server's memory. The shop gives each visitor a session id, a code for their visit, on the first page they open. |
| When a server dies, which requests may we send again? | Anything that can't change data twice, like reading a page. Never an order or a payment that may have reached a server. |
| Where does it run? | One region, in {{zones}}. Losing a whole zone at the peak must not take the site down. |
| Which requests matter most? | Sign-in and checkout, about {{critical_share}} of requests. Exports can wait, or fail and be tried again. |
| How long does a new server take to start? | About {{boot_min}} from being asked for to passing its checks. We deploy several times a day, and each deploy replaces every server. |

A region is one area of a cloud provider. A zone is one building in it, with its own power and network.

So we're building the machines between Mina and the servers. They give users one address, spread requests, and stop sending to a server that crashes, hangs or fails. They let servers join and leave mid-traffic, keep a cart on one server, and cope with more traffic than the servers answer.

We're not building several regions, which come back in Go deeper, or a defense against attacks.

## The numbers that matter {#numbers}

Two numbers size everything after. One web server answers {{server_rps}}. Losing a zone must not take the site down, so the two zones left must carry the peak, the busiest time of day, alone. That makes {{servers}} at the peak.

Quiet hours need {{servers_quiet}}, sized the same way. A sale grows the fleet from one to the other, and that growth decides how sessions survive and how long a surge outruns the servers.

## Step 1: Give users one address {#one-balancer}

Users see one address, and their requests must reach many web servers. Start with the least that does it.

> Think first: Users must see one address, but there are many servers. What's the least we can build?

Put one machine in front. A load balancer is a machine that takes each request and passes it to one web server. Users only ever see its address. It keeps the servers' addresses in a file, the server list.

For each request, it takes the next server in turn: Ash, Birch, Cedar, Elm, then Ash again. That's **round robin**: each request goes to the next server on the list.

Mina opens a lamp page. The balancer passes it to Birch, whose turn it is, and Birch's answer comes back the same way. Mina sees one shop, whichever server answered.

Why not hand browsers the list of servers? A name can list several addresses, but browsers keep the answer for minutes. So a dead server stays in users' lists long after it's gone.

The catch is that every request goes through one machine. One balancer machine handles {{lb_node_rps}}, with the encryption every shop page uses. That's far short of the peak. And when it dies, the whole site is gone.

## Step 2: Carry the peak on many balancer machines {#many-nodes}

So one machine is both too small and a single point of failure: one part whose loss stops everything.

> Think first: One balancer machine handles {{lb_node_rps}}, and the peak is {{peak_rps}}. What do users connect to?

Two parts of the network matter here. The name lookup turns Fenwick's name into an address, and its answers are kept for minutes. Edge routers are the network's front door, the first machines a user's data reaches.

| Option | Verdict |
|---|---|
| A bigger balancer machine | Breaks: none carries the peak with encryption, and it's still one machine |
| Two machines, one standing by to take over | Breaks: the one working still carries the whole peak alone |
| Several addresses in the name lookup, one per machine | Breaks: answers are kept for minutes, so users keep connecting to a dead machine |
| Edge routers spreading connections over many alike machines | Our pick |

So run {{lb_nodes}}, spread over the zones: enough for the peak with a zone lost. Each is called a node, one of many alike machines doing one job.

Every node announces the one address to the edge routers. A router hands each new connection to a node by a hash of the connection's addresses and ports. A hash turns any value into a number that looks random, and the same value always gives the same number. So all of one connection reaches the same node.

{{figure: edge}}

That's **layer 4 balancing**: spreading connections by their addresses and ports, without reading the requests inside. The nodes do read them: they work at layer 7, the request itself.

A node ends the encryption, which means it decrypts each request. Then it reads the path and the cookies, small values the browser sends back each time. Later steps need both.

A node that dies stops announcing the address, and the routers drop it within seconds. Their hash keeps the rest in place, so only that node's connections move. Mina's browser sees a failed load, connects again, and lands on another node.

If a node hangs instead, a small watcher on its machine withdraws the address for it. A deploy of nodes does the same: each node withdraws the address, lets its connections finish, and is replaced.

The cost: a user mid-page on a dying node sees an error or a slow load. And each node keeps its own copy of the server list, and each still takes turns.

## Step 3: Send each request to a less busy server {#pick-by-load}

Taking turns assumes requests are alike, and Fenwick's aren't. A page load takes {{resp_ms}} on average, and an export takes seconds.

> Think first: Birch is busy with slow exports, and its turn comes up. Where should the request go, and how does a node decide?

Take one node, Node A. Its requests in flight are those it sent and hasn't had answered: Ash 2, Birch 12, Cedar 3. Most of Birch's are slow exports, yet taking turns still sends Birch every third request.

{{figure: next-request@turns}}

So measure how busy each server is by its count in flight. That count is the rate times how long each request takes.

{{figure: in-flight}}

At the peak, the fleet has {{inflight}}: {{peak_rps}}, each taking {{resp_ms}}.

Spread over {{servers}}, that's about {{inflight_per_server}} on each, and a slow server's count climbs. A stream, a connection held open for updates, is counted apart while idle, so quiet streams don't count as load.

| Option | Verdict |
|---|---|
| Take turns | Breaks: Birch gets its turn however far behind it is |
| One shared count per server that every node updates | Breaks: a network round trip and two writes on every one of {{peak_rps}} |
| Each node scans every server for the fewest in flight | Works at a cost: a scan of {{servers}} per request, and a new or fast-failing server is every node's emptiest at once |
| The fewer in flight of two random servers | Our pick |

Each node counts only its own requests to each server: about {{inflight_per_lb}} at the peak. That small slice is a fair sample, since a slow server is slow for every node. No node needs to ask another.

For each request, a node draws two servers at random and sends to the one with fewer in flight. That's the **power of two choices**: pick two servers at random, and send to the less busy one.

{{figure: next-request@two-picks}}

Birch loses every pair it is in: Ash beats Birch, Cedar beats Birch, and Ash beats Cedar. The random draw keeps nodes from all rushing one server, and two counts are cheap to compare.

The nodes' counts disagree a little, which is harmless. But counting can't help with a server that stops answering. Its requests just sit.

## Step 4: Stop sending to a server that hangs {#probes}

Picking by load steers around a slow server, but not a silent one. Cedar hangs: it takes connections and never answers. Its count climbs, so it stops winning pairs, yet the requests already on it wait.

> Think first: Cedar takes connections but never answers. How does a node find out, and how fast?

A server goes wrong in one of three ways, as {{fig:three-servers}} shows. Ash crashes. Cedar hangs. Elm fails every request at once, the problem from the start, which waits for step 6.

{{figure: three-servers@rows}}

A crashed program is easy. Ash refuses new connections, and that tells the node at once. A hang sends nothing, so the node has to ask. A machine that loses power goes silent too, and is caught the same way as a hang.

Each node sends each server a **health check** every {{probe_s}}. It's a small request to the server's readiness page, a page that answers only when the server can take work. It must answer within {{check_timeout_s}}.

Two misses in a row, checks that fail or get no answer in time, take a server out of that node's choice. Why two? One miss could be a lost message on a healthy server. So a hung Cedar is out within {{detect_s}}: two more checks after its last good one, and the wait on the second.

{{figure: cedar-silent}}

Several passes in a row put a server back. The readiness page checks the server itself, never the shop's database. Otherwise one slow moment there would fail every server's check at once, and the site would go dark.

Checks can still fail together, from a bad network link or a broken check. So if more than half the servers fail a node's checks at once, the node stops trusting them and sends to all.

Checks are cheap: from every node together, {{probe_share}} of a server's real traffic at the peak. But a hang takes up to {{detect_s}} to catch, and the requests stuck on Cedar wait out their timeout.

## Step 5: Send a request again only when it's safe {#safe-retries}

When Cedar hung, it held one of Mina's page loads and her order. Both waited until their timeout, then failed.

> Think first: Cedar timed out holding a page load and an order. Which may a node send to another server?

First, the timeout: the longest a node waits for an answer. Each route, a kind of request picked out by its path, gets its own. A page gets {{timeout_s}}, and an export or an upload gets {{long_timeout_s}}. One short timeout for everything would cut every export.

May the node send each failed request again? Only if running it twice does no harm. A request like that is **idempotent**: safe to run twice, because the second run changes nothing.

{{figure: cedar-order}}

A refused connection is always safe to send elsewhere, since nothing reached the server. A page read is safe too: reading twice changes nothing. So the node resends Mina's page load once, to another server, as it does any page read that gets a server error. She sees a slow page, not an error.

Her order is different. It may have reached Cedar, and Cedar may have saved it, or may still be working on it. A node never resends it.

So each order carries an id, made before Mina pays. The server saves the order under that id first, then sends the same id with the payment. The payment provider charges each id once.

When Cedar times out, Mina sees "checking your order", and her page asks again with the same id. If Cedar saved the order, the repeat finds it; if not, the repeat saves it. Either way the provider sees one id, so she pays once, even if Cedar wakes up and finishes.

Resends add load at the worst time, when servers are already failing. So each node resends at most {{retry_share}} of its requests, and past that a failure goes straight back to the user.

The price: Mina waits up to {{timeout_s}} before she hears about her order.

## Step 6: Catch a server that fails fast {#real-errors}

Checks catch a silent server, and resends hide what it held. Now the problem from the start: after a bad release, Elm answers every request with an error within a millisecond. Its readiness page still works, so its health check passes.

> Think first: Elm answers every request with an error within a millisecond, and its health check passes. Does it get more traffic or less, and how do we stop it?

It gets more. Elm's errors come back so fast that its count in flight is nearly always zero. So it wins every pair it is drawn into.

Count it out. Each request draws two of the {{servers}}, so a server is drawn into about two pairs for each request that's its fair share. A usual server wins about half of those, which gives it its share. Elm wins all of them, so it gets about twice its share, as {{fig:elm-errors}} shows.

{{figure: elm-errors@fast}}

Each of them reaches a user as an error, and health checks can't see it. So watch real answers too. Each node counts each server's errors in a row: server errors and timeouts, never a request the user got wrong. After {{eject_errors}}, the node takes the server out.

That's **outlier detection**: taking out a server whose real requests fail while its health checks pass.

Elm draws twice its share, spread over {{lb_nodes}}. So each node sees {{eject_errors}} from Elm within {{eject_ms}}, and Elm is out on every node in about that time.

{{figure: elm-errors@out}}

A node takes Elm out for a while, then tries it again, doubling the time each time Elm fails again. The choice is each node's own, and never for good.

One guard: a node never takes out more than a tenth of the servers this way. If many fail at once, the fault is everywhere, and emptying the fleet would only make it worse.

What it costs: a few requests on each node fail before Elm is out, and their page reads are resent. A server failing one request in twenty almost never makes {{eject_errors}} in a row; on one node that takes hours. Go deeper catches it, and a bad deploy that fails every server alike.

## Step 7: Add a server while traffic flows {#join-slowly}

Elm went wrong by accident. Servers also come and go on purpose, all day: in a sale the fleet grows from {{servers_quiet}} to {{servers}}, and every deploy replaces every server. A file on each node is out of date within the hour.

> Think first: Fir has just started, with nothing in flight and cold caches. What happens if every node uses it at once?

First, where the list lives. A registry is a small service, copied on a few machines, that holds the server list with a version number. The autoscaler, the job that starts and stops servers to match traffic, changes it, and so do deploys.

The nodes are listed there too, so each knows how many nodes are live. Each node copies the list into memory and watches for new versions. If the registry is down, a node keeps routing on its last copy. Asking it on every request would add a network call each time, and its outage would stop all routing.

Now Fir. It joins the list as warming: every node checks it, but none sends it work. Once several checks pass, the autoscaler marks it ready.

Ready isn't up to speed. Fir's caches, the data a server keeps in memory to answer fast, are cold. And with nothing in flight, Fir wins every pair it is drawn into until its count matches the others: a burst of requests on cold caches.

So give each server a weight: how often a node draws it into a pair. Fir's weight grows from little to full over {{ramp_up_s}}. That's **slow start**: a new server's share grows from little to full over a set time.

{{figure: fir-joins}}

Here the weight acts on the draw: Fir still wins the pairs it's in, but it's in few at first. Weighting the comparison works too, if a node compares in flight plus one, divided by weight. Without the plus one, zero always wins.

The cost: Fir carries its full share only {{ramp_up_s}} after it's ready. Joining is safe now; leaving is next.

## Step 8: Remove a server without cutting its work {#drain}

A deploy replaces Ash. Right now Ash holds about {{inflight_per_server}}: page loads, an upload, and Mina's order-tracking stream.

> Think first: A deploy must stop Ash while it holds page loads, an upload and a stream. What happens first?

Stopping Ash at once cuts everything in flight on it, and a node still on the old list keeps sending it requests that fail. Waiting until Ash is idle fails too, since a stream never ends by itself.

So Ash leaves in two steps. First, new work stops. A new version of the list marks Ash draining, on its way out, and every node that reads it stops sending Ash new work.

Ash also fails its own readiness check, so a node still on the old list stops too, within {{detect_s}}. Until then, Ash keeps answering what it gets.

Second, the work in flight finishes, up to a deadline of {{drain_s}}. Page loads end in milliseconds. The stream is told to reconnect, and lands on another server. Then Ash stops.

That's **connection draining**: a leaving server finishes its work while it gets no new work.

{{figure: ash-leaves}}

The price: a deploy takes longer, by up to {{drain_s}} for each batch of servers it replaces. An export still running at the deadline is cut, and its user starts it again.

## Step 9: Send a cart's requests to one server {#agree-on-server}

Ash's work could finish anywhere. A cart can't: Mina's cart lives in one server's memory, so every cart request of hers must reach that server. The nodes read each request's path, so they know a cart request when they see one.

Mina adds a lamp to her cart, then a bulb, before the first answer comes back. The two requests travel over two connections. One reaches Node A, and one Node B. Node A's list already has Fir; Node B's doesn't yet.

> Think first: Two nodes whose lists differ by one server both get one of Mina's cart requests. How do they pick the same server?

Both nodes can see Mina's session id. A session is one visitor's stretch of use, and the shop gave Mina its id in a cookie on her first page. So both can hash it to choose a server.

The obvious way divides the hash by the number of servers and keeps the remainder, what's left over. Node A divides by five, and Node B by four, so they disagree. {{fig:list-change}} shows six sessions: five of the six land somewhere different.

{{figure: list-change@remainder}}

| Option | Verdict |
|---|---|
| Hash the user's network address | Breaks: a whole office shares one address and lands on one server |
| The session id's hash, by remainder | Breaks: lists that differ by one server disagree on {{remainder_moved}} of sessions |
| A cookie naming the server | Breaks on its own: Mina's first two add-to-cart requests carry none, and reach two nodes at once |
| A circle of hash values | Our pick |

Why not name her server on her first page? It may be gone by the time she adds a lamp, and some clients send no cookies back. So the nodes need a shared rule for a session with no usable cookie. In the next step a cookie does most of the work, and this rule is its fallback.

Put servers and sessions on one circle of hash values. Each server owns {{points_per_server}}, spots on the circle at places its name's hashes pick. A session belongs to the first server point after its own hash, going clockwise.

That's **consistent hashing**: servers and keys on one circle of hashes, so a change of servers moves few keys.

{{figure: hash-circle}}

When Fir joins, it takes only the sessions just before its points. Here only Omar moves, and Mina stays on Birch in both nodes' lists.

{{figure: list-change@circle}}

With {{servers}}, one more server moves only {{circle_moved}} of sessions. Many points per server keep the shares even; with one point each, a server could own a long arc of the circle.

Only ready servers of the registry's list go on the circle: not warming Fir, not a draining server. A server this node's own checks have taken out is skipped, and the node walks on to the next point. Each node keeps the circle in memory, {{circle_points}}, and rebuilds it when the list changes.

The cost: for {{circle_moved}} of sessions, two nodes on different lists still disagree for a few seconds, until both have the new list.

## Step 10: Keep a cart's server as the fleet grows {#keep-server}

The circle keeps two nodes agreeing, but not Mina's server as the fleet grows. A sale doesn't add one server; it adds hundreds, from {{servers_quiet}} to {{servers}}. Together the new servers own {{moved_share}} of the circle.

> Think first: In a surge the fleet grows from {{servers_quiet}} to {{servers}}. How does Mina's cart stay on Birch?

That share of carts would land on a server that doesn't have them, as {{fig:fleet-grows}} shows.

{{figure: fleet-grows@grows}}

So once a session has a server, remember it. The node that places Mina's first cart request sets a cookie naming Birch. It names Birch rather than an address, since addresses get reused. And it's signed, marked with a secret only the nodes hold, so a user can't edit it.

Only cart and checkout requests follow the cookie; page loads and exports ignore it and are still picked by load. A cart request with the cookie goes to Birch, while Birch is ready in the list and this node's checks and error counts haven't taken it out. Otherwise the circle places it, and the node writes a new cookie.

That's a **sticky session**: a session's requests go to one server.

{{figure: mina-returns}}

Now the fleet can grow without moving a single cart.

{{figure: fleet-grows@cookie}}

The trade: a cookie can't help when a server leaves. A draining server isn't ready, so its carts move as soon as draining starts. When Birch leaves, its {{sessions_per_server}} lose their carts, and Mina sees an empty cart.

Every deploy replaces every server, so every cart is lost several times a day, and again when the fleet shrinks at night. The balancer can't fix that; moving the cart to the shared store can.

## Step 11: Cope with more traffic than the fleet answers {#overload}

Growing the fleet is safe now, but it takes time. A sale starts in quiet hours, and traffic climbs from {{quiet_rps}} to {{peak_rps}} over {{ramp_min}}.

The autoscaler orders the peak fleet at once, and new servers take {{boot_min}}.

> Think first: For a few minutes of a sale, more arrives than the fleet can answer. Who waits, for how long, and who is told no?

By the time the first new servers are ready, arrivals reach {{surge_demand}}. The quiet fleet of {{servers_quiet}} answers {{quiet_capacity}}.

Arrivals pass what the fleet answers {{cross_s}} into the sale. From then until new servers land, more comes in each second than goes out.

{{figure: sale-surge@queue}}

Letting them all wait in line sounds kind. But the backlog, the line of waiting requests, grows every second, to {{backlog}} by the time new servers land.

The last request waits {{wait_at_boot}}, past our {{timeout_s}} timeout. Servers then work on requests whose users have given up.

| Option | Verdict |
|---|---|
| Let requests wait in line until a server is free | Breaks: a line of {{backlog}}, a wait of {{wait_at_boot}}, and work for users who have left |
| Autoscale and nothing else | Breaks: new servers take {{boot_min}}, and the surge passes the fleet long before |
| Bounded waits and fast refusals, by priority | Our pick |

So refuse early, by priority. Each server is allowed {{server_cap_inflight}}, what it holds at full speed. Call each of those a slot. Idle streams are counted apart, so they don't take slots.

Each node keeps to its share: the server's limit divided by the nodes now live, a count it reads from the registry. With all {{lb_nodes}} live, that's {{node_cap}} on each.

When both of a node's picks are full, it tries one more server. If that's full too, the request waits at most {{max_wait_ms}} for a slot, then is refused with a "busy, try again in a few seconds" page.

That's **load shedding**: refusing some requests early, so the rest are answered fast.

{{figure: sale-surge@refuse}}

Who is refused first matters. Exports go first, since they can wait or be tried later. Sign-in and checkout take any free slot first. They also keep a reserve, slots nothing else may use: {{critical_reserve}} of them.

Why more than their {{critical_share}} of requests? More arrives than the quiet fleet answers, so their share of arrivals is a bigger share of its slots.

{{figure: who-waits}}

Carts have nowhere else to go. If Birch is full, Mina's cart request waits or is refused, never moved.

The cost: just before new servers land, {{excess}} are told busy. That's {{shed_share}} of arrivals, mostly exports and page loads. Mina's checkout goes through, and refusals stop once the fleet catches up.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Mina opening her cart on a normal evening.

{{figure: flow-request}}

1. Mina's browser connects to Fenwick's one address. An edge router hands the connection to Node A.
2. Node A ends the encryption and reads the request. It carries a cookie naming Birch.
3. Birch is ready in Node A's list, its checks pass, and it has room under its limit. Node A adds one to Birch's count and sends the request.
4. Birch answers with Mina's cart. Node A takes one off Birch's count, notes a success, and sends the answer back.
5. A page load ignores the cookie and goes to the fewer in flight of two random servers.

The second is a deploy replacing Ash with Fir.

{{figure: flow-replace}}

1. Fir starts, and the autoscaler adds it to the registry as warming.
2. Every node copies the new list and checks Fir, but sends it no work.
3. Once Fir passes several checks, the autoscaler marks it ready in a new version. Each node grows its weight over {{ramp_up_s}}.
4. The next version marks Ash draining. Ash fails its own readiness check too, and nodes stop sending it new work.
5. Its page loads finish and its stream is told to reconnect. Within {{drain_s}}, Ash is idle or cut off, and stops.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: picking a server, finding a failing one, and sessions. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: traffic, sessions, which requests are safe to resend, zones |
| 7 | Steps 1 and 2: one address, then many balancer nodes behind the routers |
| 15 | Steps 3 to 6: picking by load, health checks, safe resends, a server that fails fast |
| 8 | Steps 7 and 8: servers joining and leaving |
| 10 | Steps 9 to 11: carts on one server, and a surge |

Don't open with arithmetic. Size the fleet with a zone lost, then do each sum when it decides something. Here that's one balancer machine against the peak, the time to catch a hung server, and the surge against the quiet fleet.

Expect a push on one of these. Each is answered under Go deeper.

- A release fails on every server. What do the nodes do?
- A sale starts while a zone is down. What happens?
- What should the autoscaler watch?
- Why does the node read requests at all?
- Why not let each calling service pick its own server?

What each level should show:

{{levels}}

## Recap {#recap}

We started with one balancer taking turns, and let one server at a time break it. Each fix lives somewhere on the final map.

1. One address: one balancer, then many nodes behind the edge routers.
2. Unequal requests: the fewer in flight of two random servers.
3. A server that hangs: health checks, two misses, and a guard against emptying the fleet.
4. A failed request: resend only what's safe, and dedupe orders by id.
5. A server failing fast: count its real errors, and take it out on each node.
6. Servers joining and leaving: a registry, slow start, and draining.
7. A cart on one server: a circle of hashes, then a cookie naming the server.
8. A surge: limits per server, short waits, and refusals by priority.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past most interviews. Read them once the core makes sense.

### A release that fails everywhere {#bad-deploy}

Step 6 catches one server failing. A bad release fails every server it reaches, so no server stands out, and each node's guard stops it taking more than a tenth out.

So watch the fleet too. Each node reports its errors per server each second, and a monitor adds them up. A deploy goes out in batches; if the new servers fail more often than the old, it stops and rolls back.

A server that fails one request in twenty almost never makes {{eject_errors}} in a row. So each node also keeps an error rate per server over the last few seconds, and takes out a server well above the others.

### A surge with a zone already down {#zone-lost}

Step 11's sale started with every zone up. Start it with a zone down instead. The quiet fleet then answers {{quiet_zone_lost}}, which is exactly the quiet traffic.

{{figure: zone-surge}}

The lost zone's nodes are gone too. Each node left divides a server's limit by the live nodes, so its share grows to {{node_cap_zone_lost}}. A share fixed for every node would leave servers partly idle.

Refusals start in the sale's first seconds. By the time new servers land, {{shed_zone_lost}} of arrivals are refused. Sign-in and checkout now need more than their reserve, so taking any free slot first is what keeps them going. The autoscaler must add servers only in the two zones left.

### What the autoscaler should watch {#scale-signal}

Average CPU, checked once a minute, adds a minute or more of lag to the start time. Watch the request rate and how fast it climbs, so servers are ordered in a sale's first minute. For a planned sale, start servers before it opens. Warm spares cost an hour's money and save step 11's refusals.

### Exports, uploads and streams {#long-work}

Long work is what draining cuts. Move exports to a background job: the web server takes the request and answers at once, and a worker builds the file. Uploads can go to servers of their own, with a longer deadline. Spread a server's stream reconnects over the deadline, so they don't all land at once.

### Servers of two sizes {#two-sizes}

Say Fenwick adds servers twice as big. Each gets weight two in the list. A node compares in flight plus one, divided by weight, so the big server takes twice the load before it loses a pair.

Its limit in step 11 doubles, and it owns twice the points on the circle, so it holds twice the carts.

### Layer 4 or layer 7 {#which-layer}

Our nodes read every request. That costs encryption work, and it lets them see the path, the cookie and each answer, which picking by load, catching errors and keeping carts all need.

A layer 4 balancer is enough when requests are alike and no session matters, like a fleet of database copies. It's cheaper, but it only counts connections, and one connection may carry many requests. The node may send the request on encrypted again, which costs a little work and keeps it private inside Fenwick's network.

### Several regions {#regions}

With Fenwick in two regions, a layer above the nodes sends each user to a nearby one, often by the name lookup. It checks each region's health, and drains a region the way a node drains a server: no new users, then a deadline. Mina's cart can't follow her while it lives in one server's memory.

### Letting callers choose a server {#no-middle}

Inside Fenwick, the web servers call other services. Each caller can keep the list and pick a server itself, with the same picks, checks and error counts. That saves a hop and a set of machines. But every caller must carry that logic in every language it's written in, and browsers can't do it at all.
