## The question {#question}

Thistle is an online shop. Its origin, the website that builds every page, can't keep up when a product goes viral. So we put a web cache in front of it: machines that keep copies of pages and answer from those copies.

{{figure: question}}

Here's one problem to keep in mind. We'll follow one product, a wool coat. Its description changes a few times a year, and its price or stock can change in any minute. Both are on the same page, as {{fig:coat-page}} shows.

How long may the cache keep that page? Step 4 answers it.

{{figure: coat-page}}

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Which pages are the same for everyone? | Product pages and category lists. Orders, accounts, the cart and checkout belong to one shopper. |
| How old may a page be? | A description can be a few minutes old. A price or stock level we send must never be more than {{price_max}} old. |
| Does the cached price decide what a shopper pays? | No. Checkout reads the price and the stock from the origin, and shows any difference before the shopper pays. |
| How soon must a correction show? | When staff correct a page or a price, normally within {{purge_target}}. Stock that moves with each order can wait for the limit of {{price_max}}. |
| How much traffic, and how uneven is it? | {{peak_rps}} at peak, spread over three sites. Nine in ten are public: half for pages, half for prices. One viral product can take {{viral_rps}}. |
| How many pages are popular? | About {{hot_pages}}, counting each language. The rest are opened now and then. |
| What if the origin is slow or down? | Keep showing descriptions, even if they get older than usual. Never show an old price as if it were current. |

So the cache serves popular public pages, keeps a crowd off the origin, and clears a page when staff ask. It never shows one shopper's page to another, and never sends a price past its limit. It survives losing one machine at the evening peak.

Photos and video are carried by a content delivery network, servers near each shopper. We're also not choosing which site a shopper reaches, or caching pages made for one shopper.

## The numbers that matter {#numbers}

At peak, {{peak_rps}} arrive. Nine in ten are public, and we'll plan for nine in ten of those to be answered from a copy. That's for pages and prices together: prices are kept for less time, so they hit less often. The other public requests, and every private one, still reach the origin: {{origin_rps}}.

Private traffic is {{private_rps}} of that, and no cache rule removes it. Halve the misses, and the origin still gets {{half_misses_rps}}. So it stays large, and the cache keeps its load steady.

Two more numbers decide the design. The popular pages take {{hot_bytes}}, more than one machine can hold. And one viral product, at {{viral_rps}}, can land on the origin the moment its copy is missing.

{{all-numbers}}

## Step 1: Keep a copy of the coat's page {#keep-copy}

Every shopper who opens the coat makes the origin build the same page again. Each build takes {{render_s}} of work.

> Think first: The origin builds the same coat page for every shopper. What's the least we can put in front of it?

Put a cache between the browsers and the origin. It keeps each answer in memory, under the page's URL. {{fig:hit-and-miss}} follows two shoppers, Lena and Omar.

{{figure: hit-and-miss}}

1. Lena asks for the coat. The cache has no copy, so this is a **miss**.
2. The cache asks the origin, which builds the page.
3. The page comes back, and the cache keeps a copy.
4. The cache sends the page on to Lena.
5. Omar asks for the same URL a minute later.
6. The cache has a copy, so this is a **hit**. The origin does nothing.

A copy can't stay for good, or a corrected description would never show. So each copy has a **time to live**: how long it may be used before it must be fetched again. We'll start with {{page_life}}. After that the cache throws the copy away, and the next request is a miss.

The cost: a page can be {{page_life}} old, and the first shopper after a copy runs out waits for the origin.

Two things are still wrong. The coat's price sits inside the page, so it can be just as old. And the cache keeps every answer, whoever it was made for. That one is worse, so we fix it first.

## Step 2: Decide which answers may be shared {#what-to-share}

Lena opens `/orders`, and the cache keeps the answer under that URL. Omar opens `/orders` a minute later, and sees Lena's orders and her address.

> Think first: Lena opens her orders, then Omar opens his. Both use the URL `/orders`. What should the cache do?

A site knows who is asking by a **cookie**, a small note the browser sends with each request.

| Option | Verdict |
|---|---|
| Keep every answer that succeeds | Breaks: Omar sees Lena's orders |
| Skip the cache for any request with a cookie | Breaks: nearly every browser sends one, so nearly nothing is answered from a copy |
| List the public routes, and check the answer too | Our pick |

An answer is shared only when two checks agree. The first looks at the request.

