## The question {#question}

An app embeds a small library and asks it, while it runs, whether a feature is on for the person in front of it. Each feature has a flag: a name the app asks about, answered on or off by its rules. Design the classes behind that library.

We'll follow one app. It sends invoices for companies, called tenants, and two of them are Acme and Zen. Its team builds a new pay page and hides it behind a flag, pay, which starts off. Dark mode, the flag dark, is already on.

{{figure: one-page}}

{{fig:one-page}} shows the requests the app sends. Look at the last row: a visitor who hasn't signed in has no user and no tenant.

1. Ann, a tester at Zen, gets the new page first.
2. Acme asks for it for its users, Bo and Cy. But Bo's screen reader can't use it yet.
3. The team lets in about 30 of every 100 users, and later 60. Di, Fay, Hal and Ivy at Zen are among those asking. Another team does the same with a new chat.
4. Last, every customer on the pro plan gets pay.

A rule is a condition on who is asking, plus on or off. One problem to keep in mind. pay has two rules: Ann on, then Acme on. Bo is at Acme and must stay off, so an admin, a person who manages the flags, adds a third rule, Bo off. Bo asks. Is pay on for him? Step 5 answers it.

Your code is checked by a fixed set of tests. They call one class, FeatureFlags, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does the app get back, and what if it asks about a flag we don't know? | On or off. A flag nobody defined is off. Nothing throws: a call that can't be done answers off, or false for an add. |
| What do we know about the caller? | A user and a tenant, the company the user works for, as plain text. Either may be empty, meaning not known. Later, details of the request, written key=value. |
| In what order do rules count? | In the order they were added. The first rule that fits decides, and the default decides when none does. |
| What kinds of rule are there? | On or off for one user, for one tenant, for a share of users, and later for a detail of the request. More will come. |
| How is a share of users chosen, and must it stay the same? | Each user has a bucket, a number from 0 to 99, for each flag, from a fixed sum over the flag's name and the user. Inside means below the percent, so a user always gets the same answer. |
| Where do flags come from? A file, a server? | From the calls, in memory. Loading them from anywhere else is not part of this. |
| How many? | A few hundred flags with a handful of rules each. A walk over one flag's rules is fine. |
| Will calls come from several threads at once? | The tests call one method at a time. Be ready to say what would break with two threads, runs of work that go on side by side. |

These are the calls the tests make, written the Python way; Java spells them in camelCase, such as isOnWith. Each is built in the step that needs it.

| Call | Takes | Returns; when refused |
|---|---|---|
| define_flag | a flag, its default | true; false for an empty or known name |
| is_on | a flag, a user, a tenant | on or off; off for a flag never defined |
| add_user_rule, add_tenant_rule | a flag, a user or a tenant, a value | true; false for an unknown flag or an empty user or tenant |
| clear_rules | a flag | true; false for an unknown flag |
| add_percent_rule | a flag, a percent, a value | true; false outside 0 to 100 |
| add_attr_rule | a flag, a key, the value to match, a value | true; false for an empty key or value |
| is_on_with | what is_on takes, and details written key=value | on or off |

The reference is our working solution, in Java and in Python, and every value here comes from running it. Code is shown in both languages. One class, Condition, exists only in Java; step 4 says why.

Not now, and in Go deeper: new rules arriving while requests run, real threads, values other than on and off, a switch that turns a flag off everywhere, and a share of users by tenant. Out: flags from a file, logging who saw what, and editing one rule.

## Step 1: Give each flag a name and a default {#defaults}

The pay team ships its new page switched off, and dark mode is already on for everyone. The app must be able to ask for either by name.

> Think first: Two flags are defined, then pay a second time. What does each call return, and what does pay answer?

> Know first: A class is a kind of object, such as Flag, with its own data, its fields, and its own actions, its methods. A class diagram draws each class as a box, with lines for which class holds which.

A Flag holds two fields: a name and a default, on or off. Before any rule, that's all a flag is.

FlagStore keeps every flag in a lookup table, a map in code, from a flag's name to its Flag, so finding one is one step. define refuses an empty name and a name already known. It returns false and changes nothing, so the first default stays.

{{code: FlagStore.define}}

Case matters: Pay and pay are two flags. The tests call FeatureFlags, whose define_flag passes the call to the store; it holds no rule of its own. For now its is_on asks the store, which answers the flag's default, whoever is asking.

