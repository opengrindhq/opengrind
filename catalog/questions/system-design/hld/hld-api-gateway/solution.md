## The question {#question}

A shopping company has sixty services: orders, the catalog, search, billing and more. Its app and website should see one front door, not sixty. Design that door, the API gateway. Every request comes in through it, so if it stops, everything stops.

{{figure: question}}

Here's one problem to keep in mind. At eight one evening, the catalog service hangs. Meera opens the page for an order she made last week, and it fails too.

Nothing is wrong with the orders service. So why did her page fail? Step 8 answers it.

To get there, we follow her one request, GET /v1/orders/812, from her phone to the orders service. Each time it gets stuck, we add a part.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| How much traffic comes through the front door? | {{peak_rps}} at the evening peak, from the apps and the website together. |
| How many services sit behind it, and who writes their routes? | About sixty services, owned by dozens of teams. They change routes all day. |
| How do people prove who they are? | They sign in with our identity service and get a token. The app sends it with every request. |
| Does the gateway build a screen by calling several services? | No. One request goes to one service. |
| How much time may the gateway add? | {{budget_ms}} of its own, even for the slowest request in a hundred. The service's time doesn't count. |
| What may fail without people noticing? | Any machine, and any one of our three data centers, even at peak. About ten seconds of errors while traffic moves is fine. |

So the gateway sends each request to the one service that handles it. It checks who is calling, and holds each client to a limit. It keeps one failing service from hurting the others. And teams publish and undo their own routes, without a new release of the gateway.

We're not combining answers from several services, signing people in, or carrying calls between services inside the company.

## The numbers that matter {#numbers}

Four numbers decide this design.

- The peak is {{peak_rps}}. If the gateway asks another system something on every request, that system must be this big too.
- The gateway may add {{budget_ms}}. One round trip to another machine can use up much of that.
- One gateway machine comfortably takes {{node_rps}}, with room above it.
- One machine can hold {{node_open}} at a time. A request is open from when it comes in until its answer goes out, so slow services fill that space.

{{all-numbers}}

## Step 1: Give every service one front door {#one-door}

Without a gateway, Meera's app must know sixty addresses. When a team splits its service or moves it, the app breaks.

> Think first: Meera's app needs orders, the catalog and payments. What's the simplest way to give it one address for all of them?

Put one program between the apps and the services. It's called a **reverse proxy**: a server that takes a request and passes it on to another server. The app knows only its address.

The gateway keeps a list of routes. A route is a method, a path pattern and a service. The method says what the app wants to do, such as GET to read. In a pattern, `{id}` stands for any value.

{{figure: route-match@list}}

1. Meera's app opens an encrypted connection to the gateway, and sends GET /v1/orders/812.
2. The gateway decrypts the request, and tries its routes from the top.
3. The path fits GET /v1/orders/{id}, so the gateway sends the request to orders.
4. The answer comes back the same way.

We could ship the sixty addresses inside the app instead. But old copies of an app stay on phones for months, so no service could ever move.

For now, the list is a file on the gateway, and the gateway is one machine. Each request makes one more stop. And if this machine is down, everything is.

## Step 2: Find the one route for a path {#match}

The search team adds GET /v1/orders/search to the bottom of the list. It never gets a request. The list is tried from the top, and GET /v1/orders/{id} also fits. So orders gets each search, looks for an order called "search", and says there is none.

> Think first: Two routes both fit /v1/orders/search. Which one should get it, and how do we make that true every time?

{{figure: route-match@top}}

The billing team has added a route too: GET /v1/orders/{id}/invoice. {{fig:route-match}} shows the list with both. Here are three ways to choose.

| Option | Verdict |
|---|---|
| Keep the list carefully sorted | Breaks: dozens of teams add routes, and one in the wrong place takes another's requests with no error |
| The longest fixed beginning wins | Breaks: the orders and invoice routes both begin /v1/orders/, so nothing says which wins |
| A tree, where fixed words beat parameters | Our pick |

A **path parameter** is a part of a path that stands for any value, such as `{id}`. So decide by the path's shape. Build a tree from the routes, with one level for each part between slashes. At each level, try a fixed word first, and the parameter only if no word fits.

{{figure: route-tree}}