A load balancer now stands in front of the cache: the machine every request reaches first, which passes it on. It holds a short list of public routes, product pages and category lists. Everything else goes straight to the origin and is never kept.

We list the public routes, not the private ones. A page someone forgets to list is then slow, not shared.

On a public route, the load balancer also removes the cookies. The origin then builds the page that everyone gets.

The second check looks at the answer. A header is a labelled note sent along with a request or an answer. The origin puts a **Cache-Control** header on each answer, to say who may keep it and for how long. `no-store` means nobody may.

```text
the coat's page        Cache-Control: public
Lena's orders          Cache-Control: private, no-store
```

The cache keeps an answer only if it succeeded, its Cache-Control says `public`, and it sets no cookie. An answer that sets one was made for one shopper.

{{figure: two-checks}}

The first check stops private pages. The second stops a mistake in the origin, such as a listed page that starts to set a cookie. A greeting or the cart's count is fetched by a script in the page, as a private request of its own.

The cost: a new kind of page isn't cached until someone lists its route. And private traffic, {{private_rps}}, all goes to the origin.

The coat's page is safe to share. But shoppers ask for it in many ways, and don't all want the same page.

## Step 3: Give each version of a page one key {#cache-key}

Lena opens the coat from a link in a mail, and Omar from a social one. Chloé opens it in French, and then Ben opens it in English. Stored under the full URL, this goes wrong twice.

> Think first: Four people open the coat, from different links and in two languages. How many copies should there be, and what names them?

{{figure: four-requests@full-url}}

Lena and Omar want the same English page, but `?from=mail` and `?from=social` make two URLs, so it's kept twice. Chloé and Ben both ask for the plain URL. Her request comes first, so the French page is kept there, and Ben gets it too. The language travels in a header, not in the URL.

The name a copy is stored under is its **cache key**. Build it from a list of the things that may change the page:

- the site's host name and the path;
- the few query values that matter, such as the page number of a list;
- the language, narrowed to the ones Thistle has.

{{figure: four-requests@path-and-language}}

Now there are two copies. Lena, Omar and Ben share the English one, and Chloé has the French one.

Everything outside the key is dropped from the request to the origin too. Suppose we passed on a header that isn't in the key. Someone sends an odd host name in it, and the origin uses that name in the page's links. That page is then kept, and shown to everyone.

Putting every header in the key would be safe, but browsers differ in some header nearly every time. A copy would hardly ever be used again.

So the list is a trade. Each value we add splits the copies, and fewer requests are hits. A value we forget gives everyone the same page, even where it should differ. So the list is reviewed like code.

Each page now has the right copies. But we still keep the coat's price as long as its description.

## Step 4: Keep the page for minutes and the price for seconds {#split-price}

This is the problem from the start. A page kept for {{page_life}} can show a price that old, and we promised {{price_max}}.

> Think first: The coat's description changes a few times a year, and its price in any minute. How long do we keep the page?

| Option | Verdict |
|---|---|
| Keep the whole page for {{page_life}} | Breaks: the price can be that old too |
| Keep the whole page for {{price_max}} | Works at a cost: the origin builds the same descriptions up to ten times as often |
| Two answers, put together by the cache | Works at a cost: one request for the browser, but the page waits until the price is there |
| Two answers, and the browser asks for the price | Our pick |

Keeping the whole page for {{price_max}} is tempting. But one site's cache can hold {{hot_pages}}, so it could ask for up to {{whole_page_renewals}}, each a full build. With pages kept for {{page_life}}, it's {{page_renewals}} at most.

So serve two answers, each with its own key and its own life. The page holds the name, the description and the layout, and is kept for {{page_life}}. The price and the stock become a **fragment**: a small part of the page that is fetched and kept on its own. It's never sent once it's {{price_max}} old.

{{figure: two-lives}}

The page's script asks for the price when the page opens. A category list does the same, with one fragment for all its prices. Prices run out sooner, so they're most of what the cache fetches. Each is one small read, not a page build.

Two details make the limit true:

- Where the price is read. The origin's database has a main copy that takes every write, and other copies that follow it for reads, sometimes a little behind. Prices are always read from the main one. So it's split into parts, each holding some of the products, and sized for those reads.
- When its age starts. The cache counts from the moment it asked the origin, on its own clock. So the price can only be younger than we think.