| Option | Verdict |
|---|---|
| A second define replaces the default | Breaks: a define left in some other code would flip the page for everyone, and we were told the first stays |
| Refuse the second define, and keep the first | Our pick |

{{figure: first-flags}}

{{fig:first-flags}} runs the first calls. Look at the third row: pay is defined again, with on, and the call answers false, so pay stays off. In the last row, a visitor gets dark on: a default doesn't look at who asks.

This is the class diagram. It grows with each step; here it has three boxes.

{{figure: map@defaults}}

The cost: every caller gets the same answer. The flag knows nothing yet about who is asking.

And the app asks for search, a flag nobody defined. What should it get?

## Step 2: Answer off for a flag nobody defined {#unknown}

The app asks is_on for search, for Ann at Zen. Nobody defined search: a typo in the app, or a flag not defined yet. The library must still answer.

> Think first: The app asks about a flag nobody defined. What does it get, and why that answer?

The store's is_on looks the name up. If no flag has it, the answer is off. Otherwise the flag answers, for now with its default; step 3 has the flag walk its rules instead, and shows the code.

Off is the **fail-safe**: when we know nothing, the answer that can do no harm. Off shows the page everyone had before. On would show a page nobody finished, and an error would reach a caller in the middle of a payment.

The check sits in one place, the store, so no other class ever sees a missing flag. is_on never throws, and the user and the tenant may be empty.

{{figure: nobody-defined}}

{{fig:nobody-defined}} puts the three answers side by side. Look at the last strip: with off, Ann sees the page she had yesterday.

| Option | Verdict |
|---|---|
| Throw an error for an unknown name | Breaks: one caller that forgets to catch it turns a typo into a failed payment, and we were told nothing throws |
| Answer on | Breaks: a half-built page appears for every caller |
| Answer off | Our pick |

search answers off for Ann and for a visitor, and so does Pay, with a capital P. The diagram's FlagStore note changes.

{{figure: map@unknown}}

The cost: a typo looks exactly like a flag turned off, and nothing warns anyone. Go deeper says what to count.

Every caller still gets the flag's default. Ann, the tester, needs the page before anyone else.

## Step 3: Turn a flag on for one user {#one-user}

Ann, a tester at Zen, needs the new pay page now. Everyone else keeps the default, off.

> Think first: Ann needs the page and nobody else does. What does pay hold now, and how does is_on find her answer?

A rule is a condition on the request and the value it gives. The condition needs to know who is asking, so FeatureFlags builds a Context for each call, holding the user and the tenant. That's the **evaluation context**: what is known about one request, made once per call and never changed.

UserIs is the condition for one user. It fits when the request's user is exactly Ann. A Rule holds that condition and its value, on.

{{code: UserIs.test}}

{{code: Rule}}

A Flag keeps its rules in a list, an ordered row of items. evaluate walks the list and returns the value of a rule that fits. After the last rule, the default answers. A flag with no rules ends at once at the default, so no special case is needed.

{{code: Flag.evaluate}}

A rule gets added like this: add_user_rule asks UserIs to make the condition, and the store puts a Rule holding it at the end of the flag's list. Step 6 shows the store's part, with its checks; here is the flag's.

{{code: Flag.addRule}}

The store's is_on now asks the flag, in place of step 2's version. A missing flag is still off.

{{code: FlagStore.isOn}}

FeatureFlags.is_on builds the Context. This is its final form: Context.of also reads details, which step 10 brings, and with none it holds just the user and the tenant.

{{code: FeatureFlags.isOn}}

| Option | Verdict |
|---|---|
| An if for Ann inside is_on | Breaks: every tester is a change to the code and a new release |
| A set of users who get on, on each flag | Works at a cost: a set, a collection that holds each name once, fits Ann. But a rule may also turn a flag off, and each new kind of rule is another set |
| A list of rules, each a condition and a value | Our pick |

{{figure: pay-one-rule}}

{{fig:pay-one-rule}} walks pay's list for two people. Look at Di's walk: Ann's rule doesn't fit her, so it runs off the end to the default.

add_user_rule pay, Ann, on answers true. Ann at Zen gets on, and so does Ann with no tenant, since the rule looks only at the user. Di at Zen gets off, the default. ann, in lower case, gets off: the match is exact.

The diagram adds Context, Rule and UserIs.