Walk the tree in {{fig:route-tree}}. For /v1/orders/search, "search" is a fixed word, so it wins. For /v1/orders/812, no fixed word is 812, so it falls to `{id}` and goes to orders. For /v1/orders/812/invoice, one more level leads to billing.

{{figure: route-match@tree}}

Shuffle the four routes, and nothing changes. One clash is left. /v1/orders/{id} and /v1/orders/{order} have the same shape, so neither can win. Building the tree refuses the second one.

The cost is freedom: a pattern is made of fixed words and parameters, and nothing else. The request now knows where it's going. Nobody has asked who sent it.

## Step 3: Check who is calling, without asking anyone {#identity}

Order 812 is private. Before the gateway passes the request on, it must know it comes from Meera.

> Think first: Meera's app sends a token with every request. How does the gateway check it, at {{peak_rps}}, and add no more than {{budget_ms}}?

It could ask the identity service about each token. But then that service must handle the full peak too. The round trip uses up much of our {{budget_ms}}. And when it's down, everyone is locked out.

> Know first: a signature is made with a private key, which only its owner has. Anyone with the matching public key can check it. If one letter of the message changes, the check fails.

So when Meera signs in, the identity service gives her app a **signed token**, often in a format called a JWT. The token carries her user id, what she may do, and when it ends. The gateway checks the signature itself, with a public key it already holds.

{{figure: token-check}}

The gateway fetches the public keys every few minutes, and keeps them in memory. On each request, it checks three things: the signature, the end time, and that the token allows this route. That takes a fraction of a millisecond, and no call to anyone.

Each route is marked public or signed-in. Browsing the catalog is public. Signed-in is the default, so a team that forgets the mark locks its route instead of opening it.

A missing or bad token gets a 401, "sign in again". A good token that doesn't cover the route gets a 403, "not allowed". Otherwise the gateway passes Meera's user id to orders in a header, a named line sent along with the request.

The cost: a signed token can't be taken back. It's good for {{token_life}}, even if Meera signs out. After that, her app quietly gets a new one from the identity service. If that service is down, people already signed in carry on until their tokens end.

## Step 4: Tell the service who it is, so it can't be faked {#trusted-headers}

Orders now trusts a header that says who is asking. But anyone can write a header. Suppose someone signs in to Meera's account, takes the app apart, and adds a line of their own: `X-User-Id: ravi`.

> Think first: A request carries Meera's good token and a header saying the user is Ravi. What should orders see?

The token is good, so the request passes. If the gateway adds its own header and leaves theirs, orders gets two. It may read the first one, and show them Ravi's orders.

Treat anything a client writes as possibly made up. The gateway removes every identity header that came from outside. Then it writes its own, from the token it checked.

{{figure: headers}}

This is only safe if nothing else can write that header. A program inside the company could call orders directly, and claim to be anyone. So orders reads the header only on a connection from the gateway. The two sides use **mutual TLS**: an encrypted connection where each side proves who it is with a certificate, a signed file that names it.

One check stays with orders. The token says this is Meera, but only orders knows whose order 812 is. So orders loads it, sees Meera's id, and answers. If she asks for order 813, which is Ravi's, orders says there is no such order.

The cost lands on every service. Each needs a certificate, renewed before it ends. And each must still check who owns what it returns.

## Step 5: Send it to a machine that is up {#copies}

The request is ready to go to "orders". But orders runs as forty copies of one program, on forty machines. At noon the team puts out a new build, and all forty get new addresses. The gateway's file still has the old ones.

> Think first: Orders runs on forty machines, and their addresses change with every deploy. How does the gateway know where to send Meera's request?

| Option | Verdict |
|---|---|
| Write the addresses in the route file | Breaks: they change with every deploy and every crash |
| Put a load balancer, a machine that spreads requests, in front of each service | Works at a cost: sixty more things to run, and one more stop for every request |
| A registry that keeps the gateway's list current | Our pick |

A **service registry** is a list of every service's running copies. Each copy adds itself when it starts, and reports every few seconds that it's well. One that goes quiet for about ten seconds is taken off. One that's shutting down takes itself off first, then finishes its open requests.

{{figure: copies}}

