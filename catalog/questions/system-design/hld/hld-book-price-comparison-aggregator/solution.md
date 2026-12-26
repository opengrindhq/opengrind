## The question {#question}

Asha wants a paperback called The Salt Road, and she wants to pay as little as she can. Hundreds of sellers may have it, and each one keeps its prices in its own system. Design the service that takes her search, asks the sellers, and shows her the lowest total in seconds.

{{figure: question}}

We'll follow this one search from start to end. Four of the sellers have names here: Acorn, Birch, Cedar and Dogwood.

Here's one problem to keep in mind. Two seconds in, Acorn has said $13, Birch $11 and Cedar $14. Dogwood took our call, and has said nothing since.

Can the page tell Asha that Birch is the cheapest? Step 4 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| What does "cheapest" mean? | The total to get it delivered, so price plus shipping. New copies only, one country, one currency. |
| How many sellers, and how do they behave? | {{sellers}}, each with its own API, the calls its system accepts. A healthy one takes about a second, and never more than {{healthy_max}}. About 9 in 10 answer within two seconds. At any moment about 1 in 100 is down. |
| How long will a shopper wait? | 10 to 20 seconds for the finished answer. Sooner is better. Some sellers may be missing, if the page says so. |
| How busy does it get? | {{searches_peak}} at a normal peak, and twice that in the holiday weeks. |
| How often may we call a seller? | Most allow {{seller_limit}}. Go over, and some block us for an hour. |
| May we keep a price and show it again? | Yes, if the page says how old it is. Ten minutes old is fine. In a busy hour, about 7 searches in 10 are for an edition whose prices we fetched in the last ten minutes. |
| How many books? | About {{catalogue_books}}, each with its own number. |
| Do we sell the book? | No. We send the shopper to the seller's own page, and she pays there. |

So the system must do three things:

- take a title, and show the lowest total for that book, with its seller and shipping;
- answer on time with the sellers that replied, and say how many didn't;
- check the price again when the shopper clicks, before sending her to the seller.

We're not taking payment or placing the order. Used copies, other countries and price alerts are out too.

## The numbers that matter {#numbers}

Four numbers decide the shape of this design.

We ask {{sellers}}. One after another, that takes minutes, so they have to be asked at the same time.

A search closes {{search_close}} after it starts, whoever is still missing.

At peak, {{searches_peak}} arrive. If each one asks every seller, each seller gets that many calls from us. Most allow {{seller_limit}}, less than half of it.

So the question has two halves. In the first, one search races the clock, because sellers are slow or silent. In the second, many searches come at once, and now we are too much for the sellers.

{{all-numbers}}

## Step 1: Put every seller's answer in one shape {#one-shape}

Asha wants the lowest total. But each seller answers in a format of its own, so their prices can't be compared as they come.

> Think first: Three sellers answer in three different formats. What has to happen before we can say which is cheapest?

Start small: one server of ours, and three sellers. {{fig:offers}} shows what each one sends. Acorn sends a price and shipping apart, Birch sends one price marked as free shipping, and Cedar sends cents.

{{figure: offers@raw}}

For each seller we write an **adapter**: a small piece of code that knows that one seller's API. It asks the seller, and turns the answer into an offer. Every offer has the same few fields: who sells it, the book price, the shipping and the total. It also has the days to deliver, and the link to buy.

{{figure: offers@offers}}

By book price, Cedar's $8 comes first. Its shipping is $6 more, so Asha would pay $14. By total, Birch comes first, at $11. The total is what she pays, so that's the field we sort by.

Nothing past the adapters knows that the sellers differ. A new seller is one new adapter, and no other code changes. We can't ask the sellers to use our format instead. They run their own systems, and a small site can't make hundreds of them change.

This server asks the three one after another, then shows the page. For three sellers, that works.

The cost is an adapter for every seller, all of them to write and look after. Some sellers leave shipping out. Then the adapter works it out from that seller's shipping table, or marks the total as unknown. An offer with no known total is never called cheapest.

One thing is still loose. We asked for "The Salt Road", and the sellers don't all mean the same book by that.

## Step 2: Ask for one exact edition {#right-book}

Asha typed "The Salt Road". One seller's lowest match is a $3 study guide about the book. It sorts first, and it's the wrong thing.