The cost is a second request for each product page, and a price that appears a moment after the page. If no price young enough can be had, the page says "price unavailable, try again". It never shows an old one.

But every {{page_life}}, the cache still throws away a page that almost certainly hasn't changed, and has it built again.

## Step 5: Renew a page without building it again {#ask-if-changed}

One site's cache, full of popular pages, makes up to {{page_checks_day}}. Thistle's staff make {{changes_day}}. So nearly every renewal brings back the page we already had.

> Think first: The coat's copy has reached the end of its life, and the page probably hasn't changed. Must the origin build it again?

No. When its life ends, stop showing the copy, but keep it. Then ask the origin: has it changed since this one?

That needs a name for "this one". With every page, the origin sends an **entity tag**, or ETag: a short label for one version of a page. The cache sends the label back when it asks.

```text
GET /p/wool-coat
If-None-Match: "7-31"        the label we hold

304 Not Modified             nothing has changed, and no page is sent
```

The label must be something the origin can look up, or it would have to build the page to compare. So every product has a version number, which goes up each time staff change it. The coat is at version 7, and the page's template, the layout that all product pages share, is at 31. The label is those two numbers.

{{figure: not-modified}}

1. The coat's copy has ended its life. The cache asks, and sends the label it holds.
2. The origin reads the coat's version from the main database. It's still 7.
3. The labels match, so the origin answers "not modified". The copy starts a new life, counted from when we asked.
4. Later, the cache asks again. By then, the coat has been corrected.
5. The version is now 8, so the origin reads the coat and builds the page.
6. The cache keeps the new page, and its new label.

The version must come from the main database, and a changed page is built from data at least that new. A copy of the database that lags could otherwise pass an old page off as current.

A category list shows many products, so it has a number of its own. Saving any product on it raises that number too.

What's left is a trip to the origin and one small read. The price gains nothing from this. It's tiny, and stock moves without a new version, so it's always fetched whole.

We've drawn the cache as one box. The pages worth keeping don't fit in one.

## Step 6: Fit the popular pages in memory {#hot-pages}

The popular pages, {{hot_pages}} of about {{page_bytes}} each, take {{hot_bytes}}. One machine has {{machine_memory}}.

> Think first: The popular pages take {{hot_bytes}}, and a machine has {{machine_memory}}. How should a site's machines share them?

Suppose any machine took any request, and kept what it saw. The best sellers would soon be on all of them. The group would hold little more than one machine does.

{{figure: one-home@any-machine}}

So give each key one home. The load balancer builds the key, and runs it through a hash, a function that turns any text into a number. The number picks the machine.

{{figure: one-home@one-each}}

The easy way to pick is to divide the hash by the number of machines and take the remainder. It spreads the keys well, until a machine is lost. Then the count changes, and nearly every key gets a new home at once. **Consistent hashing** avoids that: when a machine is lost, only its own keys move, and the others share them.

How many machines? Work out each thing a site could run out of, as {{fig:what-decides}} shows.

{{figure: what-decides}}

Memory decides. A machine fills {{fill_share}} of its memory with copies, and keeps the rest for requests and its own records. So the popular pages need {{memory_machines}}. We add a spare, since one can be lost at the peak: {{site_machines}} at each site.

Keeping the less popular pages on fast local disks would be cheaper and a little slower. The requests alone would still need {{request_machines}}.

A full machine drops the copy that was asked for longest ago. Go deeper says when that goes wrong.

One home has a price: every request for the coat lands on one machine. Here that's fine. Even {{viral_rps}} is a fraction of the {{machine_rps}} one machine answers. A busier key would be kept on two or three, picked at random.

When a machine dies, its pages must be fetched again. At worst, every request it used to answer reaches the origin: {{lost_machine_rps}}, about a tenth more than usual. That fades as the popular pages come back. But what if the missing page is the coat's, on the night it goes viral?

## Step 7: Fetch a missing page once {#fetch-once}

The coat goes viral, at {{viral_rps}}, and its copy has just gone. The part of the database that holds the coat can serve {{product_rps}}.

> Think first: The coat goes viral, and its copy has just gone. What should the origin see?

Every request is a miss until the first answer is back, and a build takes {{render_s}}. So {{viral_renders}} are under way at the same time, all of the same page.

{{figure: crowd@everyone}}

Let one request fetch, and let the others wait for its answer. This is **request coalescing**.

