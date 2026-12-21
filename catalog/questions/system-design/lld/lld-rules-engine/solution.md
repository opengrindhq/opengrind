## The question {#question}

A finance team checks its staff's expenses against rules. One rule says no expense may be over 10.00. Another says nobody may claim gifts. A third caps what one person spends in a month.

We design the engine that holds the rules and says what each rule makes of each expense. New kinds of rule will come, and must not change the code that judges.

We follow one January. Ann and Bob file expenses before any rule exists. Amounts are whole cents, a hundredth of the money unit, so 1500 cents is 15.00. Floating point can't add 0.10 and 0.20 exactly. A month is a whole number: 1 is January, 2 February.

| Record | Owner | Category | Amount, cents | Month |
|---|---|---|---|---|
| e1, Ann's lunch | ann | food | 1500 | 1 |
| e2, Ann's gift | ann | gifts | 200 | 1 |
| e3, Bob's taxi | bob | taxi | 900 | 1 |

More records arrive later. The team's rules have ids: big limits one expense to 1000 cents, and no-gifts blocks gifts and casino. The rule month caps one person's month at 2000 cents.

One problem to keep in mind. Ann's lunch and gift come to 1700, under the monthly limit. Say her 600-cent taxi arrives: all three of her January records then break the rule month. Step 7 says why the lunch's answer changes though the lunch didn't.

{{figure: records-and-rules@ask}}

## What we're building {#scope}

A **record** is one expense; the code calls it an Item. Its owner is the person who filed it, and its category says what it was for. A **rule** is a check the team sets up. Its answer about one record is a **verdict**, one word: triggered when the record breaks the rule, passed when it doesn't.

Each rule is of a **kind**, the sort of check it is: over, blocked, and later monthly-total. Its **parameters** are the text values that set it up, such as a limit. Before you design, ask the team:

| You ask | They say |
|---|---|
| What calls does the engine take? | The six at the top of the table below; the rest come later in the round. |
| What does a record hold, and which are turned away? | An id, an owner, a category, whole cents and a month from 1. A negative amount, a refund, is fine. An empty id, owner or category, a month below 1 or a used id gets false. |
| How is a rule configured? | By a kind name and text parameters. over takes one whole number, its limit; blocked one or more non-empty categories. A used or empty id, an unknown kind or parameters that don't fit get false. |
| When does a rule trigger, and is the limit itself too much? | over triggers strictly above its limit, so the limit itself passes. blocked triggers on an exact match, capital letters counting. Otherwise the verdict is passed. |
| Do I judge a record when it arrives, or when I am asked? | When asked, against everything there at that moment. Rules and records may come in any order. |
| In what order do the lists come, and what about an id that isn't there? | Rules and records each in the order added. An unknown id gets the empty string or an empty list. Nothing throws. |
| How big is it, and is anything random, saved or shared? | A batch of a few thousand records and a few dozen rules. Nothing is random, nothing is saved, and one call comes at a time. |

This page writes names the Python way: add_record, where Java writes addRecord. A string is text, '' is the empty string, and names are written without quotes. An int is a whole number and a long a larger one. A list is written in square brackets, [big, no-gifts], and [] is the empty list.

| Call | Takes | Answers |
|---|---|---|
| RulesEngine | nothing | an engine with no rules and no records |
| add_record | record_id: string, owner: string, category: string, cents: long, month: int | true, or false if nothing was added |
| add_rule | rule_id: string, kind: string, params: list of strings | true, or false if nothing was added |
| verdict | record_id: string, rule_id: string | triggered or passed; '' if either is not there |
| triggered | record_id: string | the ids of the rules whose verdict on it is triggered, in the order added |
| flagged | rule_id: string | the ids of the records on which its verdict is triggered, in the order added |
| total (step 7) | owner: string, month: int | the sum of that owner's amounts that month, in cents |
| add_raw_record (step 8) | as add_record, but amount: string in place of cents | true or false |
| failed (step 9) | rule_id: string | the ids of the records it could not judge |
| disable_rule, enable_rule (step 10) | rule_id: string | true, or false if nothing changed |

