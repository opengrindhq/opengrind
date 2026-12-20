## The question {#question}

Design the classes that work out what a trader pays for a trade. A broker takes a few small charges on every trade.

Brokerage is the broker's own fee. The exchange fee is what the exchange, the market the trade is made on, takes. Stamp duty is a government charge on buying shares. Service tax is a tax on the broker's and the exchange's fees.

Which charges apply depends on the segment: a kind of trade with its own list of charges. Shares bought and sold the same day are one segment. Options, contracts to buy or sell later at a set price, are another.

Each charge has a rule, such as a share of the trade's value with a cap, or a flat fee. The broker changes its rates often, and customers on a plan pay less on some charges.

We'll follow one trader, Mira, through one day at one broker. The broker's rate card, the list of every segment's charges, has two segments. Equity-intraday is shares bought and sold the same day, and options is options. Mira sells intraday shares worth 10,000,000 cents.

{{figure: receipt}}

{{fig:receipt}} shows what she reads: one line per charge, then the total. Every amount is in cents, and the lines add up exactly to the total. Making that true, on every trade, is most of the work.

Here's one problem to keep in mind. Later in the day Mira moves to the pro plan, which caps her intraday brokerage at 1000 cents. She makes the same sell.

{{figure: mira-pro}}

At 300 per million, the card's brokerage on her sell is 3000 (10,000,000 times 300, over a million), capped at 2000. Her plan's is 1000.

Service tax is 18 percent of brokerage and the exchange fee. Is service tax worked out on 2000 or on 1000, and what is her total? Step 11 answers it.

## What we're building {#scope}

Ask before you draw a class. A test program checks your design by calling one class, ChargeCalculator, and comparing its answers.

| You ask | They say |
|---|---|
| How exact must money be, and how are rates written? | Every amount is a whole number of cents, and a trade is worth 1 to 100,000,000,000 cents. A rate is in parts per million: 300 is 0.03 percent. Each amount rounds to the nearest cent, and exactly half a cent rounds up. |
| Where do rates live, and how do they change? | They are set through calls while the program runs, per segment and charge. Setting a charge again replaces its rule and keeps its place. Be ready to say where they would be stored. |
| What kinds of charge are there? | A share of the trade's value, with or without a cap, and a flat fee. Some charges apply only to buying or only to selling, and some are taxes on other charges of the same trade. |
| What does the customer see? | One line per charge, in the order the charges were first set, then the total. The lines add up exactly to the total. |
| What happens to a request that makes no sense? | A set call returns false and changes nothing. A quote that can't be priced gives an empty list: an unknown segment, a side that isn't buy or sell, or a value out of range. |
| Do trades have dates, or more than one currency? | No. One currency, and every quote uses the rates as they are now. |
| Will different customers pay different amounts? | Later, yes. Customers will pick plans. Design so they fit without changing the rate card. |
| Can two calls come at once? | The tests make one call at a time. Be ready to say what goes wrong when rates change while quotes run. |

So we build a calculator that keeps each segment's charges as rules, changed while it runs. It prices a trade as one whole-cent line per charge, adding up to the total. A new segment or kind of charge must fit without editing the pricing code.

Two promises sit above the rest: a refused call never throws, and the same calls give the same lines in Java and in Python.

We leave out orders, accounts and currencies: a trade is a segment, a side and a value. Fees per lot, rates with start dates, a database and many threads are out too. Go deeper says what each would change.

These are the broker's rates on Mira's day, and the step that brings each in.

| Segment | Charge | Rule | Step |
|---|---|---|---|
| equity-intraday | brokerage | 300 per million, at most 2000 cents | 1, cap in 3 |
| equity-intraday | exchange | 35 per million | 4 |
| equity-intraday | stamp | 30 per million, buys only | 7 |
| equity-intraday | service-tax | 18 percent (180,000 per million) of brokerage and exchange | 8 |
| options | brokerage | flat 2000 cents, cut to 1500 | 2, cut in 4 |
| options | exchange | 530 per million | 2 |