{{figure: map@one-user}}

The cost: every answer walks the flag's rules. With a handful a flag, that is a few steps.

Acme wants the page for all its users. Naming each one is a rule per person.

## Step 4: Let each kind of rule test the request its own way {#two-kinds}

Acme asks for the new page for every one of its users, Bo and Cy among them. That is a rule on the tenant, a second kind of condition.

> Think first: A rule on the tenant arrives. How does the walk test it without knowing it isn't a user rule?

TenantIs is the condition for one tenant. It fits when the request's tenant is exactly Acme.

{{code: TenantIs.test}}

The walk shouldn't care which kind of condition it holds. So every kind answers one method, test, given the Context, with yes or no. In Java that promise is an interface, Condition: a list of methods a class promises to have, with no code of its own. UserIs and TenantIs follow it.

```java
interface Condition {
    /** Whether the request meets this condition. */
    boolean test(Context context);
}
```

```python
"""Python has no Condition class: any object with a test(context) method will do."""
```

In both languages Rule never asks the kind, and step 3's walk doesn't change. add_tenant_rule makes the condition and passes it to the store, as add_user_rule does.

{{code: FeatureFlags.addTenantRule}}

| Option | Verdict |
|---|---|
| A kind name on each rule, and a switch on it inside the walk | Works at a cost: every new kind edits the walk that every request goes through, and its matching code lives far from its add call |
| A condition class for each kind, behind one method | Our pick |

{{figure: two-walks}}

{{fig:two-walks}} draws the first option beside our pick. Look at the new kind: in the walk that asks, it means an edit to the walk itself.

add_tenant_rule pay, Acme, on answers true. Bo and Cy at Acme get on, and Di at Zen gets off. Ann at Zen still gets on, from the first rule.

So far: pay holds Ann on, then Acme on, and its default, off. The diagram adds Condition, marked Java only, and TenantIs; Rule now holds a Condition.

{{figure: map@two-kinds}}

The cost: a small class for each kind of rule. FeatureFlags builds the condition, so each kind is one more method there too.

Two rules can now fit one request, and they can disagree. Bo is at Acme and must stay off.

## Step 5: Let the first rule that fits decide {#first-match}

Bo's screen reader can't use the new page yet. An admin adds Bo off at the end, so pay holds Ann on, Acme on, Bo off. Bo asks and gets on: Acme's rule fits him first.

> Think first: Two rules fit Bo and disagree. Which one wins, and how does the admin make Bo's own rule count?

Rules are tried in the order they were added. The first that fits decides, and the ones after it are never looked at. That's **first match**: the order is the admin's tool, so an exception goes before the rule it breaks. No rule has to know about the others.

{{figure: bo-asks}}

{{fig:bo-asks}} walks Bo down the list twice. Look at where each walk stops: at Acme's rule the first time, at his own the second.

There is no call to move or remove one rule. So the admin clears pay's rules, which keeps its default, and adds them again: Bo off, Ann on, Acme on. clear_rules empties the flag's list and answers true, or false for a flag never defined.

{{code: Flag.clearRules}}

{{code: FlagStore.clearRules}}

| Call | Returns |
|---|---|
| add_user_rule pay, Bo, off; is_on for Bo | true; on |
| clear_rules pay; is_on for Ann, then Bo | true; off, off |
| add Bo off, Ann on, Acme on | true each |
| is_on for Bo; Cy; Ann; Di | off; on; on; off |

A fixed order by kind, users before tenants, also gets Bo right, but by luck. Zen asks that none of its users get the page during an audit, a review period, testers too. On a fresh library, the admin adds Zen off first, then Bo off, Ann on and Acme on.

{{figure: zen-audit}}

{{fig:zen-audit}} runs Zen's audit both ways; we ran the users-then-tenants design on a copy of the reference changed in that one part. Look at Ann's row: the table of users holds Ann on and is read first, so she gets on. One list in order gives her off, from Zen's rule.

| Option | Verdict |
|---|---|
| One table of users and one of tenants, users looked at first | Breaks: on Zen's audit, Ann at Zen still gets on |
| The most specific rule wins, a user rule over a tenant rule | Breaks on Zen's audit, where a tenant rule must beat Ann's user rule |
| The last rule that fits decides | Breaks: we were told the first decides, and the admin's order would read backwards |
| One list in the order added, the first that fits decides | Our pick |