It's simple here, because the coat's key has one home at each site. That machine notes "being fetched" beside the key in its own memory. Any request that finds the note waits. When the page arrives, everyone waiting gets it.

{{figure: crowd@one-fetch}}

The origin now sees one fetch from each site, three in all, however big the crowd is.

What if that one fetch never comes back? Waiting requests would pile up until the machine is full. So the fetch and everyone waiting for it give up after {{wait_max}}.

By then at most {{waiting_max}} are waiting for the coat, even if one site gets the whole crowd. A machine can hold {{waiting_cap}} in all, whatever page they want. Past that, a new one isn't made to wait.

Those who gave up, or couldn't wait, get a "busy, try again" page, which reloads by itself after a short random pause. The machine then leaves that page alone for one second before it tries again. Requests in that second get the "busy" page at once.

Giving copies slightly different lives is a common answer. It stops many pages from ending together, but doesn't help one page with a crowd.

The cost: if that one fetch is slow, everyone is slow. If the machine dies halfway, its waiting shoppers must reload, and the key's new home fetches once more.

A crowd now costs the origin one fetch a site. But each time the coat's copy ends its life, that whole crowd still stands and waits.

## Step 8: Renew popular copies before anyone waits {#renew-early}

Every {{page_life}}, the coat's page ends its life, and thousands of shoppers wait for one fetch. The price does this every {{price_max}}. If the origin is slow at that moment, they all get the "busy" page.

> Think first: Everyone reading the coat waits each time its copy ends its life. How can we renew it without making them wait?

Give each copy two times instead of one: when to start renewing it, and when to stop showing it. Between the two, a request gets the copy at once. The first such request also starts a fetch in the background. This is **stale-while-revalidate**.

{{figure: two-times}}

The page is renewed from {{page_life}}, and may be shown until {{page_max}}. A description that's a minute older does no harm.

The price is different, since it can't be shown past its limit. So its renewal starts before the limit: from {{price_early}}, with {{price_max}} as the end.

Say the coat's price was asked for at 12:00:00. At 12:00:24, a request gets that price at once, and starts a fetch behind it. The new price is in memory a fifth of a second later, and nobody waited. If a fetch fails, there's time to try again before the limit.

Now say the origin is down. The old price is sent until 12:00:30, and from then on the page says "price unavailable". The description stays up until it's {{page_max}} old. Go deeper covers a longer outage.

A request starts each renewal, not a timer, so pages that nobody reads aren't renewed.

The cost: a page can now be {{page_max}} old, and prices are fetched more often. A page that nobody opens in its last minute still runs out, and its next shopper waits.

Now Nadia, who works at Thistle, corrects the coat. The old page can stay up for {{page_max}}, and she can do nothing about it.

## Step 9: Clear every page that shows the coat {#purge-tags}

Nadia changes the coat's description, and lowers its price from 120 to 90. She wants the old ones gone in seconds. They could stay for {{page_max}} and {{price_max}}.

> Think first: Nadia corrects the coat. Its details are on several pages, in two languages. How do we clear them all, and nothing else?

A message that tells the cache to drop a copy is a purge. We could purge the coat's URL. But the French page, the price and the list of coats each have their own key, and they'd stay. We could clear everything, but then millions of pages are fetched again for one coat.

So name the thing that changed, not the URLs that show it. The origin puts **cache tags** on each answer: the names of the things it shows.

```text
/p/wool-coat           Cache-Tag: wool-coat
/price/wool-coat       Cache-Tag: wool-coat
/c/coats               Cache-Tag: wool-coat, rain-coat, …
```

When Nadia saves, the origin sends one message to every machine at every site: purge "wool-coat". Each machine keeps an index from a tag to its copies, and drops the ones listed.

{{figure: tagged-copies@before}}

{{figure: tagged-copies@after}}

{{fig:tagged-copies}} shows five copies on three machines. Four carry the coat's tag, and they go. The scarf's page stays.

The order matters. The origin saves the change first, and sends the purge after. A purge sent before the save would clear the copies, and the next request would fetch the old page again.

After the purge, the next request for the coat is a miss. If the coat is viral, a crowd is right behind it, and step 7 keeps that to one fetch a site.

A purge can't reach a page that's already in a browser. So we tell browsers to check with us before they show a page they kept. Only our own cache answers from a copy without asking. A tab left open still shows the old price until it's reloaded. Checkout reads the real one, and shows the difference.