## Step 1: Count money in whole cents {#cents}

Mira buys intraday shares worth 5,000 cents, which is 50.00. Brokerage is 0.03 percent, exactly 1.5 cents, so she should pay 2. But work it out in floating point, numbers with a decimal point that store most fractions only approximately, and 5000 times 0.0003 is 1.4999999999999998. That rounds to 1.

> Think first: Brokerage on Mira's 5,000-cent buy is exactly 1.5 cents. How do we get 2, every time, in both languages?

{{figure: rounding}}

{{fig:rounding}} tries the ways people reach for first, on two of her buys. A double, the floating-point number of both languages, can't hold 0.0003 exactly, so the product falls just short of 1.5.

Working it out exactly and calling the language's round fails another way. On a 15,000-cent buy, brokerage is exactly 4.5. Python's round sends a half to the even number and gives 4. Java's Math.round gives 5, so the two languages would charge different cents.

So keep every amount as a whole number of cents, and every rate as a whole number of parts per million. Then the only step that isn't exact is one division by a million, done in one place.

The share of the trade's value at a rate is the value times the rate, plus half a million, divided by a million and rounded down. Adding the half first makes exactly half a cent go up, and anything less go down. That is **round half up**: to the nearest cent, with a half going up, as the requirements say.

{{code: PercentFee.share}}

It lives in PercentFee, the class for a charge that is a share of the trade's value. For now that class holds only this. Java's / cuts off the fraction and Python's // rounds down. They agree because no value here is below 0.

On Mira's 5,000 cents at 300: 1,500,000 plus 500,000 is 2,000,000, so 2. On 15,000 cents it is 4,500,000 plus 500,000, which is 5,000,000, so 5.

A trade can be worth 100,000,000,000 cents, more than an int's 2,147,483,647, so every amount is a long, a 64-bit whole number. In PercentFee, the largest value times a million is 100,000,000,000,000,000, well under a long's 9,223,372,036,854,775,807. A tax's base is a sum of a few lines, so it stays far below a long's limit. Python's whole numbers have no limit.

BigDecimal, Java's exact decimal type, would also be right, but a long does the same with plain arithmetic, in both languages.

The class map at the bottom of each step grows by what that step adds.

{{figure: map@cents}}

The cost: rates must be given in parts per million, so a rate finer than that can't be written.

One kind of charge can be worked out. Options charge a flat fee, which is a second kind.

## Step 2: Give every kind of charge one method {#rules}

Mira also trades options, where brokerage is a flat 2000 cents whatever the trade's size. That is a second kind of charge. The brief promises more: caps, and taxes on other charges.

> Think first: Options pay a flat fee and shares a share of the value. How does the code that adds charges up treat the two?

| Option | Verdict |
|---|---|
| A kind field on each charge, and a switch on it where amounts are added | Works at a cost: right for two kinds, but every new kind is an edit to the loop every quote goes through |
| A class per segment that works out all of its charges | Breaks: the broker sets rates while running, and a new segment would need new code and a release |
| A small class per kind of rule, all with one method | Our pick |

{{figure: kinds}}

A charge is worked out by a rule. Every kind of rule answers one question: how many cents on this trade? That is one method, amount. {{fig:kinds}} sets it beside the switch.

amount is handed the trade's value and sofar, the breakdown of the charges worked out before this one, which step 5 builds. Only a tax reads sofar, from step 8. We pass it now so that no rule's method has to change then.

In Java the rules share an interface, FeeRule: a type that names the methods a class must have, not how they work. In Python any object with amount will do.

```java
interface FeeRule {
    long amount(long value, Breakdown sofar);
}
```

```python
def amount(self, value, sofar):  # any object with this method is a rule
    ...
```

FlatFee answers its cents, whatever the value.

{{code: FlatFee}}

