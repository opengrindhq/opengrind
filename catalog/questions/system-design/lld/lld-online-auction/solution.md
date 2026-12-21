## The question {#question}

Rosa sells things online. She lists a lamp at a start price of 100 cents, with an end time of 10. Times here are whole numbers with no unit. Ali, Ben and Cleo bid on it, and later Tom lists a chair.

A bid counts only if it is high enough and comes in time. After the end time someone calls close, and the highest bid wins. We design the classes behind the one class the tests call, AuctionHouse.

A call is written as the tests make it, with its arguments in a fixed order. In place_bid(I-1, Ali, 180, 9) they are the item, the bidder, the amount and at. The at is the time the caller puts on the call, so "stamped 7" means at = 7.

Amounts are cents. Names are written without quotes, and '' is the empty string.

We follow one run of 51 calls on one AuctionHouse, numbered 1 to 51 as they come. Each step says which calls it traces.

One problem to keep in mind. The lamp ends at 10 and is closed at 11, with Ali winning at 200. Then Ben bids 300, stamped 6, before the end.

Step 5 decides whether his bid counts, and what close(I-1, 5) answers after that. I-1 is the lamp's id, and step 5 explains close. Hold the question until then.

{{figure: auction-house}}

## What we're building {#scope}

This page writes names the Python way: place_bid, where Java writes placeBid. Ask before you draw a class.

| You ask | They say |
|---|---|
| What calls does the house take, and in what order do their arguments come? | The eight in the table below. |
| What units are money and time in? | Money is whole cents, up to billions. A time is a whole number the caller puts on each call. There is no clock, and nothing closes by itself. Names are never null. |
| How are items named, and what makes a listing valid? | I-1, I-2 and so on, in the order listed. It needs a seller's name, a start price of 1 or more and an end time of 1 or more. A refused listing uses no id. |
| How high must a bid be, and can a bidder raise their own? | The first must reach the start price, and each later one must be more than the highest so far. Yes, a bidder may raise their own. |
| Who may bid, and what happens to a call that can't be carried out? | Any named bidder with an amount above 0, except that item's seller. Nothing throws: a refused call answers false, 0 or the empty string, and changes nothing. |
| Until when does a bid count, and do calls come in time order? | A bid stamped at the end time or earlier counts. Times on calls may jump around; the order of the calls is the order of the bids. |
| When does an auction close, and who wins? | close(item, at) works only once at is past the end time. The highest bidder wins and pays their own bid. A closed item stays closed. A second kind of auction, with hidden bids, comes later. |
| How big is it, and is anything random, saved or shared? | A few thousand items, a few hundred bids on each at most. Nothing random, nothing saved, and one call at a time. |

The calls, a row each. A string is text, a long is a large whole number, and an int a smaller one.

| Call | Takes | Answers |
|---|---|---|
| list_item | seller: string, start_price: long, end_time: long | the new id, or '' |
| list_sealed (step 7) | the same three | the new id, or '' |
| place_bid | item: string, bidder: string, amount: long, at: long | true if the bid counts |
| highest_bid | item: string | the amount shown, a long, or 0 |
| leader | item: string | that bid's bidder, or '' |
| bid_count | item: string | how many bids counted, an int |
| close | item: string, at: long | the winner, or '' |
| sale_price | item: string | what the winner pays, a long, or 0 |

The calls highest_bid, leader and bid_count only look at an item. This page calls them the readers.

The code on this page is the reference: the tested code, in Java and Python. Where a step says side run, we ran a changed copy of the Python reference. It has no lock, no clock, no disk and no randomness. So every claim here holds for one call at a time.

So we build five things.

- List items as I-1, I-2 and on, refusing a bad listing without using an id.
- Count a bid only if the bidder may bid and it is in time. The first must reach the start price, and each later one must beat the highest so far.
- Show the highest bid, its bidder and how many bids counted.
- Close an item once its end time has passed, name the winner and the price, and refuse every bid after the close.
- Offer sealed items: one bid each, nothing shown until the close, and ties settled by time, then by call order.

Two promises sit above them. A refused call never throws and changes nothing. And the same calls always give the same answers.

We leave out payment, accounts, notifications, search and taking a listing back. Nothing is saved, so a restart loses everything. A Dutch auction, a reserve price, a later end after a late bid, bidding up to a maximum, and two calls at once come back in Go deeper.