triggered is both a verdict word and a call. The code on this page is the reference: the tested code, in Java and Python, with 40 tests. A side run is a changed copy of the Python reference, run against those tests.

The reference has no randomness, no clock and no disk. It has no thread, a second line of work running at once, and no lock, a guard only one call holds at a time. So every claim holds for one call at a time, and a restart loses everything.

So we build these:

- Records in the order added, and rules made from a kind and text parameters, bad ones refused.
- Each rule's verdict on each record, and the two lists, in the order added.
- A rule over one owner's month, where a later record changes an earlier verdict.
- Records whose amount can't be read, kept and reported, and a switch for a rule.

"Configuration" is just the add_rule call: a kind name and a list of strings. No file is read and no condition language is parsed, so nothing needs a sandbox. Removing or changing a rule or a record is out. Severity, a 30-day window, a rule with a bug and two calls at once come in Go deeper.

## Step 1: Keep the records in the order they came {#records}

Ann's lunch and gift and Bob's taxi go in. A second e1, this time Bob's, and a record in month 0 must answer false and change nothing. A negative amount, a refund, is fine.

> Think first: The engine is empty. add_record(e1, ann, food, 1500, 1), add_record(e2, ann, gifts, 200, 1) and add_record(e3, bob, taxi, 900, 1) come first. What do add_record(e1, bob, taxi, 50, 1) and add_record(e9, ann, food, 300, 0) answer, and why?

Here is a sketch of Item's first version; step 8 adds one more field.

```java
class Item {
    final String id;
    final String owner;
    final String category;
    final long cents;
    final int month;
}
```

```python
class Item:
    def __init__(self, id, owner, category, cents, month):
        self.id = id
        self.owner = owner
        self.category = category
        self.cents = cents
        self.month = month
```

ItemStore keeps the items in a lookup from id to item that remembers the order added: Java's LinkedHashMap, or a Python dict. A used id is found at once, and lists come out in order.

{{code: ItemStore.add}}

add checks every field before it stores anything, so a refused add changes nothing. RulesEngine's add_record makes an Item and hands it on. RulesEngine is a **facade**: one thin front that mostly passes each call to the class that does the work.

So add_record answers true for e1, e2 and e3. Bob's e1 answers false, though it is his: the id alone decides. e9, in month 0, answers false. The store holds three items, in the order e1, e2, e3.

{{figure: five-adds}}

| Option | Verdict |
|---|---|
| A plain list of records, searched for a used id | Works at a cost: the same answers, but every add and every lookup walks a list of a few thousand records |
| An ordered lookup from id to item | Our pick |

Letting a used id replace the old record breaks: we were told a used id is turned away. In a side run Bob's e1 answers true, Ann's lunch is gone, and 4 of 40 tests fail. Turning away a negative amount breaks: a refund is kept, and 4 tests fail.

{{figure: map@records}}

The cost: each id is kept twice, as the lookup key and inside the item. Next, the team wants a limit of 1000 cents on any one expense, and nothing judges a record yet.

## Step 2: Make a rule an object with one method {#one-rule}

The team adds big, a limit of 1000 cents. Ann's 1500-cent lunch must be triggered and her 200-cent gift passed. More kinds will follow, and the code that judges records must not change for them.

> Think first: Big is a limit of 1000 cents, and it triggers only when an amount is strictly above its limit. What does big say about Ann's 1500-cent lunch, her 200-cent gift, and a record of exactly 1000 cents?

A rule is an object with one method, check. It takes a record and answers a word. Verdict holds those words in one place, two of them for now: triggered and passed.

Java writes the shape as an interface, Rule, a promise of methods a class keeps: `String check(Item item)`. Python has no interface, and any object with check will do. Step 7 changes what check takes.

OverLimit keeps its limit and triggers only above it. A sketch of its first check:

```java
public String check(Item item) {
    return item.cents > limit ? Verdict.TRIGGERED : Verdict.PASSED;
}
```