PercentFee answers the share of the value at its rate.

{{code: PercentFee.amount}}

The code that adds charges up will call amount and never ask which kind it has. A new kind of charge is then one new class beside these, and nothing that calls them changes. Rules with one method, each in a class of its own so one can stand in for another, are the **strategy pattern**.

A flag on PercentFee that makes it flat breaks: the rate is then meaningless half the time, and the next kind needs another flag in the same class.

Options brokerage, a flat 2000, is 2000 on a 500,000-cent buy, and on any other. The options exchange fee, 530 per million, is 265 on the same buy.

{{figure: map@rules}}

The cost: one small class per kind of rule, and an interface in Java.

Mira's 10,000,000-cent sell gives 3000 of brokerage. The broker never charges more than 2000.

## Step 3: Wrap any rule in a cap {#cap}

Mira sells shares worth 10,000,000 cents. Intraday brokerage at 300 per million is 3000, but the broker caps it at 2000. Nothing so far knows a cap.

> Think first: Brokerage is 300 per million but never more than 2000 cents. Where does the cap live?

| Option | Verdict |
|---|---|
| A cap field on PercentFee | Works at a cost: it fits today, but a flat fee or any later kind that wants a cap needs the same field and check again |
| A rule that wraps any rule | Our pick |

A cap isn't a kind of charge. It is "this rule, but never more than that". So CappedFee holds another rule and a cap. It asks the inner rule, and answers the smaller of the two.

{{code: CappedFee}}

It is a rule itself, so anything that takes a rule takes a capped one. Intraday brokerage is a PercentFee inside a CappedFee. A class that wraps another of the same kind, keeps its method and adds a little is a **decorator**.

{{figure: wrapped}}

In {{fig:wrapped}}, Mira's 15,000-cent buy gets 5 from the inner rule, under the cap, so 5. Her sell gets 3000, so 2000.

Capping the whole trade's total breaks: it would also cut the exchange fee.

{{figure: map@cap}}

The cost: a capped charge is two objects, and a reader must look inside to see the rate.

The rules exist, but nothing holds them by segment. And the broker changes them during the day.

## Step 4: Keep each segment's charges on a rate card {#rate-card}

The broker sets its rates while the program runs. During Mira's day it cuts options brokerage from a flat 2000 to a flat 1500, with no release. Her options line must stay where it was.

> Think first: The broker cuts options brokerage to 1500. What happens to the line's place, and does anything need a release?

A RateCard keeps, for each segment, its charges in the order they were first set. A Charge pairs a name with its rule. Each segment's charges sit in an ordered map: a table from names to charges that remembers the order the names went in. So the card can find a charge by its name and still walk them in order.

| Option | Verdict |
|---|---|
| Java's HashMap | Breaks: with a few more names it comes out in an order that has nothing to do with the order set. For example, try brokerage, exchange, stamp and service-tax: Java gives brokerage, stamp, exchange, service-tax |
| Remove the old charge and add the new one | Breaks: the replaced charge moves to the end, so the lines change order after a rate change |
| An ordered map, with the rule swapped in place | Our pick |

In Java the ordered map is a LinkedHashMap. Python's dict already keeps the order of insertion. put adds a new name at the end. For a name the segment already has, it swaps the rule on the same Charge, so the charge keeps its place.

{{code: RateCard.put}}

The segments sit in a plain map, since nobody reads them in order. A segment exists once it has a charge, so a new instrument is new data, never new code.

{{figure: card}}

{{fig:card}} shows the card after set-up, each segment's charges in the order set. After the cut, options brokerage is a flat 1500, still first.

Reading the rates from a constant in the code breaks: we were told they change while the program runs, without a release.

{{figure: map@rate-card}}

The cost: each segment is a map of its own, and a lookup by segment comes before every quote.

The card holds every rule in order. Nothing yet works a trade's charges out together.

## Step 5: Round each line, then add the lines {#breakdown}

