## The question {#question}

A shop's site has a cart. Shoppers put things in it, change their minds, and see a running total. They often start on a phone and finish on a laptop, days later. Design the cart.

{{figure: question}}

We'll follow one shopper, Lena, from Monday to Thursday.

Here's one problem to keep in mind. On Tuesday, her phone adds a notebook at the same moment as her laptop removes some tea. Each device saves what it thinks the cart is now. What's left in it? Step 4 answers that.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Can someone fill a cart without logging in? | Yes, and it should be there when they come back. At login, it joins the cart on their account. |
| Does putting an item in the cart hold it, or its price? | No. But tell the shopper when either has changed. |
| What's in the running total? | The items at today's prices. Discounts, tax and delivery are added at checkout, by other teams. |
| If I change the cart on my phone, when must my laptop show it? | The next time I look. It needn't change while I watch. |
| How many people use it? | {{shoppers_day}}, and a few sale days a year that are far busier. |

So we're building a cart that lives on past a closed browser, a total that's always true, and a warning when a price or the stock has changed. We also check everything once more at checkout.

Two rules sit above the rest. A change the shopper saw accepted is never undone by another device, or by a tap that was sent twice. And a cart must cost next to nothing, because most carts are never bought.

We're not building payment, discounts, tax, delivery, or a cart that several people share.

## The numbers that matter {#numbers}

On an ordinary day, one database saves every change with ease. So the first nine steps are about being right, and have almost no numbers. Three numbers decide the last three steps.

- **{{price_lookups_peak}}** at a sale day's peak, because every total needs a price for every line. This decides whether each one can ask the shop's catalog.
- **{{changes_peak}}** at the same peak. This decides whether one database can save them all.
- **{{idle_year_bytes}}** for a year of carts from shoppers who never log in. This decides whether those carts are worth keeping.

{{all-numbers}}

## Step 1: Keep a cart after the browser closes {#one-cart}

On Monday, Lena puts a lamp and two mugs in her cart on her phone. She hasn't logged in. She closes the browser, and the cart must be there when she comes back.

> Think first: Lena isn't logged in. Where do we keep her cart so it's still there tomorrow?

{{fig:cart-places}} shows three places it could live.

{{figure: cart-places}}

| Option | Verdict |
|---|---|
| Keep the list in the page | Breaks: it goes when the browser closes |
| Keep the list in the browser's own storage | Works at a cost: it survives a close, and could join her account at login. Until then our servers never see it, so nothing can check its prices or stock, and the browser may clear it |
| Keep it in our database | Our pick |

The browser's own storage is a fair answer. To warn a guest about prices, though, her phone must send us the whole list each time. In our database, every cart is kept and checked in one way, logged in or not. Step 12 deals with the forgotten ones.

But which cart is hers? On her first add, not her first visit, a **cart service**, a small group of our servers, makes a cart with a long random id. It saves the cart in a database, and gives the id to her browser in a **cookie**: a small value that the browser keeps, and sends back with every request.

One record holds the whole cart, because a cart is short and is always read whole. It's a list of lines, each a product and a quantity.

```json
{
  "id": "q8Zr...",
  "lines": [
    {"product": "lamp", "quantity": 1},
    {"product": "mug",  "quantity": 2}
  ]
}
```

The cost: every add is now a request to us. Whoever holds the cookie holds the cart, so the id must be too long to guess. And a cart holds at most {{max_lines}}, so one record stays small.

The cart has products and quantities, and no total yet.

## Step 2: Show a total that stays true {#total}

A lamp at $40 and two mugs at $12 come to $64. We could save that number next to the lines. But one night the shop will move the mug from $12 to $15. Then the saved $64 is wrong, because the same items cost $70.

> Think first: Should we save the cart's total next to its lines?

{{figure: total-two-ways}}

Nobody edited the cart in {{fig:total-two-ways}}, so nothing told us to change the total. That's why we never save it. We save what Lena chose, and work the total out each time the cart is read. Data worked out from other data is **derived data**.