```python
def check(self, item):
    return Verdict.TRIGGERED if item.cents > self.limit else Verdict.PASSED
```

Whatever asks a rule calls check and never asks which kind it is. That is the **strategy pattern**: a rule passed in as an object, so the code that uses it stays the same for every kind.

Steps 2 to 4 trace a rule class on its own. add_rule becomes a real call in step 5, and verdict in step 6.

Big holds 1000. Ann's lunch is 1500, above it: triggered. Her gift is 200: passed. A record of exactly 1000 passes too, since the limit itself is allowed.

{{figure: one-limit}}

| Option | Verdict |
|---|---|
| An if on the kind name wherever a record is judged | Works at a cost: the same answers, but every new kind edits the code that judges, which the question rules out |
| One class a kind, each with check | Our pick |

Triggering at the limit too breaks: we were told the limit itself passes. In a side run an amount of 1000 is triggered, and 4 of 40 tests fail.

{{figure: map@one-rule}}

The cost: a class for each kind, however small its rule. Next, the limit arrives from the team as text, "1000", and something must turn it into a number or refuse it.

## Step 3: Let each kind read its own parameters {#parameters}

Limits are in cents, so the team's limit of 10.00 must be written 1000. Typed as 10.00, or with no number at all, it must answer false. no-gifts blocks gifts and casino, but a block with an empty category must answer false too. Every parameter arrives as text.

> Think first: over wants exactly one whole number: an optional minus, then 1 to 18 digits, each 0 to 9. blocked wants one or more categories, none empty. What do over with [10.00], over with [], blocked with [gifts, casino] and blocked with [travel, ''] each make?

Each kind has a create method. It reads its own text parameters and answers a rule, or nothing when they don't fit. That is a **static factory method**: a method that makes an object from its inputs, and can refuse to.

Item.parse_cents is the one number test, so every kind reads numbers the same way. It checks each character first, and eighteen digits always fit in a long.

{{code: Item.parseCents}}

{{code: OverLimit.create}}

{{code: BlockedCategory.create}}

blocked keeps a copy of the list, so a later change to the caller's list can't reach it. Its check is one line: the record's category is in the list, exactly, capitals counting. Step 9 shows the whole class.

over with [10.00] finds a dot: nothing. over with [] has no parameter: nothing. blocked with [gifts, casino] makes no-gifts, which says triggered for Ann's gift. blocked with [travel, ''] finds an empty category: nothing.

{{figure: text-params}}

| Option | Verdict |
|---|---|
| The language's own number reader | Breaks: Python's int takes "+5", " 5" and "1_000", and Java's Long.parseLong takes "+5". In a side run with int, 2 of 40 tests fail |
| Check the parameters in the engine, before any kind sees them | Works at a cost: the same answers, but the engine then knows what every kind wants |
| A create method on each kind, and one number test for all | Our pick |

Refusing a negative limit for over breaks: we were told over takes any whole number, and 2 tests fail. Letting blocked take one category only breaks: no-gifts blocks two, and 3 tests fail. Matching the category without case breaks: capitals count, so Gifts must pass, and 1 test fails.

{{figure: map@parameters}}

The cost: every number is checked character by character before it is read. Next, something has to find the create method from a kind's name, and a kind called nonsense must answer false.

## Step 4: Find each kind by name in a table {#kinds}

add_rule(odd, nonsense, [1]) must answer false. And a new kind should cost one class and one name, not a branch in the code that judges.

> Think first: The kinds are over and blocked, each with a create method that answers a rule or nothing. Where does add_rule(big, over, [1000]) find over's create method, and what happens to add_rule(odd, nonsense, [1])?

RuleKinds is a table, factories, from a kind's name to its create method: over to OverLimit's, blocked to BlockedCategory's. That is a **registry**: one table where each kind is entered once by name, and looked up by it.

Java gives a create method a shape, the interface RuleFactory: one method, create, from a list of strings to a rule. Python's table simply holds the functions.

{{code: RuleKinds.make}}

