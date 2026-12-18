## The question {#question}

Design the scheduler behind a website's banner slots. Each slot is open for a window of the day, a stretch of minutes, and several ad campaigns run in it. When a page asks a slot for an ad, the scheduler says which one. Each campaign has paid for a number of impressions, the times its ad is shown, and it must never be shown more.

{{figure: page}}

We'll follow one day on a recipe site. Across the top of every page is a banner, the top slot. It's open from minute 480 of the day, which is eight in the morning, until minute 1200, eight at night.

Three campaigns are added to it, in this order: Fizz, a juice, Crumb, a bakery, and Spoke, a bike shop. Fizz paid for 3 impressions, Crumb for 4 and Spoke for 2.

From minute 500, pages ask the top slot for an ad, about one a minute.

Here's one problem to keep in mind. Later the site adds a side slot, open from minute 720, and Fizz buys it too, on the same 3 impressions. Fizz pays for two turns in a row, so the top slot shows it twice. Then the side slot asks at minute 730 and gets Fizz, its third.

At 731 the side slot asks again. What should it get, and how many times could Fizz be shown in all? Step 8 answers it.

{{figure: planted}}

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How is time given, and is the end of a window included? | Whole minutes of the day. A window includes its start and leaves out its end. Calls may come with any minute, in any order. |
| What counts as an impression, and can a campaign ever go over its quota? | Every ad the scheduler hands out counts once. Never over. A quota of 0 is allowed, and then it's never shown. |
| In what order do campaigns take turns, and what if one has nothing left? | In the order they were added, round and round. One that can't be shown is skipped, and the next that can is served. |
| What does a call that can show nothing do? | It returns the empty string and changes nothing. A closed slot costs nobody a turn. |
| Can a campaign get a bigger share? | Yes, by a weight of 1 or more: the number of turns in a row it gets. A plain campaign has weight 1. |
| Can a campaign run in more than one slot, or only at certain hours? | Later, both. One quota in all, however many slots. Its own hours sit inside the slot's. |
| What about a name that doesn't exist, or a bad request? | Nothing throws. Adding returns false, the next ad is the empty string, and a count is 0. |
| Can two pages ask at the same moment? | Design for one call at a time. Then be ready to say what breaks with two. |

So we build six things.

- A page asks a slot for an ad at a minute, and the slot's campaigns take turns.
- Every ad handed out is counted, and no campaign is shown past its quota.
- A closed slot shows nothing.
- A campaign can buy a bigger share, as runs of turns.
- A campaign can run in several slots on one quota, and keep to hours of its own.
- A new rule for choosing, such as sequential display, is added as a class of its own.

Two promises sit above the rest. A call that shows nothing changes nothing: no count, and no move in whose turn it is. And the same calls always give the same ads, with no chance and no order that depends on a map.

The site is small: a few dozen slots and a few hundred campaigns. So looking through one slot's campaigns on every call is fine. And a quota is the most a campaign gets. If its hours or the pages run out first, it ends the day short.

We leave out the ad itself, targeting, clicks and billing: an ad is its campaign's name. Slots and campaigns are never removed or paused. Counts that start again each day, spreading a quota over the day, and two pages asking at once are in Go deeper.

## Step 1: Start with one slot that takes turns {#one-slot}

A recipe page asks the top slot for an ad at minute 500, and nothing answers. No code knows which campaigns the slot runs, or whose turn it is.

> Think first: The top slot runs three campaigns. Who decides whose turn it is, and what must it remember?

The brief is full of nouns: site, page, slot, ad, campaign, advertiser, impression, schedule. It's tempting to draw a box for each. Give a class only to a noun that does something.

{{figure: nouns}}

Ask what an Ad object could do that the word Fizz can't. Nothing: an ad is its campaign's name. An advertiser does nothing we were asked for, and a page only asks. A campaign's count and an owner for the slots will matter soon, and later steps bring them in when they do.

A slot does do something. It answers one question: what's next?

So the design starts as one class, Slot. It keeps its campaigns in a list, in the order they were added. Beside the list it keeps a front: the place in the list where the next turn starts. The field is called cursor, and it starts at 0, the first campaign.

{{figure: map@one-slot}}

The code in this design comes in Java and in Python. The text names each method the Java way, such as nextAd for the call a page makes, which Python writes next_ad.

Why a list, and not a map from name to campaign? A Java HashMap's order isn't the order things were added. The same calls would give different ads in Java and in Python, and we were told they mustn't.