Stock that moves with each order sends no purge. There are far too many orders, and the limit of {{price_max}} covers them.

A purge clears what a machine holds at that moment. What about a page that's still on its way?

## Step 10: Stop a late answer bringing the old page back {#late-answer}

At noon, Frankfurt asks for the coat's page, and the origin reads version 7. A moment later, Nadia saves version 8. The purge reaches Frankfurt first, and finds nothing to clear. Then the page built from version 7 arrives, and is kept.

> Think first: The purge finds nothing to clear, and then the old page arrives. How can the machine tell that it's old?

{{figure: late-page}}

The time it arrived is no help: the old page comes last, so it looks newest. The ETag is no help either. A cache may only test whether two labels are the same. What's inside a label is the origin's business.

So give the machine something it may compare: the product's version number. It goes in two places. The purge now says "wool-coat, version 8". And the tag on every answer says which version of the coat it was built from.

Each machine remembers the highest version it has been told for a tag. An answer built from a lower one isn't kept, or shown to anyone.

{{figure: version-check}}

1. The machine asks, and the origin reads version 7.
2. Nadia saves version 8.
3. The purge arrives. There's no copy to drop, but the machine notes "wool-coat, 8".
4. The page from version 7 arrives. 7 is less than 8, so it's refused.
5. The machine asks again. The save came before the purge, so the main database now says 8.
6. The page from version 8 arrives, and is kept.

Checking the version and storing the page must be one step, under one lock. Otherwise a purge could slip in between them. A "not modified" for version 7 that lands after the purge is refused in the same way.

The cost is a small list of versions in each machine, one for each product changed lately. An entry is kept for {{page_max}}, far longer than any fetch. And shoppers waiting for that page wait for a second fetch, inside the same {{wait_max}}, or get the "busy" page.

All of this works for a machine that hears the purge.

## Step 11: Reach a machine that missed the purge {#missed-purge}

One day, purges can't reach Frankfurt for ten minutes. It still serves shoppers, and still reaches the origin. Or the origin saves Nadia's change, and crashes before it sends the purge. Either way, nobody clears the old copies.

> Think first: Frankfurt hears no purges for ten minutes, and keeps serving. What can its shoppers see, and how does it catch up?

| Option | Verdict |
|---|---|
| Send the purge once | Breaks: a lost message leaves the old page up, and nobody knows |
| Stop a site that can't hear purges | Works at a cost: a nearby site must take all its shoppers, over a page a few minutes old |
| Save the purge with the change, and resend until confirmed | Our pick |

In step 9, the origin sent the purge itself. Now it saves the purge with the change, in one transaction: a group of writes that are all saved, or none is. The purge is a row in an **outbox**, a table of messages still to be sent.

A small worker, the relay, reads new rows and sends each to every machine. It sends again until each one confirms.

{{figure: resend}}

1. The origin saves version 8 of the coat and the purge, in one transaction.
2. The relay reads the new row.
3. It sends the purge to Virginia, which confirms.
4. It sends the purge to Frankfurt, and no answer comes.
5. It sends it again, until Frankfurt can hear.
6. Frankfurt drops what's left of the old copies, and confirms.

A repeat does no harm, because a machine drops only copies older than the version named.

How wrong can Frankfurt be until then? Every answer asked for after the save is right, because the origin reads prices and versions from the main database. An older copy lives only until its own limit. So while the origin answers, a price is wrong for at most {{price_max}} after the save, and a page for at most {{page_max}}.

{{figure: deaf-site}}

So the purge makes a correction quick, normally within {{purge_target}}, and the two lives limit how long a missed one can last. The relay can even stop trying after {{page_max}}. By then, every copy from before the save has run out by itself.

The cost is a list of which machine confirmed what, and an alarm. When the oldest unconfirmed purge passes {{purge_target}}, someone on call is told. The alarm reads the outbox, so it also goes off when the relay itself has stopped. It then starts a second relay, and if both send, a repeat does no harm.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Lena opening the coat on a normal evening.

{{figure: flow-read}}