## Step 1: Keep each item in an Auction, found by its id {#listing}

Rosa lists a lamp at 100 cents, ending at time 10 (call 1). Two more listings come in broken: one with a start price of 0, one with no seller (calls 2 and 3). The lamp must get I-1, and the broken ones must get nothing and use no id.

> Think first: Rosa lists her lamp, then two broken listings come in. What does each list_item answer, and what id does the next good listing get?

An item has a handful of facts: its id, its seller, its start price and its end time. In this design an Auction is one item for sale, with its facts and its bids. Listings is the class that keeps them all, in a map: a lookup from a key to a value, here from each id to its Auction.

Listings.create (the create method of Listings) checks first, then builds. A listing needs a seller, a start price of 1 or more and an end time of 1 or more. Only once those pass does it make the id: I- followed by the number of items in the map plus one. So a refused listing uses no number.

{{code: Listings.create}}

Its last argument, rule, is the object that decides which of the item's bids count. Every item gets the open-bidding rule until step 6.

The tests call AuctionHouse. Its list_item passes the call to Listings, and turns a missing result (None in Python, null in Java) into the empty string.

{{code: AuctionHouse.listItem}}

{{code: AuctionHouse.id}}

That makes AuctionHouse a **facade**: one small front that passes each call on and decides nothing itself. It does pick each item's rule, as step 6 shows.

list_item(Rosa, 100, 10) gives I-1. list_item(Rosa, 0, 10) and list_item('', 100, 10) give the empty string. The map still holds one Auction, so the next good listing gets I-2.

{{figure: three-listings}}

| Option | Verdict |
|---|---|
| Count every call to list_item and number from the count | Breaks: in a side run the two refused listings use I-2 and I-3, so Rosa's next listing becomes I-4 |
| An Auction for each item, in a map by id, numbered only when it passes | Our pick |

Throwing an error for a bad listing would break the rule that nothing throws. A lock (explained in Go deeper) isn't needed yet: the tests make one call at a time.

{{figure: map@listing}}

The cost is one object for each item, a few thousand in all. And the numbering leans on never removing an item: taking one back would shrink the map and reuse an id. Next, Ali bids 100 at time 2, the start price, and Ben bids 100 too. Nothing holds a bid yet, or says which one counts.

## Step 2: Count a bid only if it beats the last one {#bids}

Ali bids 100 at time 2, the start price (call 4). Ben bids 100 at 3, then 150 at 4 (calls 5 and 6). The first must count, the second must be refused, and the third must take the lead.

> Think first: Ali bids 100, then Ben bids 100, then Ben bids 150. Which count, and what do highest_bid, leader and bid_count answer?

A Bid holds a bidder, an amount and a time, and never changes.

{{code: Bid}}

Auction gains a list of the bids that counted, in the order their calls came. Listings.bid, shown in step 3, adds a bid to the end of that list only when it counts.

The item's rule decides that. On the lamp it is open bidding, where everyone sees the best bid; people call it an English auction. Its class is EnglishRule. The first bid must reach the start price, and each later one must be more than the last bid.

{{code: EnglishRule}}

Since each bid that counts beats the one before, the list only rises. That is an **invariant**: a fact that holds after every call, whatever the calls were. It is why the last bid is always the highest. So highest_bid and leader read only the end of the list, and bid_count is its length.

{{code: Listings.bidCount}}

Ali's place_bid(I-1, Ali, 100, 2) is true: the first bid reaches 100. Ben's place_bid(I-1, Ben, 100, 3) is false: 100 is not more than 100. His place_bid(I-1, Ben, 150, 4) is true. Then highest_bid is 150, leader Ben and bid_count 2 (calls 7 to 9).

{{figure: rising}}

| Option | Verdict |
|---|---|
| Look through every bid for the highest on each read | Works at a cost: the same answers, but every read looks at every bid |
| Keep the highest amount and its bidder in two fields beside the list | Works at a cost: the same answers, but two more facts to keep in step with the list |
| Compare with the last bid, so the list only rises | Our pick |

Three wrong answers. Let an equal bid count, and Ben's 100 at 3 counts: leader says Ben where Ali must lead, and after his 150 bid_count says 3 where it must say 2. Keep refused bids in the list, marked, and bid_count says 3 unless every read skips them. Forbid a leader to bid again, and Ben, leading at 150, can't raise to 160, which we were told he may.

{{figure: map@bids}}