Each call returns the campaign at the front and moves the front one on. After the last campaign, it goes back to the first. Taking turns like this, in a fixed circle, is called **round-robin**.

{{figure: turns}}

{{fig:turns}} runs the first four calls. From minute 500 the banner shows Fizz, Crumb, Spoke, then Fizz again, and round it goes.

It costs one list and one number for each slot. But nothing is counted. Spoke paid for 2 impressions, and the ninth call shows it a third time. The tenth shows Fizz a fourth.

## Step 2: Count every impression {#quota}

The ninth call, at minute 508, shows Spoke a third time. Spoke paid for 2, and nothing counted the first two.

> Think first: Spoke has been shown twice and paid for two. Who should know that, and who should ask?

The count and the quota belong together. And "may this campaign be shown?" is one question, so it needs one owner. Here are three places to put it.

| Option | Verdict |
|---|---|
| Two maps in the slot, name to count and name to quota | Works at a cost: two maps kept in step by name, and any code that picks an ad must remember the test |
| A count in the slot's own entry for each campaign | Works at a cost: right while a campaign sits in one slot, but the count belongs to the slot's list, not to the campaign that paid |
| A Campaign that holds its quota and its count, and answers canShow | Our pick |

So the second class is Campaign. It holds its name, its quota, and shown, the impressions so far. It answers canShow: true while shown is below the quota. And show adds one to shown.

{{figure: map@quota}}

The slot asks the front campaign canShow before it serves it. Then it calls show, once, for the ad it hands out. The order matters. Show first and take it back if it's over, and the ad is already on the page.

{{figure: overshow}}

{{fig:overshow}} runs the ninth call again. Spoke's count is 2 and its quota is 2, so canShow says false, and the third Spoke never reaches the page.

So after every call, shown is never above the quota. That's an **invariant**: a rule that holds after every call, which a test can check each time. A test can ask for the impressions after each call and compare them with the quota.

It costs one small object for each campaign. But the slot trusts the front campaign alone.

On the ninth call the front is Spoke, with nothing left. The slot returns nothing, and the front stays on Spoke, so every call after it is empty too. Yet Crumb still has one impression to give.

## Step 3: Skip a campaign with nothing left {#skip}

The ninth call finds Spoke at the front, used up, and the banner stays empty. So does every call after it, while Crumb has one impression left.

{{figure: scan@stuck}}

> Think first: The front campaign has nothing left. What should the slot try next, and when should it give up?

Don't stop at the front: scan from it. Try the front campaign. If it can't be shown, try the next one, wrapping round past the end of the list. Serve the first that can, and move the front to the campaign after it.

{{figure: scan}}

{{fig:scan}} follows the ninth call. Spoke is used up. Next, round past the end, is Fizz, used up too. Then Crumb, with one left: Crumb is shown, its fourth, and the front moves to the campaign after Crumb, which is Spoke.

The scan must also know when to stop. Scan "until someone can be shown", and it goes round for ever once nobody can. So try each campaign at most once: one lap of the list. If the lap finds nobody, return nothing and leave the front where it was.

So the tenth call does a lap of three, finds nobody, and the banner is empty. Fizz has 3, Crumb 4 and Spoke 2: every paid impression, and none extra.

{{figure: map@skip}}

You could take a used-up campaign out of the list instead. But the front is a place in the list. It shifts whenever a campaign before it goes, and has to be fixed each time.

No class changed: the slot's serve scans now. One call tries each campaign at most once, so it costs at most the length of the slot's list. A few hundred is fine.

But the slot answers at any minute. The top slot opens at 480, and a page loaded at 470 still gets an ad.

## Step 4: Show nothing while the slot is closed {#slot-hours}

A page loaded at minute 470 asks the top slot, which opens at 480, and gets Fizz. Fizz has used up a paid impression before the slot was open.

> Think first: A page at minute 470 asks a slot that opens at 480. What comes back, and what has changed?

A slot's window is a start and an end, in minutes of the day. Give it a small class, Window, that answers one question, contains: is this minute inside?

The start is included and the end is left out. So 480 is open and 1200 is closed. That's a **half-open interval**: a range that includes its start and leaves out its end.

{{figure: hours}}

Why leave the end out? Then two windows that meet share no minute. Say a morning slot ends at 720 and an evening slot starts there. Count the end as open, and both would be open at 720.

{{code: Window}}