So far: pay holds Bo off, Ann on, Acme on, and its default, off. Flag's note changes, and three classes gain clearRules.

{{figure: map@first-match}}

The cost: to change the order, the admin clears and adds every rule again, and the flag answers its default in between. With one call at a time, no request lands in between; Go deeper says what live traffic sees.

Then the admin screen sends a rule with the user box left blank.

## Step 6: Refuse a rule with nothing to match {#bad-rules}

The admin screen sends add_user_rule for pay with an empty user and on. The empty user means not known, so the rule would fit every visitor who hasn't signed in. Each would see the new page.

> Think first: A rule arrives for the empty user. What should happen to it, and when?

{{figure: blank-box}}

{{fig:blank-box}} shows the call and who such a rule would fit. Look at the last strip: the add says false, and nothing is added.

Each condition checks what it is given when it is made. UserIs.of gives back nothing for an empty user, null in Java and None in Python. TenantIs.of does the same for an empty tenant.

{{code: UserIs.of}}

{{code: TenantIs.of}}

The store's add_rule refuses an unknown flag or a missing condition: it returns false and adds nothing. Every add call has passed through it since step 3.

{{code: FlagStore.addRule}}

So every rule in a list can be tested. When a request lacks what a rule looks at, the rule doesn't fit and the walk goes on. A visitor never fits a user rule, but a visitor at Acme fits Acme's.

This answers what happens when a rule can't be evaluated. Nothing in the reference can fail while answering: a bad rule is refused when added, and Flag.evaluate catches nothing, since no condition throws for non-null text. Go deeper covers a condition that could.

The empty user and the empty tenant are refused, and so is add_user_rule for search, never defined. A visitor with no tenant gets off. We ran a copy of the reference whose UserIs.of accepts the empty user: the rule is added, and a visitor gets on.

| Option | Verdict |
|---|---|
| Throw an error from the add call | Breaks: we were told nothing throws, and the admin screen would fail where it should hear no |
| Accept it, and skip such rules while answering | Works at a cost: every request pays for the check, and a broken rule sits in the list where nobody sees it |
| Refuse it when it is added, with false | Our pick |

The diagram's notes change, and UserIs and TenantIs gain of.

{{figure: map@bad-rules}}

The cost: false says nothing about why. The admin screen can't tell an unknown flag from a blank user box.

Every rule so far names someone. Now the team wants about 30 in every 100 users, without naming them.

## Step 7: Give each user a fixed number from 0 to 99 {#bucket}

To let in about 30 in every 100 users, a first idea is a weighted coin flipped on each call. We ran one that says on three times in ten: Ann, asked ten times, gets on four times and off six.

{{figure: coin-flips}}

{{fig:coin-flips}} shows Ann's ten answers. Look at the second and third cells: on, then off, one call apart.

> Think first: How can Ann land on the same side of a 30 percent split on every call, with nothing stored?

A hash is a fixed recipe that turns text into a number. Give each user a bucket, a whole number from 0 to 99, hashed from text. The same text always gives the same number, on every call, every server and after every restart, with nothing stored. That's **deterministic hashing**.

The text is the flag's name, a slash and the user: pay/Ann. Each character has a code: p is 112, a is 97, y is 121. Mod keeps the remainder after dividing: 17 mod 5 = 2.

Start with h at 0. For each character, h becomes h times 131, plus the character's code, mod 1,000,000,007, so h stays below that number. The bucket is the last h mod 100, its last two digits.

{{figure: hash-trace}}

{{fig:hash-trace}} hashes pay/Ann, a row for each of its seven characters. Look at the first two rows: 0 × 131 + 112 = 112, then 112 × 131 + 97 = 14,672 + 97 = 14,769. In the last row, 219,947,610 mod 100 = 10, so Ann's bucket for pay is 10. The same sum gives Bo 41, Cy 82, Di 97, Fay 23, Hal 32 and Ivy 57.

{{code: Bucketer}}

Bucketer is a function with no memory.

| Option | Verdict |
|---|---|
| A weighted coin on each call | Breaks: Ann gets on, then off, then on again |
| Toss once per user and store the result | Works at a cost: one entry per user per flag, and nobody bounds the users. Every server must share it, and it must survive restarts |
| A hash of the text, worked out on each call | Our pick |