> Think first: The lowest answer for "The Salt Road" is a $3 study guide. How do we make sure every seller prices the same thing?

Settle which book before asking anyone. We keep a catalogue: a database of books that can be searched by title and author. As Asha types, the page suggests The Salt Road, and she picks the paperback.

{{figure: same-title}}

Each edition has a number of its own, the **ISBN**, printed on the back. {{fig:same-title}} shows three things with one title and three numbers. The adapters now ask for the number, never for the words.

Could we send the title, and drop the answers whose title doesn't match? The hardback and the paperback have the same title. Their prices would sit in one list, as if they were the same thing.

Could each adapter pick the closest match? Then hundreds of adapters would each guess alone. The lowest price would often be the worst guess.

The catalogue comes from publishers' own lists of their books, and we load the changes every night. It costs one more choice for the shopper. A very old book with no ISBN can't be compared this way.

There's a second cost. A cheaper printing from another publisher has another ISBN, so it isn't in this list. The page names the edition it is asking about, and offers the others to search.

The three answers now mean the same book. Asking for them one after another took about three seconds. We have hundreds of sellers.

## Step 3: Ask every seller at the same time {#all-at-once}

A seller takes about {{avg_answer}} to answer. Asked one after another, {{sellers}} take {{one_by_one}}. Nobody waits that long for a price.

> Think first: Each seller takes about {{avg_answer}}, and there are {{sellers}}. How do we answer in seconds?

{{figure: race@one-by-one}}

While Acorn thinks, our server does nothing at all. So don't wait. Send every call at once, then gather the answers as they come. One request that sends many calls at the same time is a **fan-out**.

{{figure: race@at-once}}

In {{fig:race}}, the three bars now start together. The search takes as long as its slowest seller, not as long as all of them added up. Asking 30 sellers or 300 takes about the same time.

Many calls are now waiting at once. At peak we get {{searches_peak}}. Each one calls every seller, which makes {{fanout_calls}}.

Each stays open for about a second, so about {{open_calls}} are waiting at any moment. How should a server wait for so many?

| Option | Verdict |
|---|---|
| One thread for each call. A thread is one of a server's workers, and holds memory of its own | Works at a cost: each server holds thousands of threads that only wait, and their memory grows with every slow seller |
| Put each call on a queue, a waiting line, with workers for each seller | Works at a cost: a call can sit in line until its answer is too late, and the answer has to find its way back to the right search |
| Send the calls from the search server, without blocking: no thread is held while a call waits | Our pick |

A waiting call is then only a little memory, and the system wakes our code when the answer arrives. One server holds about {{server_open_calls}} this way with ease.

So two servers would carry a normal peak. We run {{search_servers}}: enough for the holiday weeks, with one of them down. A load balancer stands in front, and sends each new search to a server that's up.

The cost is traffic. One search is now hundreds of calls, and every seller feels every search. Hold on to that until step 8.

For now, one search is fast, as long as every seller answers. Dogwood takes the call, and never does.

## Step 4: Close the search at a fixed time {#deadline}

Acorn, Birch and Cedar have all answered by 1.5 seconds. Dogwood never does, so Asha's search never ends.

> Think first: Dogwood took the call and never answered. When does Asha get her answer, and what does it say?

Give the whole search a **deadline**: the moment it closes, whoever has answered. Ours comes {{search_close}} after the search starts, by the search server's own clock. Each call is told how much time is left, never given a fresh allowance.

{{figure: race@deadline}}

When the time is up, or everyone has answered, the server stops waiting. It drops the calls still open, and answers with what it has.

That settles the problem from the start. After two seconds, the page can't call Birch the cheapest, only the lowest so far. When the search closes it can say this much: "Lowest of {{answered_4s}}. 3 didn't answer."

Why ten seconds? {{fig:answered-by}} shows who is in, and when.

{{figure: answered-by}}

By two seconds {{answered_2s}} have answered. Every healthy one is in by {{healthy_max}}, so closing sooner than that loses good answers. After four, only the ones that are down are missing. Waiting for twenty would bring in almost nobody.

We promised 10 to 20 seconds. So we close at ten, and keep the promise even over a slow phone network. The seconds between four and ten look spare now, and will be used later.