Now the order of the work matters. The slot checks its window before it touches anything. Closed means return nothing: no impression, and the front where it was.

{{figure: early}}

{{fig:early}} tries both orders on calls at 470 and 500. Checked first, the early call is closed and changes nothing, so the next serves Fizz. Move the front first, and the early call moves it past Fizz while returning nothing. Then the call at 500 serves Crumb, and Fizz has lost its turn.

So here's a rule for every call from now on: check everything, then change. A call that serves nobody leaves no mark.

{{figure: map@slot-hours}}

It costs one more object for each slot. A window can't run past midnight, since its end must be above its start. And the site now adds a second slot. One slot can't know about another, or that a campaign called Fizz already exists.

## Step 5: Give slots and campaigns an owner {#schedule}

The site adds a side slot, open from 720. Then someone adds a campaign, Mint, to a slot called footer, which nobody made. Someone else adds a second campaign called Fizz to the side slot. No slot can catch either, and a question about Fizz's impressions would have two counts to choose from.

> Think first: Someone adds a campaign to a slot called footer, which doesn't exist. Who should notice, and what comes back?

Could each slot keep its own map of campaigns by name? Then Fizz could be added to top, and again to side, as two campaigns. "How many times was Fizz shown?" would have two answers.

So add the class that knows every slot and every campaign: Schedule. It keeps two maps. One goes from a slot's name to its Slot, the other from a campaign's name to its Campaign. Every request comes to the schedule first.

The schedule checks the whole request before it changes anything. It refuses:

- a name that's empty or already used
- a slot that doesn't exist
- a quota below 0
- a window that's empty, or starts below 0

A bad request returns false and changes nothing. It doesn't throw: we were told nothing does.

{{figure: checks}}

{{fig:checks}} sends four requests in. Adding side, open from 720 to 1200, returns true. Fizz to side returns false, since the name is taken. Putting the same Fizz in a second slot is a different call, which comes in step 8.

Mint to footer returns false, because there's no such slot. Mint to side with a quota of -1 is refused too.

{{code: Schedule.addSlot}}

These maps are fine with any order, because nothing takes turns over them. The turns still come from each slot's own list.

Campaign names are unique across all slots. So a question about impressions always finds exactly one count, or 0 for a name it doesn't know. The next ad is a lookup, then the slot's serve.

{{code: Schedule.nextAd}}

Callers use one thin class in front, AdScheduler. It passes each call on, so callers keep one small front while the classes behind it change. It's also the one place where "no campaign" becomes the empty string. Inside, nothing to show is null in Java and None in Python.

{{code: AdScheduler.nextAd}}

{{figure: front}}

{{fig:front}} asks for the next ad of footer. The schedule finds no such slot and answers nothing, and AdScheduler returns the empty string. Mint's impressions, asked the same way, come back as 0.

{{figure: map@schedule}}

The cost: every call passes through two more classes. And a slot trusts its caller. Handed a campaign directly, it doesn't check, so every request must come through the schedule.

Every campaign still gets one turn at a time. And Fizz and Crumb now pay for a bigger share than Spoke.

## Step 6: Give a campaign runs of turns {#weights}

Fizz and Crumb pay for a bigger share: two turns in a row for each one Spoke gets. Our slot gives everyone one turn.

> Think first: Fizz should get two turns for each one Spoke gets. What must the slot remember, and where?

Each campaign gets a weight: how many turns in a row it gets, 1 or more. A plain campaign has weight 1. Here are three ways to give Fizz its share.

| Option | Verdict |
|---|---|
| List Fizz twice in the slot's list | Works at a cost: the turns come out right, but a weight of 50 is 50 entries to step over once Fizz is used up, and the list no longer says who is in the slot |
| A weight of 2 as two turns a lap, spread out: Fizz, Crumb, Spoke, Fizz | Breaks: we were told turns in a row, so Fizz gets two before Crumb gets one |
| A run count, used, beside the slot's front | Our pick |

{{figure: copies}}

So the slot keeps one more number beside its front, called used: the turns the front campaign has had in this run. Serving the front adds one to used. While used is below its weight, the front stays. When used reaches the weight, the front moves on and used goes back to 0.

Why on the slot, and not on the campaign? A run is about whose turn it is in this slot. The slot already keeps the front, so the run goes beside it.

This is **weighted round-robin**: the same circle of turns, with longer turns for some.

{{figure: runs}}