It is about 30 in every 100, not exactly. Counted with the reference over user-1 to user-1000, 287 have a bucket below 30 for pay: 287 / 1000 is 28.7 in every 100. The diagram adds Bucketer.

{{figure: map@bucket}}

The cost: ids that differ only in their last character land next to each other. Go deeper shows it.

Every user now has a number. Nothing uses it yet; step 9 says why the flag's name is in the text.

## Step 8: Let in the users whose number is below the percent {#percent}

add_percent_rule pay 30 on must let in the users whose bucket is below 30. It sits in the order like any rule. Raised to 60 later, it must keep everyone already in.

> Think first: Fay's bucket is 23, Hal's 32. Who is in at 30, who at 60, and what about a visitor?

InRollout is one more condition. It fits when the user is known and the bucket is below the percent. A rule like this is a **percentage rollout**: a new value given to a share of users, picked by their buckets.

{{code: InRollout}}

Below, not at or below. Buckets run 0 to 99, so 0 lets in nobody and 100 every known user. A bucket never moves, so raising the percent only adds users.

A visitor is never inside: every visitor would hash the same text, pay/, and share one bucket. A percent below 0 or above 100 is refused when made, as an empty user is.

{{figure: number-line}}

{{fig:number-line}} places the seven users by their buckets for pay. Look at who is lit at 30, then at 60: Fay, at 23, is in both, and Di, at 97, in neither.

The admin adds the rule after Bo off, Ann on and Acme on, so their rules answer first. No call changes one rule's percent, so to raise it the admin clears pay and adds the three rules, then a rollout at 60.

| pay for | At 30 | At 60 |
|---|---|---|
| Ann, Cy | on, from their rules | on |
| Bo | off, from his rule | off |
| Fay | on | on |
| Hal, Ivy | off | on |
| Di, a visitor | off | off |

A percent of 101 or -1 answers false, as does ghost, a flag never defined. On a fresh library, 0 percent lets in none of the seven, and 100 lets in Di but not the visitor.

We ran the first two options below on copies of the reference, each changed in that one part.

| Option | Verdict |
|---|---|
| At or below the percent | Breaks: 0 percent still lets in bucket 0, so 12 of user-1 to user-1000 get the page, user-60 among them |
| Hash the empty user like any other | Breaks: pay/ is bucket 7, so every visitor is inside at 30 |
| Below the percent, and never the empty user | Our pick |

So far: pay holds Bo off, Ann on, Acme on and a rollout at 60, and its default, off. The diagram adds InRollout, which asks Bucketer.

{{figure: map@percent}}

The cost: a visitor is never inside, even at 100, so a page meant for visitors needs a rule of another kind.

Then the chat team starts its own rollout at 50. Does it pick the same users as pay?

## Step 9: Put the flag's name into the hashed text {#salt}

Hash the user alone, and every flag gives each user the same bucket. The same few users would try every new feature first.

> Think first: pay and chat both roll out to half the users. Should they pick the same half, and what in the hash decides?

The flag's name in the text gives each flag buckets of its own, so two flags at one percent pick different users. A text added before hashing, so that the same input lands somewhere else, is a **salt**. Here the salt is the flag's name.

{{figure: two-flags}}

{{fig:two-flags}} puts the seven users on both flags, each with a rollout at 50 on a fresh library. Look for the users below 50 on both: only Hal.

Of user-1 to user-1000, 483 are inside pay at 50, and 492 inside chat. If the two picks had nothing to do with each other, about 483 × 492 / 1000 = 237.6, so about 238, would be in both. The real count is 211, a little under, so the two flags overlap about as chance would, a bit less.

The tenant stays out of the text. Fay's tenant is Zen, but a page that doesn't know it sends it empty, and her bucket must not change.

InRollout holds its flag's name. A Context doesn't carry the flag, so FeatureFlags hands the name over when it makes the condition.

{{code: FeatureFlags.addPercentRule}}

We ran the first two options on copies of the reference whose bucket hashes other text; pay/Fay/Zen and pay/Fay/ are the second's texts.

| Option | Verdict |
|---|---|
| Hash the user alone | Breaks: Ann is 85, Di 13 and Hal 7 for every flag, so every flag at 50 picks the same 484 of user-1 to user-1000 |
| Hash the flag, the user and the tenant | Breaks: Fay is 23 at Zen and 64 with no tenant, so at 30 she flips |
| Hash the flag and the user | Our pick |