Two other rules sound right, and aren't. "Stop after the first 50 answers" is quick, but it favours fast sellers over cheap ones. "Give up on a seller after ten seconds of silence" can go on for ever. A seller that dribbles a few bytes now and then is never silent for long.

The cost is a smaller claim. The true lowest price may belong to a seller that didn't answer. So "lowest" now means the lowest of those that replied, and the page has to say it.

There's a worse problem on Asha's screen. Birch's price was with us in under a second, and she has been looking at a blank page for ten.

## Step 5: Show each price as it arrives {#as-they-arrive}

Within two seconds, {{answered_2s}} have answered. One silent seller keeps the page blank for {{search_close}}.

> Think first: Birch's price reached us in under a second. Why is Asha still looking at a blank page?

Because the server saves everything up for one reply. Send each offer to the page as it arrives instead.

{{figure: page-fills}}

In {{fig:page-fills}}, Asha sees Acorn's price after 0.4 seconds, marked "lowest so far". Half a second later Birch takes its place. When the search closes, one last message says so. Only then does "lowest so far" become "lowest of {{answered_4s}}".

This needs a way for the server to keep talking to the page.

| Option | Verdict |
|---|---|
| The page asks for news every second | Works at a cost: the next request may reach another server, so the answers must sit in a store they all share |
| A WebSocket, a line that carries messages both ways | Works at a cost: more to run and keep alive, and the page has nothing to send |
| **Server-sent events**: an ordinary web reply that stays open, with messages flowing one way | Our pick |

Could we just close the search after two seconds? She'd see prices sooner, but every slower seller would be lost for good. Showing early and closing late gives her both.

The cost is a page that changes while she reads it. So one box at the top shows the lowest so far. The rows below keep the order they came in, and are sorted once, when the search closes.

If the connection drops, or our server restarts, that search is gone. The page notices and sends it again. She loses a few seconds, and nothing else.

So far, every healthy seller's answer has reached us. Now lose one on the way.

## Step 6: Give a lost call a second try {#second-try}

On another run of the same search, the call to Birch gets lost on the way. Birch is fine. We wait the full ten seconds, and Asha pays Acorn $13 when she could have paid $11.

> Think first: The call to Birch was lost on the way, and Birch had the lowest price. How do we still get it in time?

A lost call never comes back, so waiting longer can't help. Notice early, and ask again.

{{figure: lost-call}}

Each try gets a **timeout**: how long one call may take before we give up on it. The deadline is for the whole search. The timeout is for one try to one seller, and it's much shorter.

Each seller has its own timeout for a first try. It's set from recent answers: a little above that seller's slowest usual one, and never over {{try_max}}. Birch usually answers within a second, so its first try gets {{birch_try}}. One short timeout for everyone would cut off a healthy seller that takes three seconds, on every search.

In {{fig:lost-call}}, the first try to Birch runs out. The adapter drops it and asks once more, and Birch answers 0.9 seconds later. The price is in after about three seconds, well inside the ten.

The second try always gets the full {{try_max}}. Birch may not be unlucky at all, but slower than it was. Then this try still catches its answer, and its next timeout is set longer.

Asking twice is safe. Reading a price changes nothing at the seller.

Is there always time? Even the slowest seller gets two full tries in {{dead_wait}}. A third wouldn't fit. The adapter never starts a try that has no time left.

The cost is more calls, and most of them go to sellers already in trouble. So we ask twice at most. And if a seller answers "too many calls", we don't ask again. Step 9 comes back to that one.

Birch was only unlucky. Dogwood is down, and a second try doubles the calls that go nowhere.

## Step 7: Stop asking a seller that is down {#seller-down}

Dogwood is down all afternoon. Every search asks it twice, and waits up to {{dead_wait}} for nothing.

> Think first: Dogwood has been down for an hour. What should the next search do about it?

It's rarely just Dogwood. About 1 seller in 100 is down at any moment, and we ask so many that all of them are rarely up. To find how rarely, multiply 0.99 by itself, once for every seller. If sellers fail separately, only about 5 searches in 100 find them all up.

{{figure: some-down}}

So {{stuck_share}} of searches wait on at least one seller that is down, as {{fig:some-down}} shows. The prices still arrive on time. But the page can't say "lowest" until it has given up on the last one.