make(over, [1000]) finds OverLimit's create and gets big. make(blocked, [gifts, casino]) finds BlockedCategory's. make(nonsense, [1]) finds nothing, so add_rule will answer false.

{{figure: kind-table}}

| Option | Verdict |
|---|---|
| An if for each kind name in the code that adds rules | Works at a cost: the same answers in every test and the January calls, but each new kind edits that code |
| A table from name to create method | Our pick |

Throwing an error for an unknown kind breaks: we were told a refused add answers false and nothing throws. In a side run 2 of 40 tests fail.

{{figure: map@kinds}}

A new kind that needs only the record is one class and one line here; Python also adds an import line. The cost: one more place to touch for each new kind, a line long. Next, nothing keeps big, and a second rule called big must be refused.

## Step 5: Keep the rules in a book, in the order added {#rule-book}

add_rule(big, blocked, [food]) must answer false, because big is taken, and so must a rule with no id. And Ann's lunch will be asked which rules it triggers: the answer lists rules in the order they were added.

> Think first: The engine holds big (over, [1000]) and no-gifts (blocked, [gifts, casino]), added in that order. What do add_rule(big, blocked, [food]) and add_rule('', over, [5]) answer, and what is big afterwards?

RuleBook keeps each rule in a RuleSlot, which holds two fields, the rule and its id; step 10 adds a third. The slots sit in an ordered lookup from id to slot. add checks the id first, empty or used, then asks RuleKinds to make the rule. It stores the slot only if both pass.

{{code: RuleBook.add}}

get answers one slot by id, and all answers every slot in order. RulesEngine's add_rule passes the call to the book, so add_rule is now a real call.

Big is taken, so add_rule(big, blocked, [food]) answers false, and big is still the limit. The empty id answers false. The book holds big, then no-gifts.

{{figure: rule-shelf}}

| Option | Verdict |
|---|---|
| Let a used id replace the old rule | Breaks: in a side run add_rule(big, blocked, [food]) answers true, and big then judges categories, not amounts. 3 of 40 tests fail |
| Keep the rules sorted by id | Breaks: in a side run rules b, a, c come back a, b, c, and 3 tests fail |
| An ordered lookup, the id checked before anything is made | Our pick |

Java's plain HashMap breaks too: it keeps no order the code can count on, and triggered must list rules in the order added.

{{figure: map@rule-book}}

The cost: a slot object around each rule. Next, nothing answers verdict, triggered or flagged, and the records came before any rule.

## Step 6: Work out every answer when it is asked {#evaluator}

Ann's and Bob's records came before any rule. triggered(e1) must still list big, and flagged(big) must list e1. A record or a rule that isn't there must get the empty string or an empty list.

> Think first: e1 (Ann, food, 1500 cents, January), e2 (Ann, gifts, 200) and e3 (Bob, taxi, 900) came first; e9 was turned away. Then big (over 1000) and no-gifts (blocked gifts, casino) were added. What do triggered(e1), flagged(big) and verdict(e9, big) answer?

Evaluator is the class that works out answers. It holds the rule book and the store, and answers the three questions on the call. Its judge method asks the slot's rule for a verdict.

{{code: Evaluator.verdict}}

verdict answers '' if the record or the rule is missing. The store's get answers one item by id, and all every item in order.

{{code: Evaluator.triggered}}

triggered walks the rules in order and keeps those that say triggered. flagged walks the records in order, through a helper that keeps those with one wanted verdict.

{{code: Evaluator.flagged}}

{{code: Evaluator.recordsWith}}

Nothing is stored, so a rule added after the records judges them all. The evaluator never asks which kind a rule is.

triggered(e1) is [big]. triggered(e2) is [no-gifts], and triggered(e3) is []. flagged(big) is [e1], and flagged(no-gifts) is [e2]. verdict(e9, big) is '', because e9 was turned away; so is verdict(e1, nope), and triggered(nope) is [].

{{figure: verdict-grid}}