The diagram's InRollout note changes.

{{figure: map@salt}}

The cost: a user's place in one rollout says nothing about another. Two flags that must pick the same users can't.

Customers on the pro plan should now get pay. The plan is neither a user nor a tenant.

## Step 10: Add a rule on a detail of the request {#details}

Every customer on the pro plan should get the new page. The plan comes with the request, as plan=pro, and is neither the user nor the tenant.

> Think first: A rule on the customer's plan arrives. Which classes change, which don't, and where does the plan come from?

is_on_with carries the details as key=value text. Context.of splits each at its first equals sign, so q=a=b is the key q with the value a=b. It skips an entry with no equals sign or no key, and keeps the last of a repeated key, in a lookup table from key to value.

{{code: Context}}

HasAttribute tests whether the detail with its key is exactly its value. It goes in the same list as every other rule.

{{code: HasAttribute}}

add_attr_rule adds it; attr is short for attribute, a detail.

{{code: FeatureFlags.addAttrRule}}

is_on is is_on_with with no details, so a plan rule never fits there.

{{code: FeatureFlags.isOnWith}}

{{figure: plan-pro}}

{{fig:plan-pro}} follows three details of one request. Look at plan: it is written twice, and the last, pro, is kept.

The admin adds plan pro on after the four rules at 60, and the add answers true. Then:

| is_on_with pay for | Returns |
|---|---|
| Di at Zen, plan=pro; is_on for Di | on; off |
| Di, plan=free; plan=free then plan=pro; plan=pro then plan=free | off; on; off |
| Di, plan alone; =pro; Plan=pro | off; off; off |
| Bo at Acme, plan=pro; a visitor, plan=pro | off (his own rule is first); on |

add_attr_rule with an empty key or an empty value answers false.

What changed: Context gained the details, HasAttribute is new, and FeatureFlags gained two methods. What didn't: Flag's walk, Rule, FlagStore and the other conditions. That's the **open-closed principle**: the walk is closed to edits, open to new classes.

| Option | Verdict |
|---|---|
| A plan field on Context, and a branch for it in the walk | Works at a cost: the next detail, a region, is another field and another branch in the code every request runs |
| A lookup table of details on Context, and one new condition class | Our pick |

So far: pay holds Bo off, Ann on, Acme on, a rollout at 60 and plan pro on, and its default, off. The diagram adds HasAttribute.

{{figure: map@details}}

The cost: a new kind is more than a new class. It needs its add method on FeatureFlags, and a new kind of fact widens Context. Only the walk is closed.

Every stage is done. This is the final design.

## The final design {#final}

{{figure: map}}

Read it from the top. FeatureFlags passes calls on, and builds the Context and the conditions. FlagStore finds a flag by name, and is the one place an unknown flag becomes off. Each Flag walks its rules in order, with the default at the end. Each condition answers one question about the request.

{{figure: di-asks}}

{{fig:di-asks}} follows Di's request with plan=pro and region=eu down pay's five rules. Look at messages 5 to 8: the rollout says no at 97, and the plan rule decides. Nothing after it is read.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: an unknown flag, the order, a share that stays |
| 10 | Steps 1 to 3: flags, the store, the walk |
| 10 | Steps 4 to 6: one method per kind, the order, bad rules |
| 12 | Steps 7 to 9: the bucket, the percent, the flag's name |
| 5 | Step 10: a rule on a detail |
| 3 | A change from Go deeper |

Write Flag.evaluate, Bucketer and InRollout in full. If time runs short, speak the rest, but walk Bo down pay's rules both ways.

What each level should show:

{{levels}}

## Recap {#recap}

1. pay twice: a flag is a name and a default, and the first stays.
2. search: off for a flag nobody defined, in the store.
3. Ann: a rule is a condition and a value; the walk ends at the default.
4. Acme: every condition answers test, whatever its kind.
5. Bo: the first rule that fits decides.
6. The blank box: refused when added.
7. Ann's coin: a fixed sum gives a bucket.
8. Fay and Hal: below the percent, never a visitor.
9. pay and chat: the flag's name in the text.
10. The pro plan: a new condition, the walk unchanged.

Steps 4 and 10 together are the Strategy pattern: one interface, a class for each way of doing the job, and a caller that doesn't know which it holds.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Turning a flag off everywhere at once {#kill-switch}