The prices come from the **catalog**, the shop's own list of products and prices. The cart service asks it for each line's price, multiplies by the quantity, and adds up. We keep prices as whole cents, 1200 for $12, because a computer's sums with fractions of a dollar can end up a cent off. Every change to the cart replies with the whole cart and its new total.

Why not let the phone add it up? A page opened yesterday would add up yesterday's prices, and show a total the shop no longer charges.

The cost: every look at a cart now asks for a price for each line. For one cart that's nothing. Step 10 comes back to it.

The total is right, on one phone. Her laptop has no such cart.

## Step 3: Carry the cart to the laptop {#log-in}

That night Lena opens her laptop, where she's logged in. It shows one mug and some tea, saved on her account last week. The lamp and the two mugs are on her phone, under a cookie that the laptop doesn't have.

> Think first: The phone's cart has a lamp and two mugs. The account's has one mug and tea. She logs in on the phone. What should she see?

First, give each account one cart, and find it by the account's id. Every device that's logged in then reads the same cart.

The cart on her phone is a **guest cart**: it belongs to a cookie, and to no account. When she logs in on the phone, we join it to the account's cart.

| How to join them | Verdict |
|---|---|
| Keep only the newer cart | Breaks: the tea she saved last week is gone, and nobody told her |
| Add the quantities up | Works at a cost: one mug and two mugs make three, though she may have picked the same mugs twice |
| Keep every product, at the larger quantity | Our pick |

{{figure: join-carts}}

In {{fig:join-carts}}, the lamp and the tea are each in one cart, so both stay. The mug is in both, and two is more than one. Together that's 40 + 24 + 8 = $72.

Then the guest cart is deleted, and the phone uses the account's cart too. If she logs out, the phone shows an empty cart, not the account's.

Two full carts can join into one that's over {{max_lines}}. It keeps every line, and refuses new products until she's back under.

The larger quantity is a guess. If Lena wanted one more mug on top of two, she has to add it. We'd rather ask for one more tap than sell her a mug she didn't want. So the page says "We joined your two carts", and she can fix what we got wrong.

Her phone and her laptop now share one cart. So both can change it, even at the same moment.

## Step 4: Take edits from two devices at once {#two-devices}

On Tuesday, the phone adds a notebook while the laptop removes the tea. Each request reads the cart, changes its own copy, and saves it whole. {{fig:lost-notebook}} shows what's left.

> Think first: The phone adds a notebook while the laptop removes the tea. How do we make sure both changes stay?

{{figure: lost-notebook}}

The laptop's save lands last, and its copy never had a notebook. So the notebook is gone, though Lena's phone told her it was added.

The fix is to notice that the cart moved. Give the cart a version number that goes up by one with every save. A request reads the cart and its version, makes its change, and saves on a condition: only if the version is still the one I read. The database checks and saves in one step, so nothing can slip in between.

If someone got there first, the save is refused. The cart service then reads the cart again, and makes the same change to the newer one. This is **optimistic locking**: nobody waits, and whoever saves second tries again.

{{figure: both-kept}}

In {{fig:both-kept}}, both read version 7. The phone saves version 8, with the notebook. The laptop's save is refused, so the cart service reads version 8, takes out the tea, and saves version 9.

That's a lamp, two mugs and a notebook: 40 + 24 + 5 = $69. Both changes are in, and Lena wasn't asked anything.

It works because a device sends its change, "remove the tea", and never the whole cart on its screen. A cart without tea could mean that she removed it, or that this device never saw it.

| Option | Verdict |
|---|---|
| Lock the cart's record during each edit | Works at a cost: right too, but each edit takes a lock even when nobody else is there |
| One row for each line, instead of one record | Works at a cost: edits to different products no longer collide. But a join or a checkout must read all of its rows as they stood at one moment, which takes a lock or a version again |
| Save only if the version is unchanged, or try again | Our pick |

What if both devices touch the same line? The changes apply in the order they're saved. If the laptop removes the mugs and the phone then adds one, she has one mug. If she types a quantity of four, it's four. Every reply shows the cart after the change.

The cost is one more read and save after a refusal, and one shopper rarely collides with herself. After three refusals in a row, the cart service gives up, and the phone sends the tap again.