Mira buys 15,000 cents of intraday shares. Brokerage, at 300 per million, is exactly 4.5 cents, and the exchange fee 0.525. Rounded on their own they are 5 and 1, which add to 6. Their exact sum, 5.025, rounds to 5.

Intraday, the exchange fee is 35 per million, so 15,000 cents gives 15,000 times 35, over a million, which is 0.525.

> Think first: Brokerage is 4.5 cents and the exchange fee 0.525. What does Mira see, and why must the total be 6?

{{figure: lines}}

The customer reads the lines, so the lines must add up to the total. {{fig:lines}} shows the two ways. Round only the exact total, and it says 5 while the lines say 5 and 1.

So each charge is rounded once, on its own, inside its rule. A Breakdown keeps each charge's whole-cent amount by name, in the order added. Its total is the sum of those lines, and nothing else. text writes one line per charge, a name, a space and the cents, then the total.

{{code: Breakdown}}

get answers a charge's line, or 0 for a charge with no line; a tax uses it in step 8. The map inside is ordered, as the card's is, so the lines come out in the order the card adds them.

The card prices a trade with a method, price. It makes a new Breakdown, walks the segment's charges in order, and adds each charge's amount to it. Step 11 shows price whole, when its last line arrives.

Showing the exact total as 5.03 breaks: 5.03 cents can't be charged, and 5 and 1 still don't add up to it.

Mira's 15,000-cent buy reads brokerage 5, exchange 1, total 6. Before service tax exists, her 10,000,000-cent sell reads brokerage 2000, exchange 350, total 2350.

{{figure: map@breakdown}}

The cost: a total can differ from the exact sum by up to half a cent a line. The requirements ask for that, and the difference shows in the lines.

The card can price a trade. The tests don't call the card, and nothing checks what they send it.

## Step 6: Check every request at the front {#front}

Someone sets a rate of 1,000,001 per million, more than the whole trade. Someone else names a charge total, and its line would read like the real total. Nothing refuses either.

> Think first: A rate of 1,000,001 per million arrives. Who refuses it, and what is left changed?

The tests call one class, ChargeCalculator, so it is the one front door. It checks each request, builds the rule the request describes, and passes it on. The card behind it trusts what it is given.

{{code: ChargeCalculator.setPercent}}

Names must not be empty, and no charge may be called total. Rates are 0 to a million, cents 0 to a billion, and a cap is -1 for none. Three small checks, named, isRate and isCents, say so. setFlat has the same shape, and builds a FlatFee.

quote hands its request to price, which needs buy or sell and a value from 1 to 100,000,000,000. Then price asks the card, which answers nothing for a segment it doesn't have, so the quote is an empty list. One small class in front that checks calls and passes them on is a **facade**.

{{figure: refused}}

{{fig:refused}} follows the requests.

| Request | Answer |
|---|---|
| A rate of 1,000,001, a cap of -2 or a cap of 1,000,000,001 | false |
| A charge called total, an empty segment, or flat cents of -1 | false |
| A quote with side hold, or a value of 0 or 100,000,000,001 | an empty list |
| A quote for a segment with no charges yet, such as equity-delivery | an empty list |
| A quote for Equity-Intraday, since names keep their case | an empty list |
| 100,000,000,000 cents intraday, with only brokerage and exchange set so far | brokerage 2000, exchange 3500000, total 3502000 |

Letting the rule classes check their numbers and throw breaks: we were told a refused call never throws. Checking in every class works at a cost: the same rules in several places drift apart.

{{figure: map@front}}

The cost: every request passes through one more class, and the checks for each call sit in one place.

Every charge applies to every trade. Stamp duty is charged on buys only.

## Step 7: Let a charge apply to one side only {#one-side}

The broker adds stamp duty, 30 per million, charged on buys only. Mira buys and then sells 10,000,000 cents of shares. Her sell must have no stamp line at all.