So remember who isn't answering. Each search server keeps a **circuit breaker** for each seller: a switch that watches how its recent calls went. {{fig:breaker}} shows its three states.

{{figure: breaker}}

1. Closed: calls go through. When half of the last 20 have failed, it opens.
2. Open: searches skip that seller at once.
3. Half-open: after 30 seconds, it lets one real call through, with the full {{try_max}} to answer. If that works, calls start again. If it fails, the breaker waits another 30 seconds.

At peak, a server makes 20 calls to Dogwood in a couple of seconds, so its breaker opens soon after those run out of time. Each server learns this for itself. Sharing it would add a part that can fail, to save a few calls.

Dogwood is now one line on the page: "Dogwood isn't answering." A search closes as soon as the healthy sellers are in, usually by {{healthy_max}}.

What counts as a failure matters. "We don't sell that book" is a good answer. A reply the adapter can't read is a failure, and so is getting no answer in time. A call and its second try count as one, so a seller that has only slowed down isn't cut off.

Could a person take Dogwood off the list? About three sellers are down at any moment, so someone would be doing it all day and night.

The cost: a seller that has just come back is missed for up to half a minute.

One search now works well, even with sellers down. At peak there are fifty of them every second.

## Step 8: Reuse a price fetched minutes ago {#keep-prices}

Every search asks every seller. So at {{searches_peak}}, Cedar gets fifty calls a second from us. It allows {{seller_limit}}.

> Think first: Cedar allows {{seller_limit}}. We get {{searches_peak}}, and each one asks Cedar. What now?

{{figure: seller-load@keep-prices}}

Adding servers doesn't help. The limit is on Cedar's side, and it counts our calls whichever server sends them. We have to ask less often.

| Option | Verdict |
|---|---|
| Add search servers | Breaks: Cedar gets just as many calls |
| Fetch every price ahead of time, and search our own copy | Breaks: {{catalogue_books}} at {{seller_limit}} take {{crawl_days}} to go round once, so prices would be days old |
| Keep what searches fetch, and use it for ten minutes | Our pick |

Keep each offer in a **cache**: a fast store that keeps answers for a while, such as Redis, which holds its data in memory. All the search servers share it, so any of them can use what another one fetched. An offer is found by its ISBN and its seller. "We don't sell it" is kept too, since that saves a call just as well.

Each offer carries the time it was fetched. It's fresh for {{fresh_for}}, and only a fresh one saves a call, or can be called lowest. We keep it for a day all the same. When we can't ask a seller, an old price with its age is better than none.

About 7 searches in 10 are for an edition whose prices we fetched in the last ten minutes. So in {{fig:seller-load}}, the calls to Cedar fall to {{calls_after_cache}}.

It also speeds up the page. Kept offers appear at once, each with its age: "checked 3 minutes ago".

The first cost is truth. A price on the page can be ten minutes old, and the seller may have changed it since. Step 10 deals with that. And for a book nobody has searched lately, the cache does nothing.

The second cost is memory. If we asked every seller at Cedar's limit all day, the offers would take {{kept_bytes}}. So we split the store over a few Redis servers by ISBN. One read then brings back every seller's offer for a book.

On a normal evening, the calls now fit under Cedar's limit. The holiday weeks bring twice the searches.

## Step 9: Stay inside each seller's limit {#take-turns}

In the holidays, Cedar gets {{calls_surge}} from us, even with the cache. It allows {{seller_limit}}, and then blocks us for an hour. An hour with no Cedar is worse than a few searches without it.

> Think first: Searches double, and four servers each send Cedar calls. How do they stay under {{seller_limit}} between them?

Each server could count its own calls, and stop at 20. Then four servers can send 80 between them. The count has to be one count.

| Option | Verdict |
|---|---|
| Send until the seller says "too many", then slow down | Breaks: by then we're over the limit, and some sellers block us for an hour |
| Give each server a quarter of the limit | Works at a cost: a quiet server wastes its share, and the shares change whenever a server is added or lost |
| Count every call in one shared place, before it's sent | Our pick |

{{figure: bucket}}

Each seller has a **token bucket** in Redis. Tokens drip in at a steady rate, and a call must take one to go. Looking and taking are one atomic step: nothing can happen in between, so two servers can't take the same token.