But the phone sends a tap again whenever it isn't sure. What if the first one did arrive?

## Step 5: Count a tap once, however often it's sent {#sent-twice}

On Wednesday, on a train, Lena taps to add one more mug. We save three mugs, but the reply is lost in a tunnel. The phone sends the tap again, and now she has four.

> Think first: The phone got no reply to "add one mug". It can't tell whether we got it. What should it do?

It should send the tap again, because the first one may never have reached us. So we have to recognise it.

The phone gives every tap its own id, and uses the same id each time it tries again. The cart's record keeps the ids of its recent changes.

Before making a change, the cart service looks for the tap's id there. If it finds it, the change was made already, and it only replies with the cart as it is. An id like this is an **idempotency key**: it makes a repeat harmless.

{{figure: resent-tap}}

The first try in {{fig:resent-tap}} saves the third mug and the id K4 together. The second try finds K4, so she still has three. That's $81: a lamp, three mugs and a notebook.

It looks again each time a save is refused. Two copies of one tap can run at the same moment, and both miss the id at first. The second one's save is refused, since the version moved. It reads the cart again, finds K4, and adds nothing.

The id must be saved in the same save as the change. Save it before, and a crash in between loses the mug, because the retry finds the id and does nothing. Save it after, and a crash adds a mug twice. The cart is one record, so one save holds both.

Could the phone send "make it three" instead of "add one"? Twice in a row, that's harmless. But say the laptop then sets it to one. If a late copy of "make it three" arrives after that, she has three again.

The list of ids needs an end. The phone stops trying after {{resend_time}}. We keep each id for {{id_keep_time}}, and at most the last {{id_cap}}, far more than anyone taps while a phone is still trying.

What does Lena see when the phone gives up? It can't say "not saved", since perhaps only the replies were lost. It says "maybe not saved", reads the cart again as soon as it can, and shows what's there.

The cart now keeps what Lena meant. But the shop moves too.

## Step 6: Warn when a price has changed {#price-change}

On Wednesday night, the mug goes from $12 to $15. On Thursday, Lena opens her cart on her phone. The total is right: 40 + 45 + 5 = $90. But yesterday it said $81, and nothing tells her why.

> Think first: The mug went from $12 to $15 overnight. How does Lena's cart know to warn her?

Keep the price she last accepted next to each line. It's a **price snapshot**, a copy of a price at one moment. The total never uses it. When the cart is opened, we compare it with today's price. If they differ, the line says "Was $12, now $15".

{{figure: price-seen}}

The line says so until she taps OK, or changes the quantity. In {{fig:price-seen}}, that's on Thursday, and it's an ordinary change to the cart, with an id and a version. It carries the price that was on her screen, and that price becomes the one she accepted. If the shop moves the price again while she's reading, today's price isn't the one she accepted, so the warning comes back.

Showing the warning isn't enough to clear it. The reply can be lost, or land on a laptop she isn't looking at.

| Option | Verdict |
|---|---|
| Keep the old price for whoever has it in a cart | Works at a cost: the shop sells at an old price for as long as a cart is kept, and nobody agreed to that |
| When a price changes, update every cart with that product | Works at a cost: a popular mug sits in a huge number of carts, and most are never opened again |
| Compare when the cart is opened | Our pick |

The cost: a shopper who doesn't open the cart isn't told. Go deeper adds an email for that.

The mug still exists. The lamp may not.

## Step 7: Warn when something sells out {#stock}

Later on Thursday, the shop sells its last lamp. Lena's cart still lists it, and still counts its $40.

> Think first: Should putting the last lamp in a cart keep it for Lena?

It's tempting to say yes, and set the lamp aside the moment it's added. {{fig:shelf}} shows where that leads.

{{figure: shelf}}

Most carts are never bought. So five lamps in five forgotten carts look sold out while they stand on the shelf, and the next shopper leaves without one.

Instead, a cart holds nothing back. When it's opened, the cart service also asks the **inventory**, the shop's count of what's on the shelf. Then the page marks each line that has sold out, or is about to.