The registry sends each change to the gateway as it happens, and the gateway keeps the whole list in memory. So for Meera's request, it picks a copy without asking anyone. If the registry is down, the gateway goes on with the list it has.

The cost is that the list is a little old. A copy that has just crashed still gets requests until it's taken off, and those fail or are tried again. Go deeper says when trying again is safe.

Orders has forty copies, so one crash hardly shows. The gateway is still one machine.

## Step 6: Carry the peak with a data center gone {#fleet}

One gateway machine comfortably takes {{node_rps}}, and the peak is {{peak_rps}}. And one machine down would stop everything.

> Think first: One machine comfortably takes {{node_rps}}, and the peak is {{peak_rps}}. How many do we run, and where?

Run many gateway machines, which we'll call nodes. Each holds the same routes, keys and addresses in memory, so any node can take any request.

Load balancers spread the requests over them. A load balancer checks each node every two seconds, and drops one that stops answering in {{drop_s}}.

The peak needs {{nodes_peak}}. They go in three **availability zones**: separate data centers in one region, each with its own power and network.

Now one zone loses power. If it was the fullest, ten nodes are left, each asked for {{node_16_down}}. That's far more than one takes, so they fail too. So any two zones must hold enough for the whole peak. That makes {{nodes}} in all, a third in each zone.

{{figure: zone-loss@evening}}

{{figure: zone-loss@lost}}

A lost zone takes its load balancer with it, and Meera's phone was connected to that one. How does it reach another?

All three load balancers share one address. Each zone tells the network it can take traffic for that address. When a zone goes, it stops saying so, and the network sends new connections to the other two within {{move_s}}.

Meera's app sees its connection break. It waits a short random time, connects again, and repeats the read. The random wait matters: without it, a third of all phones would come back in the same instant.

The cost is half as many nodes again as the peak needs. A second fleet standing by would cost twice the nodes, and nobody would know it works until it's needed.

Each node decides alone, from its own memory. That works for routes and keys. It doesn't work for counting.

## Step 7: Hold each client to its limit {#limits}

Kite, a price-comparison company, is a partner. It may send {{kite_limit}}. Its servers hold a few hundred connections to us, so every node gets some. If each node counts on its own, each allows the full limit, and Kite can send up to {{limit_alone}}.

> Think first: Kite may send {{kite_limit}}, and its requests reach every node. How do we count them without slowing every request?

{{figure: kite-count}}

A **rate limit** is the most requests a client may send in a set time. A client here is a partner such as Kite, or a signed-in person such as Meera.

| Option | Verdict |
|---|---|
| Give each node an equal share, {{limit_split}} | Breaks: connections aren't spread evenly. A node with twice its share of Kite refuses when Kite has sent only half its limit |
| Add to one shared count on every request | Works at a cost: exact, but every request waits for a round trip out of {{budget_ms}}, and a slow store slows every service |
| Count on the node, and swap counts often | Our pick |

Each node counts Kite's requests in its own memory. Once every second, it swaps with a shared store that keeps its data in memory, such as Redis. It sends what it has added since the last swap, and hears the total for all nodes. Between swaps, it decides from that total plus its own count since.

{{figure: swap-counts}}

{{fig:swap-counts}} shows one second. Both nodes last heard 5,900. Node one lets 40 more through, and node two lets 30.

Node one swaps first and hears 5,940. Node two swaps next and hears 5,970. Node one learns of the other 30 at its next swap.

So no request waits for the store. Past the limit, Kite gets a 429, "too many requests", with the time to try again.

The cost is a small slip: Kite can go over by about what it sends in {{settle_s}}. A sudden flood on every node at once would slip much more. So a node also swaps early, once it has let through {{limit_split}} since its last swap. Then the worst flood gets about twice the limit, for that one minute.

Meera's request has now passed every check. The gateway passes it on, and waits for an answer. What if none comes?

## Step 8: Keep one hung service from filling the node {#caps}

This is the problem from the start. The catalog hangs at peak. Every call to it waits {{catalog_timeout}}, its timeout, before the gateway gives up. Why does that break Meera's order page?

> Think first: The catalog hangs, and each call to it waits {{catalog_timeout}}. How do we keep Meera's order page working?