> Think first: Stamp duty is for buys only. What does Mira's sell show for stamp, and which class decides?

| Option | Verdict |
|---|---|
| A rule that wraps another and answers 0 on the other side | Breaks: the sell would show a line of stamp 0, and we were told a charge that doesn't apply has no line |
| A side on the Charge, checked before its rule is asked | Our pick |

Whether a charge applies isn't how much it is, so it doesn't go in a rule. A Charge gains a side: buy, sell or both, and both for a new charge. appliesTo answers for one trade's side.

{{code: Charge}}

restrict sets the side of a charge the segment has, and answers false for one it doesn't. ChargeCalculator.setSide checks that the side is buy, sell or both, then asks the card.

{{code: RateCard.restrict}}

The card's walk skips a charge that doesn't apply, so it has no line, not a line of 0. Setting stamp's rule again keeps buys only, since put changes only the rule. A segment where nothing applies to this side still answers total 0, unlike an unknown segment, which answers nothing.

{{figure: sides}}

In {{fig:sides}}, Mira's buy reads brokerage 2000, exchange 350, stamp 300, total 2650. Her sell reads brokerage 2000, exchange 350, total 2350. Her 15,000-cent buy has stamp 0: a line, since stamp applies, rounded down to 0.

A side of short is false. So is a side set on a charge called clearing, which the segment doesn't have.

Storing buys and sells as two segments works at a cost: every charge on both is set twice, and a rate change can miss one copy.

{{figure: map@one-side}}

The cost: one more field on each charge, and one more check per charge in the walk.

Every charge so far is worked out from the trade's value. Service tax is worked out from other charges.

## Step 8: Tax the charges already on this trade {#taxes}

The broker adds service tax, 18 percent of brokerage and the exchange fee. On Mira's sell, brokerage is 2000 after its cap. Work it out from the value and the rates, and brokerage is 3000 and the exchange fee 350, so the tax is 18 percent of 3350, 603. That taxes 1000 cents of brokerage she never paid.

> Think first: Brokerage on Mira's sell is 3000 by the rate and 2000 after the cap. What is service tax on, and where does it find it?

A tax must read the amounts this trade was actually charged. Those are the lines already in the breakdown, and the card hands the breakdown so far to every rule. This is the second argument amount has carried since step 2.

So TaxFee keeps a rate and the names it is on. It adds their lines from the breakdown, and takes the share once, through the same PercentFee.share.

{{code: TaxFee}}

A named charge with no line on this trade, such as stamp on a sell, counts as 0, since get answers 0. A tax is a line itself, so a tax can be on another tax. TaxFee is one more rule class: the card and the breakdown don't change.

{{figure: tax-reads}}

{{fig:tax-reads}} walks Mira's sell. Brokerage adds 2000 and exchange 350, and stamp is skipped. Service tax reads the two lines, 2350, and 18 percent of that is 423.

| Trade | brokerage | exchange | stamp | service tax | total |
|---|---|---|---|---|---|
| sell 10,000,000 | 2000 | 350 | no line | 423 | 2773 |
| buy 10,000,000 | 2000 | 350 | 300 | 423 | 3073 |
| buy 15,000 | 5 | 1 | 0 | 1 | 7 |

Service tax isn't on stamp, so the large buy's tax is 423 too. On the small buy it is 18 percent of 6, 1.08, so 1. Had the broker also taxed stamp, the large buy's tax would be 477. A cess, an extra small tax, of 1 percent on service tax would be 4.23 on the sell, so 4.

Adding the tax to the total at the end breaks: the tax has a line of its own, and another tax may be on it.

{{figure: map@taxes}}

The cost: a tax depends on what came before it in the walk. The order of the charges now matters to the amounts, not only to the customer.

Nothing stops a tax from naming a charge that comes after it, or one that names the tax back.

## Step 9: Let a tax name only charges before it {#tax-order}