"Support needs to turn one flag off everywhere at once, whatever its rules say. Where does that go?"

{{figure: twist-kill-switch}}

Look at the rules in both strips: they don't change. Flag gains a field, killed, and evaluate checks it before the walk, so Flag's walk does change, by one line. FeatureFlags gains kill and revive.

A rule at the head of the list can't be revived: no call removes a rule. Rule, the conditions and the store's lookup stay.

### New rules while requests are running {#live-reload}

"New rules arrive while requests are being answered. How do you pick them up safely?"

The reference has no reload, no snapshot, no lock and no thread. It changes the lookup table and each flag's list in place, and its tests make one call at a time.

With two threads, in Java, a walk over a list that a clear is emptying can throw, and two threads can both define one name. Between a clear and the adds, every request gets the default.

{{figure: twist-live-reload}}

The fix is to build the new set of flags to the side and swap one reference to it. Look at the walk under way: it read the old set once, at its start, and finishes on it.

```java
private volatile Map<String, Flag> flags = new HashMap<>();

boolean isOn(String flagName, Context context) {
    Flag flag = flags.get(flagName);  // one read of the set
    return flag != null && flag.evaluate(context);
}

void replaceAll(Map<String, Flag> built) {
    flags = built;  // one step: the old set or the new one
}
```

```python
def is_on(self, flag_name, context):
    flag = self.flags.get(flag_name)  # one read of the set
    return flag is not None and flag.evaluate(context)

def replace_all(self, built):
    self.flags = built  # one step: the old set or the new one
```

In Java, volatile, a mark on the field, makes every thread see the newest reference, the field that points to the set. In Python, rebinding one name is a single step. A set, once swapped in, is never changed. One lock around each change and each walk also works, but every request then waits behind a reload.

### A rollout by whole tenants {#tenant-rollout}

"A rollout should move whole tenants at once, so every user of a tenant gets the same answer. What changes?"

{{figure: twist-tenant-rollout}}

Look at who is inside 30: all of Acme's users, none of Zen's. A new condition hashes pay/Acme, bucket 13, or pay/Zen, 56, keeps out the empty tenant, and gets a FeatureFlags method. Or InRollout is given a choice of key: it reads the user itself, so more than the hashed text changes. Bucketer, Rule, Flag and FlagStore stay.

### A flag that returns a name, not on or off {#string-values}

"A flag should be able to return a name, like a layout, and not only on or off. How would you add it?"

{{figure: twist-string-values}}

For example, a layout flag answers classic by default and wide for Acme. Look at the last cell: off means nothing for a layout, so a flag nobody defined answers the caller's fallback.

The default and each rule's value become a value type, such as text, and a flag asked for the wrong type answers the fallback too. The walk and the conditions don't change.

### Neighbouring ids and finer shares {#hash-spread}

The sum adds the last character's code last, with nothing after it to mix it in.

{{figure: user-ids}}

Look at how close the buckets sit: user-1 to user-9 get 63 to 71, so test accounts numbered in a row land together. A stronger hash makes small changes in the text spread buckets widely.

A character's code is its UTF-16 unit, the number Java keeps for each character; the Python reference reads the same units.

A share of half a percent needs more buckets. With h mod 1000, buckets run 0 to 999, and the percent is given in tenths, so half a percent is 5 of 1000.

### A rule that fails while answering {#rule-errors}

No condition here can fail: bad input is refused when added, and each test only compares text or works out a bucket. A condition that reads a list or asks another service could throw. Rule.matches would then catch it and count it as no match, so the walk goes on. The failure is counted where someone sees it, and so is step 2's typo in a flag's name.

### In a machine coding round {#coding-round}

A machine coding round is a timed exercise where you write working code. Write a Java file for each class, Condition included; in Python, four files, with FeatureFlags in `solution.py`.

{{timeplan}}

Build the flag, the store and the walk first, then the rules, then the rollout. The reviewer asks where the default is read, how a new kind is added, and why the percent is compared with below.

### In an implementation round {#stage-by-stage}

An implementation round builds the code a stage at a time, with tests at each stage. Flags are steps 1 and 2, rules steps 3 to 6, the rollout steps 7 to 9, and details step 10.

The tests that catch people: a name defined twice, case, an unknown flag, a rule added after one that fits, an empty user, 0 and 100 percent, a visitor, a detail q=a=b, and a repeated key.