> Know first: the requests open at once are how many arrive each second, times how long each one stays.

Look at one node. The catalog's share is {{catalog_node}}. A healthy service answers in {{answer_ms}}, so only {{catalog_open}} for the catalog at any moment.

When it hangs, each stays a hundred times as long. The node would need to hold {{open_hung}}, and it can hold {{node_open}}. It's full in {{fill_s}}. Then it has no place left for any request, and Meera's is turned away.

{{figure: open-requests@hung}}

{{figure: node-slots@shared}}

So cap how many requests a node may have open to each service. This is called a **bulkhead**, after the walls that keep a leak in one part of a ship.

{{figure: node-slots@walled}}

The catalog's cap is {{catalog_cap}} on each node. When it hangs, its places fill, and the next catalog call is refused at once with a 503, "try again later". Orders has its own places, so Meera's page opens. The node holds {{open_capped}}, far below what it can.

{{figure: open-requests@capped}}

Where does the cap come from? Take what the service has open at peak with a zone down, and double it. A quiet service gets at least {{cap_floor}}. The cap belongs to the service, not to a route, so a service with ten routes still has one cap.

Set every service's cap this way, and they add up to at most {{caps_total}} on a node. So even if every service hangs at once, the node has room.

There were other ways out.

| Option | Verdict |
|---|---|
| Shorten the catalog's timeout to one second | Works at a cost: the node survives, but slow, honest answers are cut off, and several big services slowing down together still fill it |
| Add nodes until the waiting requests fit | Works at a cost: {{hold_nodes}}, only to hold calls that will fail |
| A cap for each service | Our pick |

The cost: a cap set too low refuses honest requests, so it must rise as traffic grows. Each team sees how full its cap gets, with an alarm before it's reached. And while the catalog hangs, its own pages show an error.

## Step 9: Stop calling a service that keeps failing {#breaker}

The cap protects everyone else. But the catalog can fail another way: its database goes down, and every copy answers with an error in {{error_ms}}.

Nothing waits, so the cap never fills. Every node keeps sending {{catalog_node}}, all failing, while the catalog tries to start again.

> Think first: The catalog now fails every call in {{error_ms}}, so its cap never fills. Should we keep calling it?

No. Give it a rest, then try a few calls. This is a **circuit breaker**, named after the switch that cuts the power when something is wrong.

{{figure: breaker-states}}

Each node watches the answers it gets from each service. If half of the last ten seconds' calls failed or timed out, it stops calling. It wants at least twenty calls before it judges.

For ten seconds, it refuses at once with a 503. Then it lets five trial calls through. If all five work, calls resume, a growing share at a time. If one fails, it waits again.

{{fig:breaker-evening}} shows one evening on one node.

{{figure: breaker-evening}}

At 20:00:00, every answer turns into an error. By 20:00:05, half of the last ten seconds has failed, so the node stops.

At 20:00:15 it tries five calls, and one fails. At 20:00:25, five more all work. It lets a tenth of the calls through, then more, and is back at the full rate half a minute later.

The breaker also helps when the catalog hangs. The calls the cap lets in each wait {{catalog_timeout}} for nothing, and the breaker ends that.

Only the service's own failures count. If the refusals at the cap counted too, a service that was only busy would be cut off completely.

The cost: while it's stopped, calls that would have worked are refused too. Nodes don't tell each other, so each finds out on its own. Each stretches its ten seconds by a small random amount, so they don't all come back together.

The breaker also needs enough calls to judge by. A service with fewer than twenty calls in ten seconds on a node never trips it, and has only its cap.

## Step 10: Let teams publish routes without a release {#publish}

Nothing stands in Meera's way now. But every route, timeout and cap is still in a file on the nodes, and changing it takes a gateway release.

Teams make {{publishes_day}} a day, and a careful release takes {{release_min}}. Even back to back, day and night, each would carry {{release_carries}}. One typo would hold up all of them.

> Think first: Teams make {{publishes_day}} a day, and a gateway release takes {{release_min}}. How does the search team get a route live tonight?

Make routes data, not part of the program. A team sends its change to a route publisher, which checks it:

- the team owns that part of the path;
- no other route has the same shape;
- the service exists, and the timeout is one we allow.