| Option | Verdict |
|---|---|
| Judge each record once, when it arrives, against the rules there then | Breaks: no rule existed when the records came, so verdict(e1, big) answers ''. In a side run that stores verdicts as add_record and add_raw_record add a record, 12 of 40 tests fail |
| Ask the rules on every call, in the order kept | Our pick |

Throwing when a record or rule is not there breaks: we were told an unknown id gets '' or [], and nothing throws. In a side run 5 of 40 tests fail.

{{figure: map@evaluator}}

The cost: every question asks the rules again. Next, the team wants a total for each owner in each month, and a rule that sees one record can't add up a month.

## Step 7: Hand every rule the store, for rules over many records {#group-total}

The rule month, of kind monthly-total, caps one owner's month at 2000 cents. Ann's January is 1700, so nothing is flagged. Her 600-cent taxi takes it to 2300, and all three of her January records must be flagged, the lunch included. Her February is a separate total.

> Think first: Ann's January holds e1 (food, 1500 cents) and e2 (gifts, 200), 1700 in all; Bob's holds e3 (taxi, 900). month triggers on a record when its owner's total that month, the record included, is above 2000. Ann's taxi e4, 600 cents in January, arrives. What does flagged(month) answer, and why is the lunch in it?

A group is one owner in one month: Ann's January, Ann's February and Bob's January are three groups. A rule over a group needs every record of the group, and check sees one. So check now takes the store as well: Rule's `check(Item item, ItemStore items)` replaces step 2's check(Item).

Every kind gets the store; over and blocked don't read it. The evaluator's judge now calls slot.rule.check(item, items). MonthlyTotal reads its limit with the same number test, and its limit must be 0 or more.

{{code: MonthlyTotal.create}}

Its check asks the store for total(owner, month): the sum of that owner's amounts that month, the record itself and refunds included. The store walks every record to sum it; step 8 shows total whole. Here is a sketch of the first check.

```java
public String check(Item item, ItemStore items) {
    return items.total(item.owner, item.month) > limit ? Verdict.TRIGGERED : Verdict.PASSED;
}
```

```python
def check(self, item, items):
    return Verdict.TRIGGERED if items.total(item.owner, item.month) > self.limit else Verdict.PASSED
```

Above the limit, every record of the group is triggered. The total is worked out on the call, so a record added later changes the earlier verdicts. The table of kinds gains one line. Java writes `OverLimit::create`, Python `OverLimit.create`; each names the method without calling it.

{{code: RuleKinds}}

total(ann, 1) is 1700 and flagged(month) is []. After the taxi it is 2300, so flagged(month) is [e1, e2, e4]. triggered(e2) is [no-gifts, month]. Bob's 900 passes.

Ann's refund e5, -400 cents in January, makes 1900, and flagged(month) is [] again. Her February food record e6 is 2500 cents, so flagged(month) is [e6] alone. add_rule(neg, monthly-total, [-1]) answers false.

{{figure: ann-january}}

| Option | Verdict |
|---|---|
| Trigger only the record that takes the total over | Breaks: in a side run flagged(month) after the taxi gives [e4] alone, and 10 of 40 tests fail |
| Group by owner only | Breaks: in a side run Ann's February 2500 flags all five of her records, and 2 tests fail |
| Keep a total for each owner and month, added to on every add | Works at a cost: the same answers in every test and the January calls. Asking is cheap, but every add must keep each total in step |
| Hand the rule the store, and sum when asked | Our pick: no state to keep in step, at the cost below |

Leaving the record itself out of its group's total breaks: we were told it is included. In a side run flagged(month) after the taxi gives [e2] alone, and 11 tests fail. Working each total out once, the first time it is asked, breaks: total(ann, 1) stays 1700 after the taxi, and 5 tests fail.

{{figure: map@group-total}}

The cost: each monthly check walks every record, so flagged(month) reads the whole batch once for each record. Next, Bob's next record arrives with its amount as text, and the text says 12x.

## Step 8: Mark a record bad when its amount can't be read {#bad-records}