Cedar's bucket fills at {{token_rate}} and holds {{bucket_size}} at most. A full bucket plus one second of dripping is twenty. So in any second, we start no more calls than Cedar allows.

A search always leaves one token behind. It's there for a call that can't wait, and step 10 makes one.

When there's no token to spare, the same step books the next free one, and tells the call how long to wait. Turns go in order, and a wait over {{turn_wait}} is refused at once.

That's where the spare seconds go. {{fig:budget}} lays out the ten: a wait for a turn, then two tries of at most {{try_max}} each. A second try takes a token too, and goes only if one is ready.

{{figure: budget}}

Why not let calls wait until Cedar has room? They arrive faster than they leave, so the line would grow all evening, past any deadline. When a turn is refused, we don't ask Cedar for this search.

The page shows Cedar's last price with its age, if we have one from the past day. If not, it says "not checked". An old price is never called the lowest.

That's the cost. At the holiday peak, at least {{short_share}} of the calls to Cedar find no token, and more when clicks and second tries use some. Most searches use kept prices, so that is at least {{short_searches}} of them all. Waiting smooths a short bump, not a busy evening.

{{figure: seller-load@take-turns}}

Cedar may still answer "too many calls", say because it has lowered its limit. The server that hears it marks Cedar's bucket as blocked, for as long as Cedar says, or for an hour. Until then the bucket gives no tokens. So no server calls Cedar, not even to test a breaker, and the page treats it as if no turn had come.

We also tell a person, since the limit we hold for Cedar must be wrong.

If Redis is down, the kept prices are gone too, and searches show fewer sellers until it's back. Each server falls back to a small bucket of its own for every seller, the split we passed over above. For Cedar it holds one token and fills at {{local_rate}}. All of them together stay within its {{seller_limit}}.

A bucket that replaces a lost one starts empty, and stays so for {{turn_wait}}, because turns booked in the old one are still being used. The cache comes back empty too, and the buckets keep that rush off the sellers.

Every price on the page is still a copy, up to ten minutes old. Asha is about to click on one.

## Step 10: Check the price again on the click {#check-on-click}

At 10:00 Birch was lowest at $11. At 10:05 Birch raised it to $15. At 10:08 Asha clicks, expecting $11.

> Think first: Asha clicks an $11 price that we fetched eight minutes ago. What should happen before she reaches Birch?

{{figure: price-changes}}

Only Birch knows today's price, and ours is a copy. Birch is the **source of truth**: the one place whose answer is right when copies disagree. So we ask it once more, at the moment it matters most.

| Option | Verdict |
|---|---|
| Send her straight to Birch | Works at a cost: no wait, but she finds the higher price there, and trusts our page less |
| Keep prices for one minute, not ten | Works at a cost: far more calls to sellers already near their limits, and a price can still change in that minute |
| Ask that one seller again on the click | Our pick |

The click goes to our server first, with the total she saw. The server skips the cache and asks Birch alone, for at most {{recheck_wait}}. One of three things happens.

{{figure: on-click}}

- The total is the same or lower, and she goes straight on to Birch.
- It's higher or gone, and she sees that before she leaves: "Birch is now $15. Acorn was $13, checked 8 minutes ago." She picks. If Birch has sold out, the page says that instead, and shows the next offer.
- No answer comes in time. She can still go on, with a note that we couldn't confirm the price. If Birch's breaker is open, or Birch has blocked us, she gets the same note at once.

The new price, or "sold out", goes into the cache for the next shopper. Another search may have saved a newer one meanwhile. So the save checks the fetch time and writes in one step, and the newer one stays.

Asking all the sellers again would be a waste. It takes seconds and hundreds of calls, when one answer decides whether she goes on.

The click takes the token that searches leave. If another click has just taken it, hers waits a moment for the next one, inside the same {{recheck_wait}}.

The cost is that short wait, and one more call. And we can't hold a price for her. Birch may change it again before she pays, and its checkout has the last word. The page never promises the $11.

## The final design {#final}

Here's the whole system.

{{figure: map}}

The adapters run inside the search servers. The picture draws them apart, to show what each does. Kept offers and buckets both live in Redis.

Two flows run through it. The first is one search on a normal evening.