A service's cap is in the same table, as an entry of its own. Only the team that owns the service can change it.

| Option | Verdict |
|---|---|
| Nodes read a route from a database on each request | Works at a cost: changes are live at once, but every request pays a round trip, and nothing works while the database is down |
| Send nodes only what changed | Works at a cost: a node that misses one change ends up with a table nobody published |
| Numbered versions of the whole table, held in memory | Our pick |

The publisher saves the whole table as a new numbered version, and never edits an old one. It can afford to: all the routes together are only {{table_bytes}}. Every few seconds, each node asks which version it should run. If the number is new, it loads that table.

{{figure: swap-table}}

The node builds the new tree beside the old one, then swaps them in one move. A request uses one version from start to end, never half of each. And if a table can't be built, the node keeps the old one and raises an alarm.

The side that changes the rules is called the **control plane**. The nodes that serve requests never wait for it. If the publisher is down, nobody can publish, and Meera doesn't notice.

{{figure: versions@publish}}

The cost: for a few seconds, nodes run different versions. And two teams' changes go one after the other, so the second is checked against a table that already has the first.

The publisher checks that a change is allowed. It can't tell whether it's right.

## Step 11: Try a new version on a few nodes first {#canary}

Long searches need more time, so the search team raises its route's timeout from 300 milliseconds to 500. Someone types 50. It passes every check. Search usually answers in 80, so nearly every search now fails, on every node, seconds after the publish.

> Think first: A change passes every check and still breaks search. How do we keep it from breaking search for everyone?

More checks won't catch it. For some routes, a timeout that short is right. So send each new version to {{canary_nodes}} first, with about {{canary_share}} of the traffic. This is a **canary release**.

{{figure: versions@canary}}

Say version 41 is live, and 42 has the typo. The publisher compares each changed route on those two nodes with the same route on the others: errors, timeouts and speed.

{{figure: bad-version}}

{{fig:bad-version}} shows the difference within seconds. The publisher sends the two nodes back to 41, which is still in their memory. Then it builds 43 from 41, with the other teams' changes and without this one.

A new route has nothing to compare with. It must pass a fixed bar instead: fewer than one request in a hundred may fail.

How long does a trial take? Each changed route needs {{canary_min}} on those nodes, and a trial lasts {{trial_min}}. A route with less than {{quiet_rps}} across all nodes won't get that many. So its team supplies test requests, and the publisher sends those to make up the rest.

Changes that arrive during a trial wait, and go together into the next one. In working hours that's about {{batch}} at a time. So a change is live everywhere in about ten minutes, or fifteen if another change beside it fails.

That wait is the cost, and a trial can still miss things. With {{canary_min}}, a route that breaks for most people can't hide. One that goes from one failure in a thousand to two can. A cap that's too low only at peak looks fine all afternoon.

So going back one version is one command, with no trial, and every node does it in seconds. That undoes every change in the version, so the publisher then sends the good ones out again.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Meera's order, end to end.

{{figure: flow-request}}

1. Meera's app sends GET /v1/orders/812 with her token.
2. A load balancer passes it to a node in any healthy zone.
3. The node walks its tree, and finds the route for GET /v1/orders/{id}.
4. It checks the token's signature, its end time, and that it allows this route.
5. It counts the request against her limit, in memory.
6. It checks that calls to orders aren't stopped, and takes one of orders' places.
7. It drops any identity headers from outside, writes its own, and picks a running copy of orders.
8. Orders checks that order 812 is Meera's, and answers. The node gives the place back and passes the answer on.

Does all that fit in {{budget_ms}}? {{fig:budget}} takes a request slow enough that 99 in 100 are faster.

{{figure: budget}}

The biggest part is waiting for a free processor on a busy node. All of it together is {{own_ms}}, because nothing on the way asks another machine. Connections to the services stay open, so setting one up adds nothing.

The second flow is a new route.

{{figure: flow-publish}}

1. The search team sends GET /v1/orders/search, with its service and timeout, to the publisher.
2. The publisher checks who owns the path, that no route has the same shape, and that the service exists.
3. It saves the whole table as version 41.
4. Two nodes load it, build their tree, and swap it in.
5. The route is new, so the team's test requests join the real ones. Fewer than one in a hundred may fail.
6. It passes, so version 41 goes to every node.