{{figure: thursday-cart}}

The lamp stays in {{fig:thursday-cart}}, marked "Sold out", and it's out of the total. The total is 45 + 5 = $50. If we removed the line instead, Lena would think we lost it. And if the lamp came back next week, she'd have to find it again.

The cost: what the page says is true when it's drawn, and may not be a minute later. It's a warning, not a promise. Then she taps Checkout, and something has to be a promise.

## Step 8: Charge only the total she saw {#checkout}

Lena picks up her laptop. A page there has been open since Wednesday, and it still says $81. She taps Checkout on that page.

> Think first: Lena taps Checkout on a page that has been open since yesterday. What do we charge her?

If we charge $81, she pays for a lamp that's gone, and anyone could edit the page in their own browser. If we charge today's $50, she pays a total she never saw. Neither is right.

So a new **checkout service** compares first. The page sends it two things: the cart's version, and the total on the page. The service reads the cart, and works the total out again from the catalog and the inventory themselves. If the version or the total is different, it stops, and shows her the new cart with what changed.

{{figure: old-page}}

In {{fig:old-page}}, both are different. The version moved from 10 to 11 when she tapped OK on her phone. The total fell to $50, because the lamp is gone and the mugs cost more.

Why send both? A price can change with no edit, and then only the total moves. Or she could swap the notebook for a pen that costs the same, and then only the version moves.

When both match, checkout goes on with its own copy of the lines and their prices. That copy is the order: what she's buying, at prices that no longer move. Whatever changes after that, she pays what she saw.

The cost is a shopper stopped at the last moment, maybe by a price that moved a cent. We'd rather she taps twice.

Her page now says $50, and "Only 3 left". Omar wants a mug too.

## Step 9: Set the last mugs aside {#reserve}

Lena wants all three mugs. As she taps Checkout, Omar buys one. Reading the stock first doesn't help. Both checkouts can read "three left" before either takes any, and then four mugs are sold off a shelf of three.

> Think first: Three mugs are left. Lena and Omar tap Checkout at the same moment, and Lena taps twice. How do we never sell a mug twice, or hold it twice?

Reading and taking must be one step. The inventory's database can do that in one statement:

```sql
-- Lena's order: two mugs, only if two are left
UPDATE stock
SET    left_on_shelf = left_on_shelf - 2
WHERE  product = 'mug' AND left_on_shelf >= 2;
```

If no row changed, there weren't enough. It does this for every product in the order inside one transaction: the database makes all of those changes, or none. The items are now set aside for her while she pays. That's a **reservation**, and unless she pays, it ends by itself after {{hold_time}}.

{{figure: last-mugs}}

In {{fig:last-mugs}}, Omar gets there first, and two mugs are left. Lena's request for three is refused, and her page says "Only 2 left". She changes the quantity to two, which saves version 12, and tries again. The total is 30 + 5 = $35, and two mugs are hers.

Then the reply is lost, and she taps again. A second reservation would take two more mugs, or refuse her because of her own first one. So a reservation has an id, built from the cart's id and its version, and saved in the same transaction. Asked for the same one again, the inventory takes nothing, and gives the same answer. If that one has ended, its items went back, so it takes them again.

A cart has one reservation at most. If Lena goes back, changes something and checks out again, the new reservation takes the place of the unpaid one in the same transaction. Only a higher version may do that, so a late request can't bring an old order back.

When her payment goes through, checkout marks the reservation as sold. Sold items never go back on the shelf, and no newer reservation can replace them. Go deeper covers a payment that comes too late.

The cost: while she pays, nobody else can buy those mugs. If she walks away without paying, the inventory puts them back after {{hold_time}}, by its own clock.

One cart is right, from Monday to Thursday. Now there are millions of them, and a sale day.

## Step 10: Look up prices on a sale day {#price-copy}

Every total looks up a price for every line, whether Lena opens the cart or changes it. On a sale day that's {{price_lookups_peak}}. A database like the catalog's answers about {{db_reads}}. And since step 7, the inventory is asked just as often.