The list keeps every bid that counted, a few hundred at most on an item. Next, Rosa bids 500 on her own lamp, and Ben bids on I-9, which nobody listed. Nothing stops either.

## Step 3: Check who may bid before the rule is asked {#checks}

Rosa bids 500 on her own lamp at time 5 (call 10). Ben bids 500 on I-9, which nobody listed (call 11). Someone bids 500 on I-1 with an empty bidder name, and Ben bids 0 on I-1 (calls 12 and 13). Each must answer false and change nothing.

> Think first: Rosa bids on her own lamp, Ben bids on I-9, one bid has no bidder and one is 0. What does each answer, and where is each stopped?

Some checks hold for every bid, whatever the rule. The item exists, the bidder has a name and isn't that item's seller, and the amount is above 0.

Listings.bid runs them first, then asks the rule, and only then adds the bid.

{{code: Listings.bid}}

Read it from the top. The first if is this step's. The second, closed or past the end, is steps 4 and 5's. The third asks the rule's accepts: if the rule says yes, the bid counts and is added.

Each if is a **guard clause**: a test at the top of a method that returns early, before anything changes. So a refused bid touches nothing.

Today the rule would refuse 0 anyway, since a start price is at least 1. The check stays so no rule ever sees a 0. The readers take the same care: for an unknown item, highest_bid answers 0 and leader the empty string.

Calls 10 to 13 are all false, and bid_count(I-1) is still 2 (call 14). highest_bid(I-9) is 0 and leader(I-9) the empty string (calls 15 and 16).

{{figure: refused-four}}

| Option | Verdict |
|---|---|
| Let AuctionHouse check before it passes the call on | Works at a cost: the same answers, but the front then decides about bids, and must look up the Auction itself |
| Run every shared check at the top of Listings.bid, before the rule and the add | Our pick |

Letting the seller bid breaks: in a side run Rosa's 500 counts, and she leads her own lamp at 500. Throwing an error for I-9 breaks the rule that nothing throws. Refusing anyone who sells any item fails the requirement that only that item's seller is refused. Tom lists a chair and Rosa bids 70 on it: that must count (call 43).

{{figure: map@checks}}

The cost is one map lookup and three comparisons on every bid. Next, Ali bids 180 at 9, Cleo 190 stamped 7, and Ben 200 at 11, past the end. Nothing looks at a time yet.

## Step 4: Let each call carry its time, and let call order decide {#deadline}

The lamp so far, still from step 2: Ali 100 at 2, then Ben 150 at 4.

Ali bids 180 at time 9 (call 17). Then Cleo bids 190 stamped 7, earlier than Ali's (call 18). Then Ben bids 200 at 11, past the end at 10 (call 19). Cleo must lead, and Ben's bid must not count.

> Think first: Ali bids 180 at 9, Cleo 190 at 7, Ben 200 at 11, and the end is 10. Which count, and who leads?

There is no clock. Every call carries its own time, at, a whole number the caller gives, so a test can say exactly when a bid comes. A bid counts if its time is the end time or earlier: one at 10 counts, one at 11 doesn't. That is the second half of Listings.bid's second if, `at > auction.end_time`.

The times needn't rise: callers' clocks differ, and messages can arrive out of order. So the times never order the bids: the order of the calls does. Cleo's 190 is compared with the last bid to arrive, Ali's 180, and goes on the end.

The bid keeps its time only as a record. Since the call order decides, step 2's invariant still holds: the list only rises.

Call 17 is true. Call 18 is true: 7 is before the end, and 190 beats 180. Call 19 is false: 11 is after 10. leader is Cleo, and highest_bid 190 (calls 20 and 21).

{{figure: stamps}}

| Option | Verdict |
|---|---|
| Keep the bids sorted by their time | Breaks: in a side run Cleo's 190 goes before Ali's 180, so the last bid is Ali's, and leader says Ali at 180 |
| Refuse a bid stamped earlier than the last one | Breaks: in a side run Cleo's 190 at 7 is refused, though it is in time and higher |
| Compare the time only with the end, and keep the call order | Our pick |

Reading the computer's clock breaks too: a clock says when the test runs, so the same calls would answer differently from run to run.

{{figure: map@deadline}}

The cost: the house trusts the time it is given, and a caller may stamp any time it likes, up to the end. Next, someone calls close on the lamp at time 10. Nothing ends an auction or names a winner yet.