{{fig:runs}} gives Fizz and Crumb a weight of 2 and Spoke 1, on a fresh day. From minute 500 the calls go Fizz, Fizz, Crumb, Crumb, Spoke, then Fizz again. That sixth call is Fizz's third impression, so its second run has only one turn: its quota ends it.

The weight comes in when the campaign is added, and the schedule checks it with the rest. A weight below 1 is refused: adding returns false and changes nothing.

{{code: Schedule.addCampaign}}

Callers get two ways to add a campaign. The plain addCampaign passes a weight of 1, and addWeightedCampaign passes its own.

{{code: AdScheduler.addCampaign}}

{{figure: map@weights}}

It costs one more number on each slot and one on each campaign. But look at the slot after the sixth call.

The front is still on Fizz, which has nothing left, with used at 1. On the next call the scan skips Fizz and lands on Crumb. Is that Crumb's first turn, or its second?

## Step 7: Start a new run after a skip {#fresh-run}

Take the seventh call, at minute 506. The front is still Fizz, which has nothing left, and used is still 1 from Fizz's run. The scan lands on Crumb, and if used counts on from 1, Crumb's run ends after one turn.

{{figure: leftover@carried}}

> Think first: Fizz's run is cut short by its quota, and the scan lands on Crumb. Which turn of Crumb's run is this?

{{fig:leftover}} follows calls six to nine with used carried over. Crumb gets one turn, Spoke comes in, and Crumb's second comes after it: Fizz, Crumb, Spoke, Crumb. Crumb's run is broken in two.

The fix is to see whose run used is counting. It counts the run of the campaign at the front. A campaign reached by skipping starts a run of its own, with this serve as its first turn. So set used to 0 before counting it.

{{figure: leftover}}

With that line, the same four calls go Fizz, Crumb, Crumb, Spoke. Fizz takes its third, and used is 1, below its weight, so the front stays. Then Fizz can't be shown, and Crumb starts fresh with used at 1.

Crumb's next turn brings used to its weight, and the front moves to Spoke. Then Spoke is shown, and the tenth call finds nobody left.

What counts as a skip? A call that serves nobody, because the slot is closed or everyone is used up, isn't one. It changes nothing, as step 4 said, and the run in progress carries on.

{{figure: late}}

{{fig:late}} shows why that matters. On a fresh day, a page stamped 470 arrives late, between Fizz's first two turns. If every empty call started a new run, used would go back to 0, and Fizz would get three turns in a row. Because a closed call changes nothing, Fizz's run carries on, and its second turn ends it.

{{figure: map@fresh-run}}

The cost is one more line in the scan, and it's the easiest one to forget. A test finds it only with a run cut short and a campaign of weight 2 or more after it. Step 10 shows the line in the code.

Now Fizz buys the side slot too, on the same 3 impressions. This is the problem from the start.

## Step 8: Run one campaign in two slots {#shared}

Fizz buys the side slot too, on the same 3 impressions. Copied into the side slot with a count of its own, Fizz could be shown three times in each slot. That's six shown, and three paid.

{{figure: one-fizz@copies}}

> Think first: Fizz runs in two slots on one quota of 3. How many Fizz objects are there, and where is its count?

There is still one Fizz: the one the schedule holds by name. A new call, alsoShow, puts that same object at the end of the side slot's list, with its weight. Both lists hold one Campaign. So there's one count and one quota, and canShow answers for both slots.

{{figure: one-fizz}}

Nothing new was needed for that. Step 2 put the count on the campaign, not in the slot.

You could split the quota instead, 2 for top and 1 for side. It never goes over. But if the side slot gets few pages, its share goes unshown while the top slot refuses Fizz.

Each slot keeps its own front and run. So serving Fizz in the top slot doesn't move the side slot's front.

Here's the problem from the start, on a fresh day with the weights. The top slot shows Fizz at 600 and again at 601. The side slot shows Fizz at 730, its third.

At 731 the side slot gets nothing, since Fizz is used up. Fizz's impressions are 3, what it paid for.

The schedule refuses a campaign or a slot that doesn't exist, and a campaign the slot already has. So asking to add Fizz to side a second time returns false.

{{code: Schedule.alsoShow}}

The slot answers whether it holds that very object. In Python, `is` asks whether two names are the same object, not two objects with equal fields.

{{code: Slot.has}}

{{figure: map@shared}}