Someone sets a rule that makes the exchange fee read service tax, while service tax already reads the exchange fee. Each needs the other first. The walk reaches the exchange fee before service tax has a line.

> Think first: Why can the walk work every charge out in a single pass, and where is that made sure?

The walk works charges out once, in order, so a tax can only read charges before it. Letting a tax name any charge breaks quietly. A charge after the tax has no line yet, so it counts as 0, and the tax comes out too small with no error.

| Option | Verdict |
|---|---|
| Sort the charges by what they read, at every quote | Works at a cost: a sort on every quote, a loop to find and report anyway, and lines that no longer follow the order set |
| Refuse, when a tax is set, any name not before its place | Our pick |

So we check when the tax is set, not when a trade is priced. Every name it is on must be a charge of the segment that comes before its place. A tax that is new goes at the end, so every charge already there comes before it. comesBefore asks the card exactly that.

{{code: RateCard.comesBefore}}

setTax adds the rest. A tax may not be on itself, name a charge twice, or be on nothing.

{{code: ChargeCalculator.setTax}}

Then the order the charges were set is always an order in which each comes after everything it reads. That is a **topological order**, and one pass in it is always enough.

{{figure: looking-back}}

{{fig:looking-back}} shows the intraday order and what the front answers. Each of these is false:

- the exchange fee as a tax on service tax
- service tax on itself
- service tax on brokerage twice
- service tax on clearing, which the segment lacks
- a new cess on nothing

A cess on service tax, set after it, is allowed. It is an aside: the day's card has no cess, so Mira's sell stays at total 2773. With a 1 percent cess her sell would read cess 4, total 2777.

Checking the order when a trade is priced works at a cost. The bad tax is stored, and every later quote of that segment fails instead of the one bad call failing now.

{{figure: map@tax-order}}

The cost: a broker must set a tax after the charges it reads. To move a charge's place, it is set again under a new name.

Every customer pays what the card says. Customers are about to pick plans.

## Step 10: Let a plan fix or cap a charge {#plan}

Mira moves to the pro plan. It caps her intraday brokerage at 1000 cents and waives (sets to 0) her options brokerage. The card must stay as it is for everyone else.

> Think first: The pro plan caps intraday brokerage at 1000. What does the plan keep, and what does it hand the card?

| Option | Verdict |
|---|---|
| A copy of the rate card for each plan, edited | Breaks: a later rate cut reaches the card but not the copy |
| A subclass of RateCard for each plan | Breaks: a new plan would be a new class and a release, and plans are set while the program runs |
| A list of changes that turns the card's rule into the plan's | Our pick |

With a copy, cut intraday brokerage to 50 per million, and the card says 500 on Mira's sell while pro's copy still says 1000.

A Plan keeps, per segment and charge, at most one change: a flat amount or a cap. A later change of either kind replaces the earlier one.

{{code: Plan.flat}}

{{code: Plan.cap}}

adjust takes the rule the card has and gives back the rule this plan uses. That is a FlatFee for a flat, the card's rule inside a CappedFee for a cap, or the card's rule untouched.

{{code: Plan.adjust}}

So a plan is built from the rules we have, and never copies a rate, so it follows the card's changes. ChargeCalculator keeps the plans by name and makes one at its first change.

{{code: ChargeCalculator.planFlat}}

planCap has the same shape. A quote with no plan, or a plan nobody set, uses an empty Plan that changes nothing. That is a **null object**: it stands where a missing plan would be, so the pricing never checks for one.

{{figure: pro}}

{{fig:pro}} lists pro's changes, and both calls return true. Mira's options buy under pro reads brokerage 0, exchange 265, total 265, where without a plan, after the cut to 1500, it is 1765 (1500 plus 265). A plan named basic that nobody set gives the same as quote, and an empty plan name is false.

Two more cases, each tried on its own. A cap of 500 set after the flat 0 replaces it: brokerage 500, total 765, which is 500 plus 265. A change for a segment such as futures, which has no charges yet, is kept. Its quote stays empty until futures has one.