## Step 5: Close only after the end, and keep a closed item closed {#close}

The lamp so far holds four bids: Ali 100, Ben 150, Ali 180, Cleo 190. Cleo leads at 190, and Ben's 200 at 11 was refused.

Someone calls close(I-1, 10), at the end time. Ali then bids 200 at 10, still in time, and close(I-1, 11) follows (calls 22 to 26: close, sale_price, bid, close, sale_price). The first close must do nothing, Ali's bid must count, and the second must name Ali at 200.

> Think first: Someone calls close at 10, then Ali bids 200 at 10, then someone calls close at 11. After that Ben bids 300 stamped 6, and close is called at 50 and at 5. What does each call answer?

Auction gains two fields: closed, false at the start, and winner, the winning Bid or nothing. Here is Auction whole. Its rule field came with create in step 1, and step 6 explains it.

{{code: Auction}}

Listings.close finds the item. While it is open and the time is the end time or earlier, close answers nothing and changes nothing. Otherwise it sets closed, asks the rule for the winner once, keeps it and answers it. In open bidding that is the last bid, by step 2's invariant.

{{code: Listings.close}}

AuctionHouse turns no winner into the empty string. sale_price reads the kept winner's amount, or 0 when there is none.

{{code: AuctionHouse.close}}

{{code: Listings.price}}

close(I-1, 10) gives the empty string, and sale_price is 0 (calls 22 and 23). Ali's 200 at 10 is true. close(I-1, 11) gives Ali, and sale_price is 200 (calls 25 and 26).

{{figure: close-run}}

Now a closed item. Ben bids 300 stamped 6, before the end (call 27). Close comes again at 50 and at 5 (calls 28 and 29). Ben must be refused, and both closes must name Ali.

Two lines already decide it. Listings.bid refuses every bid on a closed item, whatever its stamp: the first half of its second if. And close looks at the time only while the item is open; once closed, it answers the kept winner, whatever time it is given.

So close can be called again and again with the same answer and no change. It is **idempotent**: a call that changes nothing more when it is repeated.

Call 27 is false. Calls 28 and 29 both give Ali. bid_count is still 5, and highest_bid 200 (calls 30 and 31).

{{figure: late-stamp}}

| Option | Verdict |
|---|---|
| Close at the end time as well | Breaks: in a side run close(I-1, 10) names Cleo at 190, and Ali's 200 at 10 is then refused |
| Check only the time in bid; a closed item's end has passed anyway | Breaks: in a side run Ben's 300 at 6 counts. highest_bid says 300 and leader Ben, while sale_price still says 200 |
| Check the time first in close, then whether it is closed | Breaks: in a side run close(I-1, 5) answers the empty string where it must name Ali |
| Check closed in bid, and in close only look at the time while open | Our pick |

Closing the lamp as soon as a bid past the end arrives breaks too. Ben's 200 at 11 would close it, so Ali's 200 at 10 is refused and Cleo wins at 190.

{{figure: map@close}}

The cost: nothing closes by itself, so an item past its end stays open until someone calls close. Closing with no bids closes it with no winner, so the empty string means too early, no such item, or no bids. The caller can't tell which. Next, Rosa wants to sell a vase sealed: one bid each, hidden until the close, and only the start price to reach.

## Step 6: Put what differs between kinds behind one rule {#rule}

Until now highest_bid and leader showed the last bid. A sealed item must show nothing while it is open, so that question needs its own method, visible_leader. A sealed bid also needs only the start price, each bidder gets one, and the winner is chosen another way.

> Think first: The vase must hide its bids, allow one each and choose its winner its own way. What exactly differs from the lamp, and where does it go?

Between open and sealed, three things differ: whether a bid counts, which bid outsiders may see, and who wins. Each becomes one method of the rule: accepts(auction, bidder, amount), visible_leader(auction) and winner(auction). EnglishRule already answers all three for open bidding.

Each Auction holds its rule, and Listings asks it in three places, each after its own checks. Listings.bid asks accepts, and Listings.close asks winner, as steps 3 and 5 showed. The calls highest_bid and leader both run Listings.leader, which asks visible_leader.

{{code: Listings.leader}}

AuctionHouse holds one rule of each kind and hands one to each item. In Java the rules share an interface, AuctionRule: a list of methods a class promises to have. Python doesn't need one here: any object with the three methods will do (duck typing).