The cost: a slot's list now holds campaigns that other slots also change. A count can move between two of a slot's calls. One call at a time, that's fine. Two at once is in Go deeper.

And Crumb is a breakfast ad. It wants to run only until minute 660, in a slot that's open until 1200.

## Step 9: Give a campaign its own hours {#own-hours}

Crumb should run only from minute 480 until 660. The top slot is open until 1200, so at 702 it would still show Crumb.

> Think first: Crumb may run only until 660, in a slot open until 1200. Which class should know, and what does the scan do at 702?

| Option | Verdict |
|---|---|
| Shrink the top slot's window to end at 660 | Breaks: Fizz and Spoke lose every minute from 660 to 1200 too |
| Check Crumb's hours in the scan | Works at a cost: the scan, and every rule after it, must know about hours |
| Work out where the two windows overlap once, when the campaign's hours are set | Works at a cost: a campaign in two slots needs one overlap for each, and a new window means redoing them all |
| canShow takes the minute, and checks the campaign's own window | Our pick |

Give Campaign an optional Window of its own, the same class the slot uses. canShow now takes the minute. It says true when shown is below the quota, and the minute is inside the campaign's own window, if it has one.

{{code: Campaign}}

So a campaign is shown only when both windows are open. The slot checks its own window first. Then the scan asks each campaign canShow at this minute.

The scan itself doesn't change. It already skips anyone who can't be shown. A campaign outside its hours is skipped like one used up, and the next starts a fresh run.

{{figure: both-hours}}

{{fig:both-hours}} runs a fresh day with the weights and Crumb's hours. The four calls from 600 show Fizz, Fizz, Crumb, Crumb. The calls at 700 and 701 show Spoke, then Fizz, its third.

The call at 702 is the one to watch. Fizz is used up and Crumb is outside its hours, so it's Spoke. The call after that finds nobody, and Crumb ends the day on 2 of its 4.

The call that sets a campaign's hours, setWindow, replaces any earlier window. It refuses the same bad windows as a slot does.

{{code: Schedule.setWindow}}

Should it also refuse hours that reach outside the slot's? Both windows are checked at every call anyway, so the refusal saves nothing. And alsoShow would have to check again for each new slot.

{{figure: map@own-hours}}

The cost: Crumb ends the day short. A quota is the most a campaign gets, and nothing forces the rest out. And the scan now passes the minute to every campaign it asks.

The slot's one method now does four jobs: the window, the scan, the front and run, and the count. And the brief asks how a new rule for choosing can be added.

## Step 10: Give the rule for who's next its own class {#rule}

The brief asks how a new rule for choosing can be added, such as sequential display: one campaign until its quota is used, then the next. Today the choosing lives inside the slot's serve, between the window check and the count. The front and the run are the slot's own fields.

{{figure: serve-jobs@before}}

> Think first: A sequential rule is coming. What moves out of the slot, and what stays?

You could add an if for each rule inside serve. That's fine for one rule. But each new one is another branch beside the window check and the count, and testing a rule needs a whole slot.

So put the choosing behind an interface: a type that names the methods a class must have, and says nothing of how they work. The question is what the rule may do.

| Option | Verdict |
|---|---|
| A rule that picks and counts | Works at a cost: every rule must remember to call show, and one that forgets, or counts twice, breaks the exact quota |
| A rule that only reads, with the front kept in the slot | Works at a cost: the front and the run belong to this rule. A sequential rule has neither, and the slot must know each rule's fields |
| A rule that picks and moves its own front, while the slot checks the window and counts | Our pick |

Our interface is Rotation, with one method. pick takes the slot's list and the minute, and returns the campaign to serve, or nothing. Python needs no such type: any object with a pick method will do.

BlockRotation is the rule we built by hand. It holds the front, cursor, and the run, used. It scans one lap, skips, and starts fresh runs. It changes its own front only when it finds someone.

{{code: BlockRotation.pick}}

Every rule we traced by hand is a line of pick. The loop runs one lap at most. canShow skips the used up and those outside their hours. The loop's counter, step, is how many places past the front it has looked. When step is above 0, the campaign was reached by skipping, so its run starts fresh. And the front stays until used reaches the weight.

The slot keeps the window check and the count. It calls pick, then show on whatever comes back. So no rule can forget to count, or count twice, and a closed slot never reaches the rule. Each rule must still pick only a campaign that canShow accepts, since the slot counts what it's given without asking again.

{{code: Slot.serve}}

{{figure: serve-jobs}}