Bob's gift arrives with the amount 12x. It must be kept and the call must answer true, while his "850" as text is an ordinary record. A record with a bad amount in month 0 is still turned away, and Bob's January total stays 1750.

> Think first: Bob's January holds e3 (taxi, 900 cents). add_raw_record takes the amount as text and reads it with step 3's number test. add_raw_record(b1, bob, gifts, 12x, 1), add_raw_record(e7, bob, food, 850, 1) and add_raw_record(b2, bob, food, '', 0) come. Which are kept, and what is total(bob, 1)?

{{figure: records-and-rules}}

A **bad** record is one whose amount isn't a whole number. Item gains one field, bad, true or false. Here is Item whole.

{{code: Item}}

add_raw_record reads the text with parse_cents. If it isn't a whole number, the Item is stored with 0 cents and bad set, so nothing later mistakes it for a real 0. It goes through the same ItemStore.add, so the same refusals hold and both calls share one set of ids.

{{code: RulesEngine.addRawRecord}}

So RulesEngine does one thing itself: it reads a text amount. total now leaves bad records out. A bad record holds 0, so that test changes no answer; it says what is meant.

{{code: ItemStore.total}}

12x has a letter, so b1 is stored, bad, and the call answers true. "850" is a whole number, so e7 is ordinary. b2 has an empty amount but month 0: false, as for any record. total(bob, 1) is 900 and 850, 1750; b1 adds nothing.

{{figure: raw-amounts}}

| Option | Verdict |
|---|---|
| Refuse the record | Breaks: we were told it is kept. In a side run add_raw_record(b1, ...) answers false, and 10 of 40 tests fail |
| Store 0 cents, with no field to say so | Works at a cost: the same answers now, but nothing can tell b1 from a real 0-cent record, so step 9 cannot answer error or failed |
| Store it through the same add, with bad set | Our pick |

Storing a bad record without the usual checks breaks: we were told the same refusals hold. In a side run add_raw_record(b2, bob, food, '', 0) answers true. No test catches it.

{{figure: map@bad-records}}

The cost: one field on every record, false for nearly all. Next, big, no-gifts and month are asked about b1, and two of them need its amount.

## Step 9: Answer error for a rule that needs the amount {#error-verdict}

big and month can't judge b1, so each must say error, never passed. no-gifts reads only the category, so it must still say triggered. And the team wants the list of records each rule could not judge.

> Think first: b1 is Bob's gift: bad, 0 cents, January. big is over 1000, no-gifts blocks gifts and casino, and month caps a group at 2000. What do verdict(b1, big), verdict(b1, no-gifts) and verdict(b1, month) answer, and what does failed(big) list?

Verdict gains a third word, error. OverLimit and MonthlyTotal look at bad first and answer error. Here are the three kinds whole.

{{code: OverLimit}}

{{code: MonthlyTotal}}

{{code: BlockedCategory}}

BlockedCategory never reads the amount, so it answers as usual. The test lives in the kind because only the kind knows whether it reads the amount. Leave it out of OverLimit and, in a side run, 7 of 40 tests fail, so a new kind must remember it too.

Error is a word, not an exception. Nothing in the reference catches one, so a kind that throws makes the whole call throw. failed walks the records like flagged and keeps those the rule says error on.

{{code: Evaluator.failed}}

triggered and flagged keep only triggered, so an error never shows in them. A bad record adds nothing to a total, so it changes no other record's verdict.

verdict(b1, big) is error, verdict(b1, no-gifts) triggered, and verdict(b1, month) error. triggered(b1) is [no-gifts]. failed(big) and failed(month) are [b1]; failed(no-gifts) is []. flagged(big) is [e1, e6], and flagged(month) is still [e6]: Bob's January is 1750.

{{figure: bob-row}}

| Option | Verdict |
|---|---|
| The evaluator answers error for every rule on a bad record | Breaks: in a side run verdict(b1, no-gifts) says error, and 4 of 40 tests fail |
| Throw from check on a bad record, and catch it in the evaluator | Works at a cost: the same answers in every test and the January calls, but an expected case goes through an exception |
| Each rule that needs the amount looks at bad first | Our pick |