```java
interface AuctionRule {
    boolean accepts(Auction auction, String bidder, long amount);
    Bid visibleLeader(Auction auction);
    Bid winner(Auction auction);
}
```

```python
class AuctionRule:  # not in the Python reference: any object with these methods will do
    def accepts(self, auction, bidder, amount): ...
    def visible_leader(self, auction): ...
    def winner(self, auction): ...
```

That is the **strategy pattern**: one swappable rule behind fixed methods, chosen without touching the code that calls it. Calls 1 to 31 give the same answers with EnglishRule behind the interface.

{{figure: lamp-and-vase}}

| Option | Verdict |
|---|---|
| An if on the kind in bid, leader and close | Works at a cost: the same answers, but each kind edits three methods of Listings, which also holds the shared checks |
| A subclass of Auction (a class that extends it) for each kind | Works at a cost: one class then holds an item's facts and its rule, and Listings must make the right subclass |
| A rule object that each Auction holds and Listings asks | Our pick |

Moving the shared checks into the rule works at a cost: every kind copies the seller, time and closed checks, and one copy can miss one. Giving accepts the time isn't needed yet, since neither the lamp nor the vase reads it. Go deeper says which kind would.

{{figure: map@rule}}

The three methods fix what a rule may know: the auction, the bidder and the amount, never the time of the call. A new kind is a new class, one field holding its rule and one listing method on AuctionHouse. That holds only while those three are all it needs; Go deeper shows twists that need more. Next, the vase needs its own answers to the three questions.

## Step 7: Hide sealed bids, and take one from each bidder {#sealed}

Rosa lists a vase, sealed, at a start price of 100 and an end time of 10 (call 32). Ali bids 200 at 5, Ben 200 at 3 and Cleo 200 at 3 (calls 33 to 35). Then Ali tries 250 at 6, and Rosa 300 at 2 (calls 36 and 37).

Three bids must count. While the vase is open, highest_bid must say 0 and leader nothing, though bid_count says 3.

> Think first: Ali, Ben and Cleo each bid 200 on the vase, then Ali bids again and Rosa bids. Which count, and what do the three readers answer while it's open?

AuctionHouse makes one EnglishRule and one SealedRule when it is made. list_sealed is list_item with the other rule.

{{code: AuctionHouse.listSealed}}

SealedRule.accepts asks two things: the amount reaches the start price, and this bidder has no bid on this item yet, found by looking through its bids. The seller, the time and the closed checks stay in Listings, as before.

{{code: SealedRule.accepts}}

visible_leader shows nothing until the item is closed, then the kept winner. highest_bid reads the amount of whatever it shows. bid_count doesn't ask the rule, so it always counts.

{{code: SealedRule.visibleLeader}}

{{code: AuctionHouse.highestBid}}

One SealedRule serves every sealed item, so it keeps nothing of its own and reads only the auction it is handed. That makes it **stateless**: an object that keeps nothing between calls, so one can serve many.

list_sealed(Rosa, 100, 10) gives I-2: the refused listings used no id. Calls 33 to 35 are true. Ali's 250 is false, her second, and Rosa's 300 is false, her own item. highest_bid(I-2) is 0, leader the empty string, and bid_count 3 (calls 38 to 40).

Tom's chair shows why the rule must keep nothing. His list_sealed(Tom, 50, 20) gives I-3 (call 41). Then place_bid(I-3, Ali, 60, 8) and place_bid(I-3, Rosa, 70, 9) are true, and bid_count(I-3) is 2 (calls 42 to 44). Ali's bid on the vase doesn't stop her on the chair, and Rosa sells the vase, not the chair.

{{figure: vase-bids}}

| Option | Verdict |
|---|---|
| SealedRule keeps a set of the bidders it has seen | Breaks: in a side run the one SealedRule serves the vase and the chair, so Ali's 60 on the chair is refused |
| Keep open bidding's check that a bid beats the last | Breaks: in a side run Ben's and Cleo's 200 are refused, since they don't beat Ali's 200, and after call 35, bid_count says 1 |
| Look through this item's bids for the bidder, and keep nothing in the rule | Our pick |

Hiding bid_count too breaks: it must say 3 while the vase is open.

{{figure: map@sealed}}

Each sealed bid looks through that item's bids, a few hundred at most. Next, three bids of 200 are on the vase, two of them at time 3. Someone must win, the same one on every run.