Rules with the same method in classes of their own, so that one can be swapped for another: that's the **strategy pattern**. The brief already names a second rule, and Go deeper writes it.

{{figure: map@rule}}

The cost is one more class, and an interface with only one class behind it so far. And the slot still makes its own BlockRotation when it's built. A second rule means handing each slot its rule, and Go deeper says where. Nothing else the brief asks for is left open: this is the final design.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the left. Callers talk to AdScheduler. Schedule owns every slot and every campaign by name, and checks each request before it changes anything.

A Slot owns its window, its list of campaigns and its Rotation. A Campaign owns its quota, its weight, its count and its own hours, and answers canShow. BlockRotation owns the front and the run.

Here's one call through all of it, at minute 600 on a fresh day with the weights.

{{figure: next-ad}}

Each class has its own reason to change. A new check on what comes in opens Schedule. A new reason a campaign can't be shown opens Campaign's canShow, and every rule obeys it. A new way to choose is a new class beside BlockRotation.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: time, quotas, what a closed slot does, what's left out |
| 10 | Steps 1 to 3: the slot, the count, the scan |
| 8 | Steps 4 and 5: the window, and the schedule that checks |
| 10 | Steps 6 and 7: runs of turns, and a fresh run after a skip |
| 7 | Steps 8 and 9: one campaign in two slots, and its own hours |
| 5 | Step 10: the rule in a class of its own |

Say early that the count lives on the campaign, and why. Write the scan in full, since it's the method people get wrong. The rest can be a name and a line of talk.

Trace one case aloud before you're asked: the weighted day from minute 500, with the front and used after each call. Slow down at the seventh call. If time runs short, talk through step 10 without writing it, but keep the trace.

Then expect a push or two. The usual ones are sequential display, counts that start again at midnight, a quota spread over the day, and two pages asking at once. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with one slot and a list, and let each call on one recipe site break it.

1. Nobody knew whose turn it was: a list in the order added, and a front.
2. Spoke was shown three times: a Campaign with its count and quota.
3. A used-up front: a scan of one lap.
4. A page at 470: a window, checked before anything changes.
5. A slot nobody made, and a name used twice: a schedule that checks.
6. A bigger share: a run count beside the front.
7. A run cut short: a fresh run after a skip.
8. Fizz in two slots: one object, one count.
9. Breakfast hours: canShow takes the minute.
10. A new rule coming: the choosing in a class of its own.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first three are changes an interviewer may ask for. For each, name the classes that change, and the ones that don't, before any detail.

### A rule that finishes one campaign first {#sequential}

"One advertiser wants a sequential rule: their campaign is shown until its quota is used, before the next one starts. How do you add it?"

{{figure: twist-sequential}}

One new class, SequentialRotation. Its pick returns the first campaign in the list that can be shown. It has no front and no run.

```java
class SequentialRotation implements Rotation {
    @Override
    public Campaign pick(List<Campaign> entries, long now) {
        for (Campaign campaign : entries) {
            if (campaign.canShow(now)) {
                return campaign;
            }
        }
        return null;
    }
}
```

```python
class SequentialRotation:
    def pick(self, entries, now):
        for campaign in entries:
            if campaign.can_show(now):
                return campaign
        return None
```

The slot must now be handed its rule, not make one. So Slot takes a Rotation when it's built. AdScheduler and the schedule let a slot be added with a rule's name, such as "block" or "sequential". The schedule makes a new rule for each slot, since each BlockRotation keeps its own front.

Campaign, Window and BlockRotation don't change. Nor do the window check and the count, which stay in the slot. The new rule asks canShow, as every rule must, so it can't break a quota.

On the top slot with plain campaigns, the day goes Fizz three times, then Crumb four times, then Spoke twice.

### Counts that start again at midnight {#new-day}

"At midnight every count starts again from zero. Where does that go?"

{{figure: twist-new-day}}

One method on Schedule sets every campaign's count back to 0. It goes through the campaigns map, so each campaign is reset once. Fizz, in two slots, is one entry there.

Each slot's rule must start again too, or the day opens mid-run: Crumb could begin with one turn left of yesterday's two. You could add a reset to Rotation, which every rule must then write. Or the schedule hands each slot a fresh rule, which keeps Rotation at one method.

Then ask who calls it: a job at midnight, or the first call of a new day. Our calls carry only a minute, so a call stamped just before midnight that arrives after the reset counts against the new day. If that matters, calls must carry the date too.