The third is the evening from the start: the catalog hangs at peak.

{{figure: flow-hang}}

1. Calls to the catalog stop coming back. Its places on each node fill in under a second.
2. The node refuses more catalog calls at once, and catalog pages show an error.
3. Orders has its own places, so Meera's order still opens.
4. The calls that got in reach their timeout and count as failures. After about ten seconds, the breaker stops all calls to the catalog.
5. Ten seconds later, each node sends five trial calls. They take {{catalog_timeout}} to fail, and the wait starts again.
6. The catalog recovers, and the next five trials work.
7. Calls come back, a growing share at a time.

Here's what each node holds, and what it does when a source is down.

{{figure: node-memory}}

## In the interview {#interview}

Spend your time where the interviewer will push: one service hangs, or one team makes a mistake. Listing gateway features is easy, and shows little. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the peak, the time you may add, who owns the routes, what may fail |
| 10 | Steps 1 to 4: one door, one route for a path, tokens, headers |
| 10 | Steps 5 to 7: running copies, nodes and zones, limits |
| 12 | Steps 8 and 9: a service that hangs, and one that fails |
| 8 | Steps 10 and 11: publishing routes, and catching a bad one |

Do two sums out loud. One is how many nodes, with a zone gone. The other is how many requests are open when a service hangs.

Expect a push on one of these. Each is answered under Go deeper.

- A payment times out. Do you send it again?
- One copy of a service fails every call. What then?
- The store that counts requests goes down. Who gets in?
- A token is stolen. How fast can you cut it off?
- How do you release the gateway itself?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one request, and added a part each time it got stuck.