{{figure: map@plan}}

The cost: each charge in the walk will now ask the plan first, a lookup per charge.

A plan can change a charge. It doesn't yet say when, and Mira's service tax depends on it.

## Step 11: Change each rule just before it is worked out {#plan-order}

This is the problem from the start. Mira, on pro, sells 10,000,000 cents of shares, and her brokerage is 1000. Is her service tax on the card's 2000 or on her 1000?

> Think first: Mira's plan caps brokerage at 1000. In what order are the plan, the side and the tax applied, and what is her total?

The card walks the charges in order. For each one it first asks whether it applies to this side, from the card, never from the plan. Then it asks the plan for the rule to use, works that rule out, and adds the line.

{{code: RateCard.price}}

So the plan's 1000 is in the breakdown before service tax reads it.

A plan can change a tax too. A flat means the tax ignores what it would have read. A cap leaves it reading the lines, then trims the result.

{{figure: two-orders}}

{{fig:two-orders}} sets this beside the plan applied to the finished breakdown. There service tax stays 423, a tax on 1000 cents of brokerage she was never charged.

In the walk, her brokerage is 1000: its 3000 capped at 2000 by the card and at 1000 by the plan. Exchange is 350, and stamp is skipped. Service tax is 18 percent of 1350, 243.

| Her sell | brokerage | exchange | service tax | total |
|---|---|---|---|---|
| no plan | 2000 | 350 | 423 | 2773 |
| pro, plan after the walk | 1000 | 350 | 423 | 1773 |
| pro, plan in the walk | 1000 | 350 | 243 | 1593 |

Letting the plan add stamp to a sell breaks: we were told the card alone decides which side a charge applies to. Had pro set stamp to a flat 1, her buy would have stamp 1, and her sell still no stamp line.

The front gains quotePlan, which finds the plan by name or the empty one. quote and quotePlan both go through price, which checks the side and the value, then asks the card.

{{code: ChargeCalculator.price}}

{{code: ChargeCalculator.quotePlan}}

{{figure: twist-plans}}

{{fig:twist-plans}} sums up what plans changed: one new class, and two that each gained a little. The four rules and Breakdown stay as they were.

{{figure: map@plan-order}}

The cost: the plan is asked once per charge per quote, even when it changes nothing.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the top. ChargeCalculator checks every request and keeps the plans. RateCard keeps each segment's charges in order, and its walk prices a trade into a Breakdown.

Each Charge holds a name, a side and a FeeRule. The four rules answer one method, amount, and only PercentFee.share rounds. A Plan swaps or wraps a rule just before it is worked out.

{{figure: mira-sell}}

{{fig:mira-sell}} follows her sell on pro from the front down to each rule. Look at where the plan changes brokerage to 1000.

Each class has one reason to change. A new segment is data. A new kind of charge is one rule class. A new kind of plan change is a branch in adjust and one more call on the front.

## In the interview {#interview}

Write the methods that carry a rule, and name the rest. One way to use 45 minutes: 5 on scope, 12 on steps 1 to 3, 10 on steps 4 to 6, 10 on steps 7 to 9, and 8 on steps 10 and 11.

Say early why rates are parts per million and where the one rounding is. Write PercentFee.share, CappedFee.amount, TaxFee.amount, RateCard.price and Plan.adjust in full, since those are where people slip.

If time runs short, speak the front's checks, but trace Mira's sell on pro through the walk. Then expect a push: fees per lot, rates with dates, or rates changing while quotes run.

What each level should show:

{{levels}}

## Recap {#recap}

Each turn of Mira's day broke the design once.