{{figure: flow-search}}

1. Asha has picked the paperback. The page sends its ISBN to a search server, which starts the search's clock.
2. The server reads the kept offers for that ISBN.
3. It sends the fresh ones to the page at once.
4. It skips the sellers whose breaker is open, and hands the rest to their adapters.
5. Each adapter takes a token from its seller's bucket, or waits its turn.
6. The adapters ask those sellers at the same time, each with its own timeout and at most one second try.
7. The server saves each offer with the time it was fetched.
8. It sends each one to the page as it arrives.
9. When every seller is settled, or after {{search_close}}, the server closes the search and says how many answered.

The second is a click.

{{figure: flow-click}}

1. Asha clicks an offer. The click carries the seller, the ISBN and the total she saw.
2. The server hands it to that seller's adapter alone, and skips the cache.
3. The adapter takes the token that searches leave.
4. It asks the seller for the price now, once.
5. The server saves the answer in the cache, unless a newer one is there already.
6. The same or lower, she goes on to the seller's page. Higher or sold out, she sees that first. With no answer in time, she can go on with a note.

Here's what each part keeps.

{{figure: stores}}

A restarted search server loses its open searches, and their pages send them again. It builds its breakers and timeouts again from the next few minutes of calls.

## In the interview {#interview}

Spend your time where the interviewer will push: the ten seconds, the sellers that fail, and the sellers' limits. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what "cheapest" means, how long she waits, what the sellers allow |
| 6 | Steps 1 and 2: adapters, one offer shape, one exact edition |
| 12 | Steps 3 to 5: ask at once, close on time, show prices as they arrive |
| 8 | Steps 6 and 7: a second try, and sellers that are down |
| 9 | Steps 8 and 9: kept prices, and staying under a limit |
| 5 | Step 10: the click |

Keep two clocks apart when you talk. The deadline is for the search, and a timeout is for one try. Mixing them up is the most common slip here.

Expect a push on one of these. Each is answered under Go deeper.

- How can the lowest price be wrong?
- What if everyone searches for one book at once?
- Why don't sellers tell us when a price changes?
- What if half the sellers go slow together?
- What changes with ten times the sellers?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one search, and added a part each time it got stuck.

1. Prices that can't be compared: an adapter for each seller, and one exact edition.
2. Minutes of waiting: ask every seller at the same time.
3. A seller that never answers: close on time, and say who is missing.
4. A blank page: show each price as it comes.
5. A lost call: a short timeout, and one second try.
6. A seller that's down: stop asking, and test it now and then.
7. Too many calls to a seller: keep prices for ten minutes, and count every call.
8. A price that changed: ask once more, on the click.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### The lowest price is the likeliest to be wrong {#too-cheap}

Sort by the lowest total, and mistakes rise to the top. A price that has since gone up looks cheap. So does a wrong edition, or a total with its shipping missing.

{{figure: lowest-first}}

In {{fig:lowest-first}}, four of the five offers are right. The wrong one comes first after sorting, because it's the one that is too low. So the top offer needs more checking than the rest.

Compare it with the others. The middle total here is $13, and Gull's $6 is under half of that. So don't call it lowest yet. Show it apart, marked "we're checking this price", and ask Gull again.

If Gull still says $6, it may be a real bargain or Gull's own mistake. Then list it, with a note to check the edition and shipping there.

That rule catches only gross mistakes. Had our old copy said $9, it would have passed. So a kept price that comes out lowest always gets one more check, if a token is free. That costs one call for a search, not hundreds.

Then count how often a click finds a higher price than the page showed. That tells you if this works.

### Everyone searches one book at once {#one-book-rush}

A prize is announced, and thousands of people search for the winner in the same minute. Its prices aren't in the cache. Every one of those searches wants to ask every seller, and the buckets let a few through. The rest show "not checked" for most sellers.

One of them should ask, and the rest should share its answers. This is **request coalescing**.

{{figure: one-asks}}

The first search puts a claim on the edition in Redis, in one atomic step that only one search can win. It asks the sellers, and saves each offer as it arrives. The others see the claim, look in the cache twice a second, and pass on what lands there.

What if the server holding the claim dies? The claim runs out after two seconds unless its owner renews it. Then one of those waiting claims the edition, and asks only the sellers still missing.