1. Sixty addresses: one front door, with a list of routes.
2. Two routes that fit: a tree, where fixed words win.
3. Who is asking: a signed token, checked in memory.
4. A made-up header: drop theirs, write our own.
5. Copies that come and go: a registry, and a list in memory.
6. A lost data center: any two zones carry the peak.
7. Counts spread over nodes: count locally, swap every second.
8. A service that hangs: a cap for each service.
9. A service that keeps failing: stop calling, then try a few.
10. Changes all day: routes as numbered versions, tried on two nodes first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When the gateway may try again {#retries}

Meera buys something. Orders makes the order, but its answer is lost, and the call times out. If the gateway sends it again, she buys it twice.

So the gateway tries again only when that's safe. A read, such as a GET, can be repeated. So can any call whose connection was refused, because nothing was sent.

A POST that timed out may have been done, so the gateway doesn't repeat it. It tells the app that no answer came.

The app may still try again. So it sends an **idempotency key** with the order: an id it makes once for each purchase. Orders saves the key and the order in one transaction. When the same key comes again, it returns the order it already made.

{{figure: retry-order}}

Retries can also hurt. If every failed call is sent again, a struggling service gets twice the load. So the gateway tries once more at most, on a different copy, and only while retries are under a tenth of the calls to that service.

### One bad copy among forty {#one-bad-copy}

One copy of orders has a full disk, and fails every call in {{error_ms}}. A fair way to share calls is to pick two copies at random, and use the one with fewer calls open. But the failing copy finishes so fast that it always looks free. It draws far more than its share, and all of those fail.

{{figure: bad-copy}}

So each node sets a copy aside after five failures in a row, for thirty seconds. Then the copy gets calls again. If it fails again, it's set aside for longer.

There's a bound: a node never sets aside more than a third of a service's copies. If more than that are failing, the trouble is in something they share, such as their database. Piling every call onto the few that are left would take those down too. That case is the breaker's job.

### When the shared count is down or slow {#limit-store-down}

Nodes swap counts with a shared store every second. No request waits for it, so for a second or two, nobody notices that it's down.

After three missed swaps, a node stops trusting its old total. It allows each client an equal share of the limit: for Kite, {{limit_split}} a minute. Kite's connections aren't even, so it's refused early on some nodes.

We accept that for a short time. The other choices are to let everyone send without a limit, or to turn everyone away.

{{figure: store-down}}

A swap may be sent twice, if the answer was lost. So each swap carries the node's name and a number, and the store ignores a number it has already added.

The count is for a minute, and a client could send its full limit at the end of one minute and again at the start of the next. To soften that, take the last minute's count, scaled by how much of it still falls inside the last 60 seconds, and add it to this minute's.

A flood of requests with bad tokens has no client to count. Those are counted by the address they come from, before the token is checked. The load balancers refuse the biggest floods first.

### Cutting off a stolen token, and changing keys {#cut-off}

A signed token is good for {{token_life}}. If one is stolen, that's a long time.

So the identity service can cancel a token by its id. It sends a short list of cancelled ids to every node, and each node looks there after checking the signature. An id leaves the list when its token would have ended, so the list stays short. A token is cut off within seconds.

The signing key changes too, every few months, or at once if it leaks. The next key is listed an hour before it signs anything, so every node has it in time. The old key stays on the list until the last token it signed has ended. {{fig:key-change}} shows both.

{{figure: key-change}}

A token may name a key the node doesn't have. Then the node fetches the list again, but at most once every ten seconds. Otherwise a flood of made-up tokens would become a flood on the identity service.

### Releasing the gateway itself {#own-release}

Routes change without a release. The program still changes, about once a week. A new build goes to one node, then the rest of its zone, then the other zones, with time to compare errors at each stop.

{{figure: own-release}}

A node that's about to stop tells the load balancers first, and takes no new requests. It finishes the ones it has, which takes seconds, and then stops. Live connections are asked to connect again elsewhere.

Never release while a zone is down. The spare room that lets nodes restart is already in use.

One failure gets past this: an odd request that crashes the program. The client tries again, and takes down the next node, then the next. So the app waits longer after each failed try, and gives up after three. Each node writes down a request's path before working on it, so a restarted node can refuse the path it died on.

### Everything beside the gateway is down {#side-systems-down}

Suppose the publisher, the identity service and the registry all stop for an hour. Requests keep flowing. Each node goes on with the last table, keys and lists it has.

The first thing to go wrong is sign-in. New people can't sign in, and tokens end after {{token_life}}. So within that time, everyone who is signed in gets a 401, one after another. Public pages still work.

The next is the list of copies. Services keep deploying, and their new copies aren't on it. A node drops an address that refuses connections, but it can't learn a new one. So stop deploys until the registry is back.

A registry can also come back half empty, and say that most copies are gone. So a node ignores an update that removes more than half of a service's copies at once. It keeps its list, and raises an alarm. Losing a zone takes only a third, so a real loss still gets through.

A node that restarts reads its last table and keys from its own disk. A brand-new node reads the table from the route versions, which are files copied to all three zones. It takes no requests until it has a table, the keys and a list of copies.

### Odd paths, big uploads and long connections {#odd-requests}

A client sends /v1/orders/../admin. The gateway sees an orders path, and a service may read it as /v1/admin. So clean the path first: resolve the dots, decode each letter once, and refuse anything that still looks odd. Then match the cleaned path, and forward that same one.

Now a request for /v1/orders/search/invoice. The tree takes the fixed word "search", and finds nothing below it. So the walk steps back one level and tries `{id}`, which has an invoice route. An order called "search" doesn't exist, and billing says so.

A photo uploaded on a slow phone could hold one of a service's places for a minute. So the gateway takes in the start of a request before it takes a place, and each route sets a size limit. Very big files go straight to file storage, with a signed link from the service.

Live connections, such as order tracking, stay open for hours. They get a cap of their own, or they would use up the places for normal requests.

### Other ways, and what comes next {#other-ways}

A service for one screen. The home screen needs orders, offers and search. Rather than teach the gateway to combine them, a team runs a service that does, behind the gateway like any other. This is often called a backend for frontend.

More than one gateway. Each kind of client, or each large group of teams, can have its own nodes with the same program. A bad version then hurts fewer people. It costs more nodes, since each fleet needs its own spare room.

Storing public answers. The gateway could keep catalog pages for a few seconds, and serve them again. That takes load off the catalog, and it could show slightly old pages while the catalog hangs. Never store an answer that depends on who is asking.

A second region. Everything here survives losing a data center, not losing the region. A second region runs its own gateway with the same route versions. Limits are then counted in each region, and the hard part is the services' data, not the gateway.