Leaving a bad record out of every answer breaks: verdict(b1, no-gifts) must say triggered, and failed(big) must list b1. In a side run 10 tests fail.

{{figure: map@error-verdict}}

The cost: every kind that reads the amount repeats the same two lines. Next, finance wants to switch big off for a while without losing it.

## Step 10: Switch a rule off beside it, not inside it {#switch}

Finance switches big off. Ann's lunch and Bob's gift must both say off, and flagged(big) and failed(big) must be empty. Switching it off again must answer false. A record that comes while big is off is judged once big is back, in its old place among the rules.

> Think first: The rules are big, no-gifts and month, in that order, all on. The records are e1 to e7 and b1, Bob's bad gift. disable_rule(big) comes. What do verdict(b1, big) and failed(big) answer, and where does big stand when it comes back?

RuleSlot gains a field, on, true when the rule is added. Here is RuleSlot whole.

{{code: RuleSlot}}

set_on changes on only when it differs, and answers whether it did; disable_rule and enable_rule call it.

{{code: RuleBook.setOn}}

The evaluator looks at on before it asks the rule. An off rule says off, and its check is never called, so off comes before error. Verdict gains its last word.

{{code: Evaluator.judge}}

{{code: Verdict}}

The slot stays in the book, so its id stays taken and its place is kept. No kind knows about the switch.

disable_rule(big) answers true, and again false. verdict(e1, big) and verdict(b1, big) are off. triggered(e1) is [], since Ann's January is 1900; flagged(big) and failed(big) are []. Then add_record(e8, bob, food, 1200, 2), Bob's February food, answers true.

enable_rule(big) answers true, and again false. triggered(e1) is [big] again, and flagged(big) is [e1, e6, e8]. disable_rule(nope) answers false.

{{figure: big-off}}

| Option | Verdict |
|---|---|
| Remove the rule when it goes off, and add it back when it comes on | Breaks: in a side run on a 2000-cent gift, big comes back after no-gifts, so triggered gives [no-gifts, big]. 2 of 40 tests fail |
| An on field inside each kind | Works at a cost: the same answers, but every kind repeats it, and a new kind can forget it |
| Check the switch in triggered, flagged and failed only | Breaks: in a side run verdict(e1, big) says triggered while big is off, and 5 tests fail |
| A field on the slot, looked at before the rule | Our pick |

Asking the rule first, and saying off only when it doesn't say error, breaks: we were told an off rule says off for every record. In a side run verdict(b1, big) says error, and 1 test fails. Answering true whenever the rule exists breaks: a call that changes nothing answers false, and 1 test fails.

{{figure: map@switch}}

The cost: one field on each slot, read on every question. This is the final design.

## The final design {#final}

{{figure: map}}

RulesEngine passes each call on, reading a text amount first. RuleBook owns the slots in order and makes rules through RuleKinds. ItemStore owns the records in order and sums a group.

Each kind judges one record, handed the store, and looks at bad first if it reads the amount. Evaluator answers on the call, looking at on before it asks a rule. Here is flagged(month) after Ann's taxi.

{{figure: month-flow}}

And Bob's gift with the amount 12x, added and then asked which rules it triggers.

{{figure: bad-flow}}

## In the interview {#interview}

One way to use 48 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the calls, the records, what is refused |
| 10 | Steps 1 to 3: records, a rule object, parameters |
| 10 | Steps 4 to 6: the table of kinds, the book, answers on the call |
| 7 | Step 7: rules over a month |
| 8 | Steps 8 and 9: bad records and error |
| 3 | Step 10: switching off |
| 5 | A twist, or two callers at once |

Say early that every answer is worked out when asked. Write Item.parse_cents, RuleBook.add, Evaluator.triggered, MonthlyTotal.check and Evaluator.judge in full; speak the rest if time runs short.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