## Step 8: Settle a sealed tie by time, then by call order {#ties}

The vase ends at 10, and is closed at 11 with three bids of 200: Ali at 5, Ben at 3, Cleo at 3. Ben and Cleo have the same time. One of them must win, and the same one on every run.

> Think first: Ali bid 200 at 5, Ben 200 at 3 and Cleo 200 at 3. Who wins the vase, what is the price, and why that one?

SealedRule.winner walks the bids in call order and keeps the best so far. A bid takes its place if its amount is higher, or equal with an earlier time. An equal time doesn't, so of two bids equal in both, the earlier call wins.

{{code: SealedRule.winner}}

That is a **tie-break**: a rule that ranks any two bids so that exactly one comes first. Here it is amount, then time, then call order.

Ali's 200 at 5 is the best first. Ben's 200 at 3 is equal and earlier, so Ben takes its place. Cleo's 200 at 3 is equal at the same time, so Ben stays.

{{figure: three-bids-walk}}

close(I-2, 10) gives the empty string, and close(I-2, 11) gives Ben (calls 45 and 46). He pays his own 200. Once the vase is closed, visible_leader shows the kept winner, so sale_price, highest_bid and leader say 200, 200 and Ben (calls 47 to 49). Tom's chair closes at 21 with Rosa winning at 70 (calls 50 and 51).

Open bidding never needs this. An equal bid is refused there, so no two of its bids are equal.

| Option | Verdict |
|---|---|
| The last bid wins, as on the lamp | Breaks: in a side run Cleo wins, where Ben must |
| The highest amount, and the first call among equals | Breaks: in a side run Ali wins, though Ben's time is earlier |
| Sort every bid by amount, time and call order, and take the first | Works at a cost: the same winner, but it sorts every bid to find one |
| One walk in call order, replacing only on a higher amount or an earlier time | Our pick |

A walk that lets an equal time replace the best names Cleo, the later call, and breaks too.

{{figure: map@ties}}

The cost is one walk through the bids, once, at the close. And the time is the caller's, so an earlier stamp wins a tie. This is the final design.

## The final design {#final}

{{figure: map}}

Read it from the top. AuctionHouse passes each call on and picks each item's rule. Listings owns the auctions, numbers them, runs the checks every bid shares, and closes items.

Auction keeps one item's facts, its bids in call order, closed and the winner. Bid never changes. The two rules answer the three questions, and keep nothing.

Each class trusts its caller for one thing. Listings trusts the time it is given. The rules trust that the shared checks already ran, so accepts never asks about the seller, the time or a close.

Here is Ali's 180 at time 9, call 17, through all of it.

{{figure: bid-flow}}

And the vase's close at 11, call 46.

{{figure: close-flow}}

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the units, what is refused |
| 10 | Steps 1 and 2: listings and bids |
| 8 | Steps 3 and 4: who may bid, and when |
| 7 | Step 5: closing |
| 10 | Steps 6 to 8: a second kind, sealed bids |
| 5 | A twist, or two bids at once |

Say early that a refused call answers false, 0 or the empty string and changes nothing, and that the shared checks live once, in Listings.bid. Write Listings.bid, Listings.close and SealedRule.winner in full.

If time runs short, speak the sealed accepts, but keep the closed check and the tie order.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

We started with one lamp, and let its calls break each design.

1. Three listings: an Auction per item, in a map by id, numbered only when it passes.
2. An equal bid: a list that only rises, so the last bid is the highest.
3. The seller bidding: shared checks at the top of Listings.bid, before anything changes.
4. A bid stamped early: the time is a record, and the call order decides.
5. A close too early, and a bid after the close: close only after the end, and keep a closed item closed.
6. A second kind: what differs goes behind one rule with three methods.
7. A sealed vase: one bid each, nothing shown until the close, and a rule that keeps nothing.
8. Three bids of 200: amount, then time, then call order.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Each changes the rule's methods, Auction or Listings, and none is free.

### A Dutch auction, where the price falls {#dutch-auction}

"A Dutch auction starts high and the price falls over time. The first bidder to accept wins. How do you add it?"

{{figure: twist-dutch}}

It is more than a new class. The price at a moment needs the time, and accepts gets none, so every rule's accepts gains an argument. The first bid that counts ends the auction, but Listings.close closes only after the end time.

So Listings changes too: a bid that counts sets closed and the winner. The listing call takes a top price and a step, and the shared checks and the readers stay.