> Think first: On a sale day, carts need {{price_lookups_peak}}. The catalog answers about {{db_reads}}. What should we keep close, and what shouldn't we?

{{figure: price-load}}

Keep a copy of every product's price and stock in a **cache**: a fast store that keeps its data in memory. Redis is one example. It's small, because it holds one entry for each product, not one for each cart. The whole shop fits in {{price_copy_bytes}}.

One cache machine answers about {{cache_rate}}. So we run {{cache_machines}}, each with the whole list, and any of them can answer. The cart service asks for all of a cart's lines in one request.

The catalog sends each new price to every cache machine, usually within seconds. Messages can be lost, so once an hour the whole list is copied again. Messages can also arrive out of order, and the hourly copy can be older than a message that just came. So each price has a version that goes up with every change, and the cache keeps the newer one.

The inventory sends its stock the same way, each count with a version: the exact number up to ten, and "plenty" above that. So a popular product doesn't send a message for every sale.

We don't keep finished totals in the cache. One new price would make a huge number of them wrong. Read-only copies of the catalog's database would work too. But that's about five more large machines, and as many for the inventory, where {{cache_machines}} do both jobs.

Checkout still asks the catalog and the inventory themselves. Few shoppers check out, so that's only {{checkout_lookups}}, the last bar in {{fig:price-load}}.

The cost: a price in the cart can be seconds old, or up to an hour old if a message was lost. Then checkout stops her and shows the new total, and the catalog sends that price to the cache again. She never pays a price she didn't see.

Reading prices is cheap now. The carts themselves are still in one database.

## Step 11: Split the carts across machines {#split}

On an ordinary day, one database is enough. At a sale day's peak we get {{changes_peak}}, and one machine saves about {{db_writes}}.

> Think first: One database can't save {{changes_peak}}. If we split the carts over several machines, what decides where Lena's cart goes?

{{figure: change-load}}

Read-only copies don't help here. They're more machines that each hold every cart, so they can share the reads. But every change still goes to one of them, the main machine, which passes it on. So the carts themselves must be shared out.

> Know first: a **hash** turns any id into a number. The same id always gives the same number, and different ids spread out evenly.

Split by the id that finds the cart: the account's id, or a guest cart's own. That id is the **partition key**. Its hash picks one of a few hundred fixed slices, called partitions, and each partition lives on one main machine.

{{figure: carts-split}}

To add machines before a sale day, move whole partitions to them, as the last stage of {{fig:carts-split}} shows. A cart never changes its partition, so nothing is hashed again. If the split were by the number of machines, adding one would move nearly every cart.

A cart is one record, so it sits whole in one partition, and the version check from step 4 works as before. Split by product instead, and Lena's lamp, mugs and notebook could sit on three machines, where one version can't cover them.

Two more machines keep a copy of each partition. A save is confirmed once a second machine has it, so losing one machine loses no confirmed change.

How many machines is that? Every save is written on {{copies}}, so the saves alone are {{save_machines}}' worth of work. The reads add a little more than one. Round up, add one to lose, and it's {{cart_machines}}.

Which database? We only ask it to get and save one record by its key, to save on a condition, and, in the next step, to drop a record after a date. A key-value store, such as DynamoDB, does exactly that, and shares out partitions by itself.

The cost: joining a guest cart at login now touches two machines, so it can stop halfway. Go deeper walks through that. And machines sized for the peak have little to do on most days, though {{cart_machines}} for {{shoppers_day}} is still cheap.

We can now take every cart. But nothing ever deletes one, so the pile only grows.

## Step 12: Let go of forgotten carts {#old-carts}

Shoppers who never log in start {{guest_carts_day}}, and most of those are never opened again. Nothing breaks: a year of them is {{idle_year_bytes}}, and the disks would hold it. But we'd pay to keep them, copy them and back them up, and pay more every day.

> Think first: Most guest carts are never opened again. Which carts do we keep, and for how long?

Give every guest cart an end date, {{guest_days}} after it was last used. When the date passes, the database drops the cart by itself. That's called a **time to live**.

{{figure: cart-growth}}