1. Her 50.00 buy: whole cents, rates per million, one rounding.
2. Her options: every kind of charge answers amount.
3. Her large sell: a cap that wraps any rule.
4. The broker's rate cut: a card of charges in order, the rule swapped in place.
5. Her small buy: each line rounded, the total their sum.
6. The bad requests: one front that checks.
7. Stamp duty: a side on the charge, and no line on the other side.
8. Service tax: a rule that reads the lines before it.
9. A tax on a later charge: refused when it is set.
10. The pro plan: a change that swaps or wraps the card's rule.
11. Her sell on pro: the plan changes each rule just before it is worked out.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### A fee per lot traded {#per-lot}

"Options will now pay a fee per lot traded, not a share of the value. What changes?" A lot is the fixed number of contracts an option trades in.

{{figure: twist-per-lot}}

It looks like one new class, PerLotFee, and it is not. amount is handed only the value, and a fee per lot needs the number of lots. So amount takes a small Trade instead, its value, side and lots. Every rule class changes its signature once, in Java and in Python.

Then PerLotFee is cents times lots. ChargeCalculator gains a set call, and a quote that takes lots. The card's order, Breakdown and Plan stay, and a plan's cap wraps the new rule with no new code.

### Rates that start on a date {#effective-dates}

"Rates change on the first of next month, and a trade made before then must still be priced at today's rates. What changes?"

{{figure: twist-effective-dates}}

Each Charge keeps its rules and sides, each with the date it starts. The walk picks the one in force on the trade's date. That date comes in with the trade, never from a clock, so a quote can be repeated and tested.

The front checks that a date is valid and that a new rate doesn't start before the last one. The rule classes, Breakdown, Plan and the order stay.

### Changing rates while quotes run {#live-updates}

Say the team cuts brokerage and then raises service tax, while a quote is walking the card.

{{figure: race}}

{{fig:race}} shows what goes wrong. The quote reads the old brokerage, then the new tax, and prices a breakdown that was never true. A charge added mid-walk usually throws, as Java's map and Python's dict are not safe to change while walked. With two threads they can also break silently.

The fix is to build each change on a copy of the card and swap in one reference, the one field that points at the live card. A quote reads that field once, so it reads one card from start to end and never waits.

{{figure: swap}}

{{fig:swap}} shows it. A card is a few dozen small objects, so a copy takes microseconds. The copy needs fresh Charge objects too, since put and restrict change a Charge in place. Plans need the same copy and swap: Plan.flat drops the cap before it sets the flat, so a quote in between sees neither.

Two changes at once still need a lock, a guard only one thread can hold, while a copy is built. Our code has neither the copy nor the lock, since the tests make one call at a time.

### Where the rates are stored {#stored-rates}

Everything lives in memory, so a restart loses every rate and plan. A database version keeps a table with a row per segment and charge.

{{figure: rate-rows}}

A row holds the charge's kind, rate, cap, side, the names a tax is on, and its place. At start the card is loaded through the same calls, in place order, so the checks run again. Each change is written to the table, then applied.

Plans have a table of their own, and a restart keeps what the tables hold.

### In a machine coding round {#coding-round}

A machine coding round asks for code that runs, in two hours: 95 minutes for the three parts, and the rest to test and tidy. Write a file for each class: the four rules, Charge, RateCard, Breakdown, Plan and ChargeCalculator. Python keeps the rules together in `fees.py`.

{{timeplan}}

Get the rates and the breakdown right first, then sides and taxes, and plans last. Write a demo that prints Mira's sell with and without pro. Expect "where does rounding happen?" (step 1), "where does a new kind of charge go?" (step 2) and "when is the plan applied?" (step 11).

### In an implementation round {#stage-by-stage}

The work comes in three parts, each adding to the last.

Rates and the breakdown is steps 1 to 6. Its traps are half a cent, two lines that make 6, a charge called total, and a replaced charge keeping its place.

One side and taxes is steps 7 to 9: total 0 when nothing applies, a tax on a capped charge, and a tax on a later charge. Plans is steps 10 and 11: a plan made before the charge exists, and a plan that can't change a side.