### A secret minimum price {#reserve-price}

"Sellers want a secret minimum, so an item with no bid above it doesn't sell. Where does that go?"

{{figure: twist-reserve}}

The reserve is one item's, and one rule serves every item, so it goes on Auction, and the listing call gains an argument. It is checked where the winner is chosen, in Listings.close. A side run put a reserve of 250 on the lamp: close(I-1, 11) gives the empty string and sale_price 0.

But highest_bid still says 200 and leader Ali, so whether the readers hide such a bid is a decision to make out loud.

### A late bid pushes the end back {#late-extension}

"A bid in the last minute should push the end time back by a minute. What changes?"

{{figure: twist-extension}}

Say one time unit is a minute for this twist. The end time becomes a field that changes, so Java's endTime is no longer final (fixed once set), and the deadline check and close both read it. In a side run only a bid stamped exactly at the end moves it, by one. Ali's 200 at 10 moves it to 11, so close(I-1, 11) no longer closes.

The lamp stays open, and calls stamped up to 11 count: even Ben's 300 stamped 6 counts, and close(I-1, 50) names Ben. Times that don't rise let that in; say whether it's wanted.

### Bidding for someone, up to a maximum {#auto-bid}

"Bidders want to give a maximum and let the system bid for them in small steps. How do you fit that in?"

{{figure: twist-auto-bid}}

Listings adds every bid itself, and accepts only says yes or no, so no rule can bid for anyone. Each Auction keeps each bidder's maximum, since the rule keeps nothing. On a new maximum the rule answers the bids to add, the shown one a step above the second-highest maximum. Maximums of 200 and 150 with a step of 10 show 160.

The seller, time and closed checks run once, on the call carrying the maximum. The bids made from it aren't checked again unless Listings does it.

### Two bids at once {#two-bids}

Suppose two bids arrive on two threads, two lines of work running at the same time. A side run starts after Ali's 100 at 2 (call 4), and plays Ben's 150 at 4 and Cleo's 170 at 4 by hand, in this order.

{{figure: race}}

Both pass the checks against Ali's 100 before either is added. Cleo's goes in first, then Ben's, so the list no longer rises: leader says Ben at 150, and bid_count 3. Then a fourth bidder, Dan, bids 160 at 5. It counts and leads, though Cleo bid 170.

Two listings at once go wrong the same way. Both read the map's size before either adds, so both make I-2, and the map keeps only the second.

The checks and the add must be one atomic step: one no other call can break into. So take a lock, a guard only one call holds at a time. Every Auction lives in one Listings, so one lock there, held from the checks to the add, covers it. Create, close and the readers take it too, or a reader can see a list half changed. Java's synchronized holds the object's lock for the whole method; Python's with block does the same.

```java
synchronized boolean bid(String item, String bidder, long amount, long at) {
    // the same body as before
}
```

```python
def bid(self, item, bidder, amount, at):
    with self.lock:  # threading.Lock(), made in __init__
        ...  # the same body as before
```

No method of Listings calls another while it holds the lock, so it is never taken twice, and one lock is enough. The tests make one call at a time, so the reference leaves it out.

{{figure: race-lock}}

With the lock, Cleo's call waits, then checks 170 against Ben's 150. The list still rises: Cleo leads at 170, and Dan's 160 is refused.

### In a machine coding round {#coding-round}

A machine coding round is an interview format where you write working code that runs against tests. Write a file for each class: Bid, Auction, EnglishRule, SealedRule, Listings and AuctionHouse, with AuctionRule in Java. Python keeps Bid and Auction in `models.py`, and both rules in `rules.py`.

{{timeplan}}

Get listing, open bids and the shared checks right first, then the close. The sealed rule comes last. Keep time for a demo that prints the lamp's calls one by one. The reviewer asks where the seller check lives and what a new kind touches.

### In an implementation round {#stage-by-stage}

An implementation round is an interview format where the work comes in three parts, each tested before the next.

**Listings and bids** is steps 1 to 4. These tests catch people: an equal bid, a bid at the end time, and call order against stamps. **Closing and the winner** is step 5: a close at the end time, and a bid stamped early after the close. **Sealed bids** is steps 6 to 8: one bid each, and a tie at one time.

No test closes a closed item again with an early time, has a seller bid on someone else's item, or has two sealed items. Check those three yourself.