A popular price shouldn't run out for everyone at the same moment either. When a search reads an offer that is nearly ten minutes old, it uses it. It also takes the claim, and asks again in the background.

### Sellers that allow very few calls {#price-files}

One seller allows two calls a second. Its bucket holds one token and fills at one a second. With no second token to leave behind, a click takes the next one, ahead of the searches. Most searches never reach this seller.

Some sellers let one call ask about fifty books. Then the adapter holds its calls for a tenth of a second, and sends the ISBNs that came in together. One token now serves many searches.

Others offer a price file each night. We load it into the kept offers, with the file's own time on every price. Such a price is over ten minutes old, so the page shows it with its age, and never calls it lowest.

We can also keep "we don't sell it" for a day, since that changes less often than a price. "Sold out" still lasts only ten minutes.

Why don't sellers send us each change as it happens? Some can. They call us when a price moves, which is a **webhook**. Then we can trust a kept price until the next call from that seller, and searches hardly need to ask.

But a message can be lost, and most sellers won't build this for us. So those kept prices still run out, only after hours instead of minutes.

In every case the check on the click stays live. It's one call for one shopper, and it catches whatever the copies missed.

### Half the sellers go slow together {#many-slow}

A bad evening on one big hosting company can slow half our sellers at once. Each call to them now takes {{try_max}} and fails. What happens to our servers?

{{figure: open-calls}}

{{fig:open-calls}} shows the calls open on one server. They about triple, to {{open_slow}}, and still fit. Two limits hold them down. Tokens limit how many calls start, and timeouts limit how long each lasts.

A seller with no limit of its own has no such bound. So every bucket gets a rate, even if we choose it. Each server also caps its open calls in total, and past that it turns a new search away with "try again in a moment".

Then the breakers open for the slow sellers, and searches close early again.

If nearly every breaker on a server opens in the same minute, the sellers are probably fine. The fault is more likely our own network. That server tells the load balancer it's unwell, and new searches go to the others.

With no searches, it has no real calls to test its breakers with. So it asks a few sellers itself, for a book each surely has, and reports well again when most of them answer. If all the servers say they're unwell, the load balancer sends searches to all of them anyway. The page then shows kept prices with their ages, and says we can't reach the sellers right now.

### A seller changes its API {#seller-changes}

Cedar renames a field. Its answers still arrive on time, and our adapter reads every one as "we don't sell it". No breaker opens, because nothing failed. Cedar is simply gone from every page.

So check the answers, not only that they came. Once an hour, ask each seller about a few books it surely has. If a price is missing, or ten times the usual, that adapter is flagged.

Watch for sudden change too. Say a seller usually has half the books, and now it has none. Assume its adapter is broken, and have someone look.

Each adapter can be turned off by itself, with a setting and no new release. The page then lists Cedar as "not checked".

Four graphs show most of the trouble:

- how many sellers answered each search;
- how long until the first price;
- how many calls found no token;
- how often the click found a higher price.

### Ten times the sellers {#ask-likely-first}

With 3,000 sellers, one search makes 3,000 calls. Our servers would need to grow tenfold, for sellers who mostly don't have the book.

{{figure: two-rounds}}

So ask in two rounds. For each kind of book, we know from past searches who had it, and who came out lowest. The first round asks the few hundred likeliest. The second starts after {{healthy_max}} and asks the rest, unless they hardly ever win for books like this one.

That leaves time for a turn and one full try. So nobody in the second round gets a second try.

A new seller has no past, so it would never be asked. So the first round also takes a few sellers at random, and a good one works its way up.

The claim shrinks again. The page now says "lowest of the sellers we asked", with a button that asks everyone.

### Other countries and currencies {#abroad}

Shipping depends on where the book goes, and so does tax. So the country becomes part of the key a kept offer is found by. A price fetched for a shopper in France says nothing about the total in Japan.

Money needs one exchange rate for the whole search. If each offer used the rate of its own second, two equal prices could sort either way. The search takes the rate once, when it starts, and every offer in it uses that. The seller's own currency stays on the page beside ours.

Used copies need their condition in the offer: "like new", or "worn". They get a list of their own. The cheapest used copy is nearly always cheaper than a new one, and it isn't the same thing.