1. Five adds: an ordered lookup from id to record, behind a thin front.
2. Big: a rule object with one method, check.
3. 10.00: each kind's create method, with one number test.
4. nonsense: a table from name to create method.
5. A second big: a book of slots, the id checked first.
6. Records before rules: every answer worked out on the call.
7. Ann's taxi: check gets the store, and a group shares one verdict.
8. 12x: kept through the same add, with bad set.
9. Bob's gift: error from the kinds that read the amount.
10. Big off: a field on the slot, looked at first.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A new kind: round thousands {#new-kind}

"A new kind of rule arrives, one that flags amounts that are a whole multiple of 1000.00, which is 100000 cents. What changes?"

{{figure: twist-round}}

A side run adds RoundThousand: no parameters, triggered on a non-zero multiple, error on a bad record. Python needs the class, a line in the table and an import; Java a file and a line in RuleKinds.

The 40 tests still give their answers. 100000 and -200000 are flagged, 150000 isn't, and the amount "1,000" goes to failed. Nothing else changes, because check already gets the record and the store.

### Rules that warn and rules that block {#severity}

"Some rules should only warn, and others should block. How do you carry that?"

{{figure: twist-severity}}

Severity is configuration beside the rule, like on: a field of RuleSlot, so add_rule takes one more argument. No kind changes, and the verdict words stay the same. What a warning or a block does is the caller's business.

### The last 30 days instead of a month {#rolling-window}

"The total should cover the last 30 days instead of a calendar month. What changes?"

{{figure: twist-window}}

A record needs a day, a whole number on the call, never a clock. A new kind takes a number of days and a limit. It asks the store for the owner's records in the days up to this record's, so the store gains that query.

Each record then has its own window, so a group's records no longer share one verdict. check already takes the store, so the evaluator doesn't change.

### A rule with a bug {#broken-rule}

"One rule has a bug and fails on some records. How do you keep the batch going?"

{{figure: shaky-rule}}

The reference catches nothing. A side run adds a kind, split, whose check divides by the amount, and a gift z1 of 0 cents. triggered(z1) throws, and every other rule's answer is lost with it.

A try around the check in judge, answering error when it throws, keeps the failure to that pair. triggered(z1) then gives [no-gifts], failed(split) lists z1, and the 40 tests still give their answers. failed then mixes bad records and bad rules.

### Two callers at once {#two-callers}

The runner makes one call at a time, which is why the reference has no lock. Suppose two adds of the same id arrive on two threads. ItemStore.add checks the id, then stores.

{{figure: race}}

Played by hand, both calls check e1 before either stores, so both answer true and one record is lost.

Every rule and record lives behind RulesEngine, so one lock there covers it. Every method takes it, the questions too, so no answer sees half an add. In Java each public method is `synchronized`; Python takes one threading.Lock in each. No locked method calls another, so a lock is never taken twice.

{{figure: race-lock}}

### What each question costs {#costs}

over and blocked cost one look each. A monthly check walks every record, so flagged(month) reads the batch once for each record. With three thousand records that is about nine million looks, a fraction of a second here.

Python and Java disagree past Java's largest long, about nine billion billion. Ten records of 999999999999999999 cents total 9999999999999999990 in Python, so a monthly rule of 2000 triggers. In Java the sum wraps to -8446744073709551626, and it passes. No test covers it.

### In a machine coding round {#coding-round}

A machine coding round is an interview where you write working code that runs against tests. Write a file for each class; Python keeps the kinds together in `rules.py`.

{{timeplan}}

Get one kind and the evaluator right first, then blocked and the table, the monthly total, bad records, and the switch last. Keep time for a demo of Ann's January.

### In an implementation round {#stage-by-stage}

An implementation round is an interview where the work comes in parts, each tested before the next.

**Rules from configuration** is steps 1 to 6, **rules over many records** step 7, **bad records** steps 8 and 9, and **switching rules off** step 10. Tests that catch people: the limit itself, the order of rules, the whole group, and off before error.

No test catches a bad amount that skips the refusals, a category matched as part of the joined list, or digits beyond 0 to 9. Check those yourself.