1. Lena's browser asks the Frankfurt site for the coat's page.
2. The load balancer sees a public route, builds the key from the path and the language, and passes the request to that key's machine.
3. The machine has a copy still in its normal life, and sends it from memory.
4. The page's script asks for the coat's price, which has a key and a machine of its own.
5. That price is past {{price_early}} but under {{price_max}}, so Lena gets it at once.
6. In the background, the machine fetches a new price from the origin and keeps it.
7. When Lena checks out, the request goes straight to the origin, which reads the price and the stock itself.

The second is Nadia correcting the coat.

{{figure: flow-change}}

1. Nadia saves the new description and the new price.
2. The origin writes version 8 and a purge row in one transaction.
3. The relay reads the row.
4. It sends the purge to every machine at the three sites. Each notes version 8, drops its older copies and confirms.
5. The next request for the coat misses, and one request a site fetches the page while the others wait.
6. The answer is built from version 8, so the machine keeps it and answers everyone waiting.

Here's what each part stores.

{{figure: stores}}

A cache machine that restarts has lost all it held, and fetches again. The products and the outbox are safe in the origin's database.

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 6 | Scope, and what still reaches the origin |
| 9 | Steps 1 to 3: a cache, what may be shared, the key |
| 9 | Steps 4 to 6: two lives, renewals, many machines |
| 8 | Steps 7 and 8: the crowd, and renewing before anyone waits |
| 13 | Steps 9 to 11: clearing a change, the late answer, the missed purge |

Say the price's limit early, and keep coming back to it. Most of the design is there to keep it true.

Expect a push on one of these. Each is answered under Go deeper.

- You add a second cache in front of the origin. How old can a price be now?
- The last coat sells. What does the next shopper see?
- A site comes back empty at the peak. What does the origin see?
- The origin is down for an hour. What still works?
- How would you prove that no price is sent past its limit?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one copy, the coat's page, and fixed each moment where a plain cache does something wrong.

1. The same page built for everyone: keep a copy, for a limited time.
2. A page made for one shopper: check the request, and check the answer.
3. The same page under many names: one key, built from what may change it.
4. A slow description beside a fast price: two answers, each with its own life.
5. A page that hasn't changed: ask by its label, and don't build it.
6. More pages than one machine holds: many machines, and one home for each key.
7. A crowd at a missing page: one fetches, and the rest wait.
8. A crowd at a copy that runs out: renew it early, in the background.
9. A correction: purge by what changed, after it's saved.
10. An old page that arrives late: compare versions before keeping it.
11. A purge that gets lost: save it with the change, resend it, and let the lives set the limit.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

Read these once the core makes sense.

### A shared cache in front of the origin {#shared-layer}

Each site misses on its own, so the origin can be asked for the same page three times. One more cache, which all three sites ask on a miss, removes most of those repeats.

If half of the sites' misses are hits there, the origin gets {{half_misses_rps}} instead of {{origin_rps}}, about a quarter fewer. The private requests are untouched. So add it only when misses are what hurts.

It also brings two traps. The first is a price's age. The shared cache holds a price for 20 seconds, then a site asks for it. If the site starts counting from zero, that price can be shown for {{price_max}} more.

{{figure: age-restart}}

The fix is the **Age header**. It says how many seconds an answer has already spent in caches. The site starts its count there, not at zero, so the limit holds from end to end.

The second trap is the order of a purge. If a site is cleared first, it can fetch the old page again from the shared cache. So the relay clears the shared cache first, then the sites. A site that still gets an old version asks the origin directly.

### A public route that answers with a private page {#private-answer}

A release makes product pages set a cookie by mistake. Step 2's second check refuses to keep them, so nobody sees another shopper's page. But a crowd is waiting on that one fetch, and only the request that asked may have its answer.

If the rest went one at a time, most would run out of time. So the machine notes "don't share" for that key, for a few seconds. Until then, requests go to the origin without waiting for each other, up to a fixed number at once. The rest get the "busy" page.

What if the page holds a shopper's name, and the origin still marks it `public`? We removed the cookies, so that takes a bug inside the origin, such as answering from data it kept for the last shopper. Neither check can tell.

So test the origin before each release. Open private pages as a made-up shopper, then ask for every public route without a cookie. If that shopper's name comes back, stop the release.

If a private page does get out, purge it at once, find who was shown it, and tell its owner.

### Copies in browsers, and tabs left open {#open-tab}

The origin's header is written for our cache. For browsers, we write another: keep this page, but check with us before you show it. The browser sends the ETag it holds, and our cache usually answers "not modified" from memory. So a reload is quick, and a purge still works.