### Spreading a quota over the day {#even-pacing}

"An advertiser wants the impressions spread evenly over the day, not all used up in the morning. What changes?"

{{figure: twist-even-pacing}}

canShow gets a second test beside the quota: the impressions so far against the share of the hours gone. Say Crumb's 4 impressions are spread over its breakfast hours. Halfway through them, at minute 570, it may have had at most 2.

The test needs hours to pace across: the campaign's own window, or the whole day if it has none. A slot's window won't do, because a campaign can run in two slots.

Pacing only holds ads back, so the quota is still the most. A campaign held back is skipped like any other, and the next one starts a fresh run. Rotation and BlockRotation don't change.

### Two pages asking at once {#two-pages}

"Two web servers ask for the next ad at the same instant. What goes wrong?"

Fizz has one impression left. A page asks the top slot and another asks the side slot, at the same moment, on two threads.

{{figure: race}}

{{fig:race}} follows the two calls. Both ask Fizz canShow, and both hear true. Then both call show, and Fizz is shown 4 times, paid for 3. The check and the count are two steps, and the other call fits between them.

So let one call in at a time, with a lock: something only one thread can hold while the others wait for it. One lock on Schedule, taken in every public method, makes each call's check and count one step.

```java
synchronized Campaign nextAd(String slotName, long now) {
    Slot slot = slots.get(slotName);
    return slot == null ? null : slot.serve(now);
}
```

```python
def next_ad(self, slot_name, now):
    with self.lock:  # threading.Lock(), made in __init__
        slot = self.slots.get(slot_name)
        return None if slot is None else slot.serve(now)
```

The schedule's other methods take the same lock, the ones that only read too, so none of them sees a call half done. The slots, campaigns and rules need no lock of their own, since they're reached only through the schedule.

{{figure: race-locked}}

{{fig:race-locked}} is the same moment with the lock. The side slot's call waits, then finds Fizz used up, and returns nothing. Each call is a few steps in memory, so the wait is short.

A lock on each slot looks finer, but slots share campaigns. Top and side would hold different locks, so both could still pass Fizz's check. Whatever lock a call takes must cover every slot that shares a campaign with it, so keep the one lock until it's too slow.

The code the tests run has no lock: they make one call at a time. Where two servers call at once, add it as above.

### What a restart forgets {#restart}

Everything is in memory, and a restart loses all of it:

- the slots, each with its window
- the campaigns, each with its quota, weight, own hours and count
- which slots hold which campaign, in the order added
- each slot's front and run

Run the same setup calls again and the first three lists come back, but every count is 0. So Fizz starts again from 0, and is shown past what it paid for. Every front is back on the first campaign too.

A stored version saves every one of these lists. The setup ones change only when a slot or a campaign is added. The count, the front and the run change on every call, so each ad costs a write. It saves the count before the ad goes out. Then a crash can lose an ad, but it never gives one away free.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run. One file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `AdScheduler.java`.
- The slots, the campaigns and the checks: `schedule.py`, or `Schedule.java`.
- One slot, with its window, its list and its rule: `slot.py`, or `Slot.java`.
- A campaign and a window: `models.py`, or `Campaign.java` and `Window.java`.
- The rule: `rotation.py`, or `Rotation.java` and `BlockRotation.java`.

{{timeplan}}

Do one slot, counts and closed slots first. Then weights, with the fresh run. Two slots and own hours come last. Keep time for a small demo that prints the day call by call: the minute, the ad, and each count.

Then expect these.

- "Where would a new rule go?" Write SequentialRotation beside BlockRotation.
- "Why does the slot count, and not the rule?" So that no rule can forget, as step 10 says.
- "Why is the count on the campaign?" Show Fizz in two slots, from step 8.

### In an implementation round {#stage-by-stage}

The work comes in three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version, and leave out what a later part adds until you get there.

**Slots and a fair rotation** is steps 1 to 5. These tests catch people:

- a closed call that moves the front
- a quota of 0
- a call at the end minute, which is closed

**Weighted turns** is steps 6 and 7. These tests catch people:

- a run cut short by its quota
- a closed call in the middle of a run
- a weight above the quota

**Run times and shared quotas** is steps 8 and 9. These tests catch people:

- a count shared by two slots
- alsoShow putting the campaign last in the new slot
- a minute where only one of the two windows is open

Step 10 changes no answer the tests see. Do it when time allows.