With an end date, guest carts take up about {{guest_kept_bytes}}, however many years we run. A year of keeping them all is about {{year_times}} that, and it goes on growing.

Using a cart moves its end date on, and looking at it counts as using it. But a shopper makes {{views_each}} a day, against {{changes_each}}. If every look saved a new date, we'd have more than three times the saves. So we move the date at most once a day.

Moving the date leaves the version alone. So a look never makes someone's save or checkout fail.

An account's cart is different. Lena will expect hers after a long trip, so it's kept for as long as the account is. There's only one for each account, so those grow with the number of accounts, not with every visit.

The cost: a guest who comes back after {{guest_days}} finds an empty cart. A longer wait only costs disk space, so the shop can choose it.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is a tap. On Monday, Lena adds the second mug on her phone.

{{figure: flow-change}}

If another device saved in between, the fourth message is refused, and the cart service goes back to the second. If the reply is lost, the phone sends the same tap again.

The second is a look at the cart, on Thursday, before the lamp sold out.

{{figure: flow-open}}

That's one read of one record and one request to the cache. Nothing is saved, except a guest cart's end date once a day.

The third is checkout, at the end of the story.

{{figure: flow-checkout}}

If the version or the total is different after the fourth message, it stops there, and the page shows what changed. Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the two devices, the repeated tap and the checkout. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: guests, whether a cart holds stock, what's in the total |
| 8 | Steps 1 to 3: a cart on our side, a total worked out, joining at login |
| 12 | Steps 4 and 5: two devices at once, and a tap sent twice |
| 10 | Steps 6 to 9: warnings, and a checkout that checks again |
| 10 | Steps 10 to 12: prices in memory, carts split, old carts dropped |

Expect a push on one of these. Each is answered under Go deeper.

- A login stops halfway. Which cart does she have?
- How does the laptop learn that the phone changed the cart?
- A cart machine dies on a sale day. What does Lena see?
- Should a cart ever refuse a change?
- Why not keep carts in memory?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one cart through a week, and added one thing each time it went wrong.

1. The browser closed: keep the cart with us, found by a cookie.
2. A price moved: never save the total, work it out.
3. She logged in: one cart for each account, joined at the larger quantity.
4. Two devices at once: save only if the version hasn't moved.
5. A tap sent twice: an id saved with the change.
6. The shop changed: keep the price she accepted, ask what's left, and warn.
7. She checked out: compare with what she saw, then set the items aside in one step.
8. Millions of carts: prices in memory, carts split by id, and an end date for guests.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### A login that stops halfway {#login-halfway}

A guest cart and an account's cart can sit on two machines, so joining them takes several saves. The server doing it can die in between, and no cart may be lost or joined twice. The order of the saves takes care of that.

1. Mark the guest cart closed. It takes no more changes.
2. Save the joined cart on the account. The same save notes the guest cart's id, and copies its recent tap ids.
3. Delete the guest cart, and tell the phone to forget its cookie.

{{figure: login-crash}}

In {{fig:login-crash}}, the server dies after the second save. The phone still has its cookie, so its next request starts the join again. The account's cart already names guest cart G7, so nothing is joined. Only the delete is left to do.

Without that note, G7 would be joined a second time. If Lena had removed the lamp in the meantime, it would come back. So the note stays until the delete is confirmed.

A tap sent just before the login may arrive after it, for a cart that's closed or gone. The phone is logged in by now, so the cart service sends the tap to the account's cart. If it was counted before the join, its id came along, and it isn't counted again.

### How the laptop learns of a change {#other-screen}

We agreed that the laptop shows a change the next time she looks at it. So the page asks again when it comes to the front, and sends the version it has. If the cart, its prices and its stock are what the page already shows, the reply is a few bytes: nothing new.

The read goes to the partition's main machine. A copy can be a moment behind, and Lena would miss the mug she just added.

We could push each change to the laptop at once. That needs a connection held open for every open page, though nobody may be looking at it. For one shopper it buys very little.

### A cart machine dies {#machine-dies}