Nothing can recall a page that's already on a screen. The page's script asks for the price again when a tab comes back into view. Until then, the shopper may see an old price: our limit is on what we send.

Say the last coat sells at noon. For up to {{price_max}} the page may still say "1 left". Checkout reads the stock from the main database, takes one only if there's one to take, and tells the next shopper it has just sold out. So the cache can disappoint someone, but it can't sell the same coat twice.

### What to drop when memory is full {#full-memory}

A search robot opens every page in the shop, once each. If we drop the copy that was asked for longest ago, popular pages are pushed out by pages nobody will ask for again.

{{figure: scan-pushes-out@let-all-in}}

So make a new page earn its place. The machine keeps a small, rough count of how often each key was asked for lately. A new page is let in only if it's been asked for more often than the one it would replace.

{{figure: scan-pushes-out@compare-first}}

Count bytes, not copies, or a few huge pages can fill a machine. An answer over {{answer_max}} is passed on and never kept.

Someone may also flood us with made-up product URLs. Each is a new key, so each is a miss. So the load balancer limits how many requests one address may send, and the origin checks product ids against a list in its memory before it reads the database.

### A site that comes back empty, or goes away {#empty-site}

Frankfurt loses power and comes back with empty machines. Every public request there is now a miss. At the peak, the origin could see up to {{empty_rps}} instead of {{origin_rps}}, and slow down for everyone.

{{figure: refill}}

So put a cap on how many fetches a site may send, at about twice its normal number: {{fetch_cap}}. Popular pages and prices go first, and requests over the cap get the "busy" page. Send shoppers back a little at a time too, while the other two sites carry the rest.

Can two sites carry everything? Each of their machines would answer {{lost_site_rps}}, and one can take {{machine_rps}}. So yes, with room for a viral product on top.

### The origin is down for an hour {#origin-down}

Within {{price_max}}, no price is young enough, and pages say "price unavailable". Descriptions last until {{page_max}}, and then they'd go too.

A shop with descriptions is better than an error page. So the origin's header may allow **stale-if-error**: when a renewal fails, the old copy may be shown for longer, here until it's {{outage_max}} old. Prices never get this.

Everything else needs the origin. A page with no copy, the cart, orders and accounts all show "try again soon", and checkout is closed.

This gives up the limit of {{page_max}}, for descriptions only. Say Nadia saves a correction, and the origin fails before the relay sends the purge. No machine knows it missed one, so the old description can stay for up to {{outage_max}}. We accept that, because the other choice is no page at all.

When the origin is back, the next renewal or the purge puts it right. So the relay must keep trying for {{outage_max}}, not only for {{page_max}}.

Errors are never kept as if they were pages, or one bad second at the origin would become minutes of errors.

When the origin returns, every price is missing at once. Each site's cap on fetches, and one fetch for each key, keep that from knocking the origin over again.

### A change that touches every page {#wide-purge}

Thistle changes the template that all product pages share. A purge for it would drop millions of copies at once, and the origin would be asked for all of them again.

Usually there's no hurry. The template's number is part of each ETag, so every page picks up the new one when it's next renewed. Within {{page_max}}, all of them have it, and the load is spread out.

If it can't wait, use step 10's rule. Every product page also carries the tag "product page", with the version of the template that built it. Once every origin server has the new template, send one purge: "product page, version 32".

Each machine notes the 32. A page built from 31 is refused if it arrives late. If it's already kept, it counts as gone when it's next looked up, so nothing has to be searched.

A repeat changes nothing, because the purge names a version. There are few templates, so a machine keeps these numbers for as long as it runs.

The cap on fetches protects the origin, and requests over it get the "busy" page.

### What to watch, and what breaks first {#what-to-watch}

Plant a test product whose price changes every minute, on a known schedule. A small program asks every site for it, all day, and compares the answers with the schedule. That measures the real delay, purge and all.

Then record the age of every price as it's sent. If the oldest goes over {{price_max}}, that's a bug, not a slow day.

| Watch | What it means when it moves |
|---|---|
| The oldest unconfirmed purge | A machine, a site or the relay has stopped hearing |
| Fetches at the origin, by route | A route has lost its hits, often after a change to its key |
| Requests waiting for a fetch | The origin is getting slow, before anything fails |

The first thing to break is usually the origin, on private traffic the cache never sees. Test its limit on its own.