Every cart machine tells the others it's alive, every second. After {{notice_s}} of silence, the others take it for dead. The two copies of each of its partitions then agree which of them becomes the main one, in about {{takeover_s}}. They pick the one with the latest changes.

{{figure: takeover}}

No confirmed change is lost, because a second machine had it before Lena saw it accepted. Changes to those carts wait about {{takeover_end}}. That's only the carts whose main machine died, one of {{cart_machines}}.

Lena's page says "Saving", and in {{fig:takeover}} the phone sends the tap again, with the same id. If the old machine saved it just before it died, the id is found, and it isn't counted twice.

A copy can answer views meanwhile, though it may miss the last change.

Waiting phones mustn't all send again in the same second, so each waits a random time that grows with every try. And the old machine may come back, thinking it's still in charge. It can't confirm a save alone, and the other two now refuse its copies.

### Should a cart always take a change? {#always-open}

Our cart refuses to save when it can't reach a second machine. Some shops choose the other way, because a shopper who can't add to the cart is a lost sale. Every copy takes changes, even when the copies can't reach each other, and they're joined later.

{{figure: tea-returns}}

{{fig:tea-returns}} shows the price of that. Joined by keeping every product, the tea she removed comes back. No change was refused, but one was undone.

A mark kept for each removed line, "tea, removed", repairs that, and makes the joining harder.

It's a fair trade when carts live in several regions, and the links between them fail. In one region, a wait of {{takeover_end}} when a machine dies is easier to live with than a cart that changes by itself.

### Should carts live in memory? {#memory-or-disk}

It's tempting to put every cart in Redis. {{fig:busy-carts}} compares all the carts with the ones used in a day.

{{figure: busy-carts}}

All the carts, with their copies, are {{all_carts_bytes}}. The ones used in a day, copies too, are {{busy_carts_bytes}}. A database on disk keeps the records it used lately in its memory anyway. The rest cost only disk.

A store that lives only in memory also has a bad day when it restarts. The prices can be copied again from the catalog. The carts exist nowhere else.

### When the price cache is down {#prices-down}

Each cache machine holds the whole list, so one can fail and nobody notices. If all of them are down, don't send the lookups to the catalog instead. It can't answer a quarter of them, and then the whole shop is down, not only the cart.

The cart has something to show. Each line keeps the price Lena last accepted. So the page uses those, says "prices may have changed", and leaves out the stock. Checkout still asks the catalog, so she never pays an old price by accident.

A cache machine that starts empty copies the whole list first, and only then takes requests.

If the catalog itself is down, the cart still opens from the cache. But checkout can't check a price, so it says "try again in a few minutes". We'd rather sell later than at the wrong price.

### Emptying the cart after the order {#after-order}

When the payment goes through, the bought items leave the cart. It's tempting to empty the whole cart.

{{figure: after-order}}

But in {{fig:after-order}}, Lena adds some tea on her phone while she pays on her laptop. The tea wasn't in the order, so it stays, and so does the sold-out lamp. The change is "take out two mugs and a notebook", not "empty the cart".

Checkout sends it until it lands, so the cart must recognise a repeat. The list of tap ids won't do, because it drops an id after {{id_keep_time}} or {{id_cap}} newer taps. A repeat later than that would take the mugs out twice. So the record keeps the last order's id in a place of its own, saved with the removal.

The sold reservation stays until the removal is confirmed. Until then, checkout starts no new order from this cart, and her page says "finishing your last order". So the same mugs can't be bought twice.

What if the payment takes longer than {{hold_time}}? Checkout asks the payment side to give up a little earlier than that. If a payment still comes through late, checkout asks for the items again. If they're gone, or a newer checkout of this cart has taken the reservation's place, it returns the money and says so.

### Telling Lena about a price drop {#price-drop}

"The lamp in your cart is $30 now" is an email the shop would like to send. It asks a question our split can't answer: which carts have a lamp? We'd have to read every partition.

So keep a second list the other way round, from product to accounts. A worker, a small background program, follows the changes the cart store has saved, and updates the list.

When a price drops, another worker goes through that product's list, slowly. Before each email it reads the cart itself. If Lena has bought the lamp or taken it out, no email goes.
