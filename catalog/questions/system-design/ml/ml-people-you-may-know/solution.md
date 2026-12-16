## The question {#question}

Design the part of a social network that shows each member a short list of people they may know. It should find good people in a network that changes every hour, learn from what happens, and never show someone who asked not to be found.

{{figure: question}}

We'll follow one member, Tara, who has forty friends on the network. Two people could be on her list today.

Nina reads the news on local radio. She has {{most_friends}}, the most anyone may have, and shares 14 of them with Tara. The two have never met. Kabir was in Tara's class at school, and shares 3 friends with her.

Tara decides who gets a request. But Nina and Kabir decide what comes of it, and most of the trouble in this question starts with them.

Keep one problem in mind. Raj is a stranger to Tara, but by chance both have the same doctor's number in their phones, as {{fig:same-doctor}} shows. Should Raj ever turn up on Tara's list? Step 8 answers it.

{{figure: same-doctor@phones}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What is a good suggestion: a tap, a sent request, or something more? | A friendship both people want and use. A request nobody accepts is worth little. One that annoys the receiver is worse than nothing. |
| How many members, and how often do they look? | About {{members}}. About half come on a usual day, and each opens a couple of lists of {{cards_per_list}}. |
| How many friends does a member have? | About {{usual_friends}}. A few have thousands, up to a fixed limit. |
| What do we know besides friendships? | Groups, schools and workplaces from profiles. What people do in the app. The phone contacts of members who chose to upload them. |
| How fast, and how fresh? | A list within {{list_ms}}. A new friendship should show in the lists within the hour. |
| What are the privacy rules? | Members can turn off being found by phone or email, or being suggested at all. A block works both ways. Nothing we show may give away someone's contacts or a hidden friend list. |
| What about someone who joined today? | They have no friends yet, and they need a good list the most. |
| Is there something to beat? | Nothing yet. No list has ever been shown. |

What counts as doing well? Friendships that are made and then used. Unwanted requests count against us, as {{fig:goal}} shows.

{{figure: goal@live}}

One promise sits above both. When we can't check the privacy rules, we show nobody.

We leave out how a request is sent and accepted, and the store that holds all friendships. Another team decides who is a minor, and we follow its answer.

## The numbers that matter {#numbers}

**{{list_ms}} to show a list.** In that time we can read something stored, check it and put it in order.

**{{walk_busy_s}} to count for the best-connected member.** That's how long one core, one processor of a machine, needs to go through all the friends of that member's friends. So we count before anyone asks.

**{{accept_wait_days}} for the second person's answer.** Everything we learn about accepting is at least this old.

**{{suggested_share}} of new friendships will start on our lists.** Once this runs, we shape the very network we learn from. Both the data and the tests have to allow for that.

{{all-numbers}}

## Step 1: Suggest friends of friends {#shared-friends}

Tara opens the page. No list has ever been shown, so there are no past replies to learn from.

> Think first: Nobody has seen a suggestion yet, so there is nothing to learn from. Who do we show Tara today?

Two people with several friends in common probably know each other. So the suggestion service reads Tara's friends from the friend graph, the store of who is friends with whom. Then it reads each friend's own friends, and counts how often each name turns up.

Those are her **friends of friends**: the people your friends know and you don't, two steps away. Leave out Tara and the friends she already has, and show the highest counts first. A friend who hides their friend list is skipped, and Go deeper says why.

{{figure: first-list}}

Nina comes up 14 times, so she goes first. Priya, a coworker of one of Tara's friends, comes up 6 times. Kabir comes up 3 times, and so do several others. Only one card is left for them, so we pick by chance, and today it's Kabir.

The count is its own reason on the card: "You share friends". It stays to the end of this design. Every later order has to beat it, and it takes over when a cleverer part is down.

We could have shown the people with the most friends instead. Then every member would get the same famous faces, and most have never met them.

The price is that the order knows one thing only. It can't tell a classmate from a voice on the radio. Nina comes first, and nobody has asked whether Nina wants a request from Tara.

## Step 2: Wait for both people to say yes {#two-yeses}

Tara knows Nina's voice from the radio, so she sends a request. Nina has no idea who Tara is, and reports it. Count the requests sent, and our first card was a success.

> Think first: Tara sent a request to Nina and one to Kabir. Which card was a good suggestion, and how would we know?

We need to hear from both people. So every list we show is saved under an id. A request carries the id of the list it came from, and so does the answer.

{{figure: four-cards}}

| Option | Verdict |
|---|---|
| Taps on the card | Breaks: people tap a face they recognise, and then do nothing |
| Requests sent | Breaks: that's Tara's yes alone, so famous people win and their inboxes fill up |
| Accepted friendships only | Works at a cost: it is the goal, but Priya's silence and Nina's report look the same, and only one of them was harmed |
| Each person's answer, kept apart | Our pick |

So one card has up to three labels. A **label** is the answer we give a past card, so that a model has something to learn from:

- Did Tara send a request?
- If she did, did the other person accept?
- If she did, did they report it?

The first is ready at once. The other two depend on someone who answers in their own time. So we wait {{accept_wait_days}} after the request, as {{fig:answer-days}} shows.

{{figure: answer-days}}

Until then the label is empty, and empty isn't the same as no. Kabir said yes on the second day. Had we filled his label in on the first evening, we'd have taught the model that he was a failure. After the wait, silence counts as not accepted.

Tara scrolled past Rohan, so nobody asked him anything. His other two labels stay empty for good.

The wait isn't free. For days, today's requests teach us nothing about accepting. If a yes comes later still, we correct the label, and the next model learns from it.

Now we know how each card ended. To learn why Kabir said yes, we also need the facts about him and Tara. And their friendship has just changed those.

## Step 3: Keep the facts from before they met {#as-shown}

Three weeks later, we look up Tara and Kabir to learn from them. They share 11 friends. When we showed his card, they shared 3. The other 8 came because they connected.

> Think first: Kabir said yes three weeks ago. To learn from his card, where do we read how many friends he and Tara share?

Not from today's graph. Once two people connect, friends of one meet the other.

{{figure: pair-facts}}

Think what that does to our data. Pairs that said yes have gained many shared friends since. Pairs that said no, such as Tara and Priya, have hardly changed.

Look all of them up today, and hardly any pair with a low count said yes. So a model learns that a low count means no. It does brilliantly on old weeks, where every friendship gives itself away. Then it meets live cards, where a pair like Tara and Kabir shows 3, and passes over them.

So we save the facts when the card is shown, and train on those. They're called **point-in-time features**: facts saved as they stood when the card was shown, not as they are today. The service writes them beside the list's id:

- how many friends the two shared
- whether they went to the same school, or sit in the same groups
- what they did lately, such as Tara's visits to profiles, or messages in a group they share
- how often each of them has said yes to requests

When the labels are ready, they join those saved facts. Each card becomes one row: what we knew, and what both people did.

{{figure: rows}}

We pay by writing more for every card. And a new fact has no history, so we save it for some weeks before any model may use it.

We have honest rows now. But nothing learns from them yet, and Nina is still first.

## Step 4: Score both people's answers {#two-chances}

Shared friends put Nina first and Kabir last. A model that only guesses what Tara will do agrees, because she's twice as likely to send Nina a request. What sets the two apart is the second person.

> Think first: Tara would send Nina a request sooner than Kabir. Why should Kabir still come first, and how does the model know?

So guess both people's answers, then combine them. A model is a program with many numbers inside. To train it, we show it past rows, compare its guesses with what happened, and nudge those numbers until the guesses fit.

Our model is the ranker, the part that puts people in order. It reads the facts about a pair and gives three chances: that Tara sends, that the other person accepts if she does, and that they report it if she does.

{{figure: three-answers}}

Now make one score from the three. Sending times accepting is the chance that a card ends in a friendship. A report does harm, so we give it a price in friendships. The product team sets that price: one report undoes {{report_price}}.

| | Nina | Kabir |
|---|---|---|
| Tara sends | {{nina_send_pct}} | {{kabir_send_pct}} |
| They accept, if she does | {{nina_accept_pct}} | {{kabir_accept_pct}} |
| So a friendship (send times accept) | {{nina_chance}} | {{kabir_chance}} |
| So a report (send times report) | {{nina_report}} | almost none |
| Taken off (report times its price) | {{nina_taken}} | almost nothing |
| Score (friendship less what's taken off) | {{nina_below}} below zero | about {{kabir_chance}} |

Read a score as friendships gained for every hundred times we show the card. Nina's card loses more than it wins. Kabir goes first, and Nina leaves Tara's list, because we show only people who score above zero. If fewer than ten do, the list is shorter.

{{figure: both-scores}}

Why one model and not three? Nearly every card teaches something about sending, but only a few ever reach the second person. A **multi-task model** is one model that gives several chances at once, and shares what it learns between them.

We could also predict one chance, that a card ends in a friendship. It's a fair start, but it can't charge for a report. A model that reads the whole graph costs far more to run, so it would first have to beat this one.

Before this ranker orders a real list, we try it on old ones. The trainer, the program that trains it, uses earlier weeks and tests on a later one. No pair of people appears in both, or the model could just remember them.

Then the trainer puts the later week's lists in the new order. How many of their friendships now sit in the first three places? It asks the same of the order by shared friends.

But people look at the top cards most, and they saw the old order. So the old top three had more chances, and the test leans their way. It can throw out a bad ranker. Only live lists can show that a new one is better, and step 9 tests those.

The cost is three chances to keep true, since a mistake in one multiplies into the score. The cut-off at zero needs them true as well, and Go deeper checks that. A small set of decision trees for each answer is a simpler first version.

For now the count still runs while Tara waits, and hands the ranker its best few hundred names. That works, because she has forty friends. Then Nina opens the same page.

## Step 5: Find people before anyone asks {#find-ahead}

Nina has {{most_friends}}, and counting through their friends takes {{walk_busy_s}}. The page has {{list_ms}}. She'd stare at an empty screen.

> Think first: Nina has {{most_friends}}. What happens when she opens the page?

Work the sum. Her friends have {{friend_friends}} each on average, because people with many friends turn up in many friend lists. So there are {{walk_busy}} to count, and one core counts {{count_rate}}.

{{figure: walk-time}}

A usual member's count fits, with little time left. The best-connected don't come close.

| Option | Verdict |
|---|---|
| Count on every page | Breaks: the best-connected wait seconds, and every visit repeats the same count |
| Spread one count over many machines | Works at a cost: it can be made fast, but every page waits for its slowest read, and loads the graph store that the rest of the app needs |
| Count at night, and adjust every hour | Our pick |

So count while nobody is waiting. A background program, the pool builder, runs each night for the members who came that day. For each one it keeps the best {{pool_people}} as a **candidate pool**: a stored list of people worth ranking for one member.

Friendships don't wait for the night, though. So every hour, the builder reads the new ones and changes the pools around them.

{{figure: new-friendship}}

Maya is Tara's friend, so she may know Kabir now. Arjun is Kabir's friend, so he may know Tara. The same goes for every other friend of either. So one friendship changes a few hundred pools, and many more when one of the two has thousands of friends.

Members make {{new_friendships_day}}, so that's about {{pool_changes_s}}. It splits well over many machines, and no page waits for it. If a name isn't in a pool yet, the builder compares the two friend lists and counts that one pair.

We give up some freshness: a list can be an hour behind the graph. A member back after months has no pool, so theirs is built while they wait, once.

There's a deeper price. A person missing from the pool can't be suggested, however good the ranker is. And so far, it holds only people two steps away. Omar joined this morning, and has nobody one step away.

## Step 6: Find people the count misses {#more-sources}

Omar has no friends here yet, so he has no friends of friends. His page is empty, on the day it matters most. That's a **cold start**: a new member with no history, so the usual sources find nobody.

> Think first: Omar joined this morning and has no friends here. Who could we suggest to him?

Not the most popular members near him. He doesn't know them, and they'd get requests from every newcomer. Look instead at what he told us when he joined:

- the cousin who invited him
- people from the same school in the same years, or the same workplace
- the phone contacts he chose to upload

For the contacts, we add each phone number to the graph as one more link. Then the night's count walks over it just as it walks over a friendship. It's simple, and step 8 looks at that choice again.

Each source gets its own share of the pool, as {{fig:first-day}} shows. Without that, one large school would crowd out everybody else.

{{figure: first-day}}

Omar's first pool is built when he joins. His cousin and the two people whose numbers he has come first, since they are the likeliest to say yes. After his first friendship the pool is built again, and friends of friends begins to work for him.

How do we know that a pool holds the right people? Some friendships start without us, through search or a visit to a profile. Take this week's, and count how many of those people were already in the pool the night before.

Our lists didn't cause those friendships, so they can show what the pools miss. But they lean toward people who already look for each other. They say little about two people who would never search. So this test gives each source its first share, and live tests adjust it.

We have more sources to look after now, and weaker guesses. And Kabir is in the pools of nearly everyone from his school. He's a fine suggestion for each of them, and each list is made on its own.

## Step 7: Don't put one person on every list {#daily-limit}

Kabir says yes often, so the ranker likes him for everyone who might know him. Today he is on {{kabir_lists}}. One viewer in ten sends a request, so {{kabir_requests}} reach him in a day.

> Think first: Kabir is the best card on thousands of lists today. What is his day like, and what should we change?

Our saved replies show that people answer up to about {{answered_requests}} in a day. Beyond that they give up, and answer none.

{{figure: many-lists@one-day}}

No single list did anything wrong, and the ranker can't see the others.

| Option | Verdict |
|---|---|
| Wait for the model to learn that he stopped answering | Breaks: silence takes {{accept_wait_days}} to count, and by then over a thousand requests are waiting |
| Charge more for a report | Breaks: Kabir reports nobody, he just gives up |
| Lower his score for everyone | Works at a cost: by how much depends on all the other lists, and people who know him lose him too |
| Limit how many lists show one person in a day | Our pick |

That limit is an **exposure cap**: a limit on how many lists may show one person in a day. We start at {{lists_limit}}. With one viewer in ten asking, that brings about as many requests as a person will answer.

Not everyone is asked as often as Kabir, so we adjust the limit from the replies. A better second version adds up each list's chance of a request, and stops when that sum reaches what a person will answer.

A small, fast store keeps one count per person. It starts again at midnight by that store's own clock. Once the ranker has the order, the page works down it and takes a place in each person's count. Checking for room and taking the place are one step in that store, so two pages can't both take the last one.

{{figure: many-lists}}

If someone is full, the next person moves up. A usual member is on far fewer lists in a day, and never meets the limit.

If that store is down, lists go out without the limit. A busy day for Kabir does less harm than an empty page for everyone.

We do lose something. Somebody who really knows Kabir may not see him until tomorrow.

Every card so far is a guess about who would like to meet. Some cards must never be shown, however good the guess.

## Step 8: Keep secrets out of the list {#private-facts}

This is the problem from the start. Our count walks over phone numbers as if they were friendships. So it goes from Tara to Dr. Lena, whose number she has, and on to Raj, who has it too.

{{figure: same-doctor@path}}

Now Raj is on Tara's list, with no friend in common. Two patients of a small clinic can work out why.

> Think first: Tara and Raj share nothing but a doctor's number in their phones. What should the design do, and where?

| Option | Verdict |
|---|---|
| Let the model learn from reports | Breaks: the secret is out the first time the card is shown, long before any report |
| Show Raj, but leave the reason off | Breaks: the suggestion itself is the leak |
| Check every list just before it's shown | Breaks alone: it stops a blocked person, but Raj blocked nobody. Only the path that found him is wrong |
| Rules where a fact enters, and a check on every list | Our pick |

A rule like these is a **hard filter**: it takes a person off a list whatever their score.

The first rules say what each fact may be used for, at the place where it enters. A number in a phone is worth one step, in one direction. It may suggest its owner to the person who holds it, if the owner allows being found by phone. The count never walks on from it.

Try that on Tara's phone. Kabir allows being found by phone, so his number may bring him to her list. Dr. Lena has turned that off, so hers brings nobody, and Raj is never reached.

{{figure: same-doctor}}

Visits to a profile are private too. Tara's visits may shape her own list. They never put Tara on the list of the person she looked at, and no card gives a visit as its reason.

The second set of rules runs on every page, just before ranking. The service checks the whole pool against the settings as they are now. It drops:

- anyone blocked, in either direction
- anyone who turned suggestions off, or was found by phone and has turned that off
- anyone Tara has already dismissed
- a minor for an adult, or an adult for a minor, when they have no friends in common

{{figure: two-checks}}

That's {{people_checked_s}} on average, so it can't be one read each. Blocks are kept under both names, so one read of Tara's own settings gives her blocks and dismissals. The rest is a yes or no for each person, read for the whole pool in one go from a copy kept close by.

Why both sets of rules? Pools are hours old, so only a live check makes this morning's change hold. And only a rule where the fact enters can stop a path like Raj's. If the settings can't be reached, the page shows no suggestions.

We lose some welcome suggestions this way. And the rules now live in two places that must agree, so each day a separate check goes through a sample of the cards we showed. Not one may break a rule.

Now the list is worth improving. A new ranker looks better on old weeks. Does it really make more friendships?

## Step 9: Test whole circles of friends {#whole-circles}

The plain test splits members at random: half get the new ranker, half keep the old. The first time, the old one is the order by shared friends. Tara gets the new ranker, and Kabir has the old one.

She sees his card, and he accepts. Each of them gained a friend, so the old ranker gets credit for what the new one did.

{{figure: two-sides@one-request}}

> Think first: Tara is testing the new ranker, Kabir is on the old one, and he accepts her request. Which side gets the credit?

Put small numbers on it. In the same time, the new ranker makes 10 friendships and the old one makes 8. A friendship gives two people a friend. So the true result is 20 new friends against 16, a lead of 4.

Now count by side instead. Everyone who sent a request is on the side of the ranker that showed the card. But the people who accepted were split at random, so half of them sit on the other side.

| Who gained a friend | Counted for the new side | Counted for the old side |
|---|---|---|
| Sent a request | 10 | 8 |
| Accepted one from their own side | 5 | 4 |
| Accepted one from the other side | 4 | 5 |
| Total | 19 | 17 |

{{figure: two-sides}}

A lead of 4 looks like a lead of 2. More members won't fix it, because it always leaks toward no difference. Counting only senders is no answer either: a ranker could flood the other side with requests, and it would look free.

So keep friends on the same side. Cut the graph into circles: groups of members whose friendships are mostly inside the group. Give each whole circle one ranker. This is **cluster randomization**: giving whole groups of connected people one side of a test.

{{figure: circles}}

A request inside a circle now counts in full for the ranker that caused it. Requests between circles still leak. A good ranker may do much of its work there, so the test can still show less than the true gain. We report how many requests crossed, so a reader knows how much is hidden.

What do we count? Friendships made and then used, meaning the two talk within {{use_days}}. We compare circle with circle, each against its own weeks before the test, since circles differ. We also watch what must not get worse: reports, requests left unanswered, and how many friends new members make.

It's slower, because there are far fewer circles than members, and few circles can hide a small gain. So before the test starts, we decide the smallest gain worth finding, and run it long enough to see that. The last card needs {{first_result_days}}: the wait for the second person, then the time to talk.

This test is fair about the lists we showed. But both rankers learned from cards that an older list chose. What about the people no list ever showed?

## Step 10: Learn about people we never show {#unseen-people}

Omar has been here for months now, and has four friends. His school's share puts him in many pools. But he shares few friends with anyone, so the ranker puts him far down each one. He gets no card, so there's no reply, and no row to say that people would have liked him.

{{figure: our-footprint@left-out}}

And our lists start {{suggested_share}} of all new friendships. So the people we show gain friends, share more of them, and rank higher still. That's a **feedback loop**: a system that learns from what it chose to show, and so repeats its own choices.

> Think first: No list has shown Omar for weeks. How would the ranker ever find out that it's wrong about him?

| Option | Verdict |
|---|---|
| Treat people never shown as people nobody wanted | Breaks: the ranker marks its own guesses as right, and Omar sinks further |
| Learn from friendships people made through search | Works at a cost: good for checking the pools, but no card was shown, so it never says who would have been turned down |
| Show new members to everyone for a while | Works at a cost: it helps Omar, but it fixes the one habit we thought of and shows none of the others |
| Show a few people at random, and save the chance | Our pick |

So give chance a small place. On {{random_lists}} of lists, the last card is drawn at random from everyone left in the pool. Now people the ranker passed over get some replies.

{{figure: our-footprint}}

Why save the chance of the draw? Because one random card speaks for all the people who could have been drawn. Say a hundred people were left in a pool, and one was drawn. His answer stands in for the other ninety-nine, so in a test we count it a hundred times.

How many times a row counts is its weight. Our real chances are far smaller than one in a hundred, so the weights are far larger. One odd reply could then pull the whole model its way. So in training no weight may go above a fixed limit.

The draw comes after the rules and the daily limit. It can never show someone who mustn't be shown.

Is that enough to learn from? It comes to {{random_per_day}}. Most are scrolled past. But even if one in ten thousand leads to a request, that's thousands of requests a week.

They can't settle anything about Omar alone. But a habit, such as passing over everyone in their first months, shows once enough such people have been drawn.

The lists that carry a random card are a little weaker, so members in their first days don't get one. And people in no pool at all stay unknown. That's why we keep checking the pools against friendships that started without us.

## The final design {#final}

{{figure: map}}

Three flows run through the system. First, Tara opens the page on an ordinary day.

{{figure: flow-open}}

Then Tara sends Kabir a request, and he answers.

{{figure: flow-yes}}

Some days later, his card helps to teach the next ranker.

{{figure: flow-learn}}

Here's what each store keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time on the second person, not on the model's layers. What counts as a yes? What does the friendship change? Who must never be shown?

| Minutes | What to cover |
|---|---|
| 6 | Scope: what a good suggestion is, the sizes, the privacy rules |
| 11 | Steps 1 to 3: shared friends, both answers, facts as they were shown |
| 7 | Step 4: a chance for each answer, and one score |
| 10 | Steps 5 to 7: pools, new members, one person on many lists |
| 11 | Steps 8 to 10: secrets, testing by circles, people never shown |

Say early that the person on the card has to say yes too.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a plain count, and let the second person break each design in turn.

1. Count friends of friends.
2. Keep both people's answers, and wait for the second.
3. Save the facts when the card is shown.
4. Score both answers, less the price of a report.
5. Build pools at night, and adjust them every hour.
6. Help new members through school, invites and contacts.
7. Cap how many lists show one person in a day.
8. Set rules where facts enter, and check every list.
9. Give whole circles one ranker in a test.
10. Draw a few cards at random, and save the chance.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Which shared friend says the most {#shared-weight}

Tara's cousin has 30 friends. If Tara and Priya both know the cousin, they have probably met. Nina has thousands. Sharing her may mean nothing but a radio station.

{{figure: shared-weight}}

So a shared friend counts for less the more friends they have. The ranker gets this weighted count beside the plain one.

It matters for cost too. A go-between, the friend two people share, joins every pair of their own friends. So twice the friends means four times the pairs.

The builder therefore never counts through anyone with more than {{middle_limit}}, at night or in the hourly run. They can still be suggested, and still get a pool.

A member may also hide their friend list. Then we never go through them, and no card names them. Even a count would tell Tara something they chose to hide.

### People three steps away {#far-circles}

Tara and Zoya sing in two choirs that often meet. They share no friend, so no count of friends of friends will find her.

Instead, learn a place for every member on a map, so that people with similar friends sit close together. Each place is a short list of numbers, called an **embedding**. Then add the nearest people as one more source.

{{figure: far-circle}}

Why not use this for everything? It finds people who are alike, and that isn't the same as people who know each other. It has no reason to print on the card. And it's weakest for a new member, who has no friends to be placed by.

The map is learned again each week, and a new friendship pulls its two people together. So step 3 applies here too: the pair's closeness must be the one from when the card was shown.

Saving both places with every card would take {{vector_log}} a day. One whole version of the map takes {{vector_table}}. So each card saves which version it used, and we keep the old ones.

### A friendship nobody uses {#used-friendships}

Some people accept to be polite, and never say a word. So add a fourth label: did the two talk in their first weeks as friends? Its chance multiplies the chance of a friendship, so pairs likely to use it move up. It's the slowest label of all, and the other chances don't wait for it.

How often people talk differs by country and by age. Compare a pair with others like it, or the ranker simply learns to prefer chatty places.

### Chances that are safe to multiply {#true-chances}

We multiply two chances and subtract a third. That works only if each one is true: of the cards given one in ten, about one in ten should end that way. Making a chance match how often the thing really happens is called **calibration**.

To check, sort a later week's cards by the chance they were given, and cut them into groups. In each group, compare the chance with what happened. If a group is off, correct it. Check again after adding a source, since that changes the mix of people.

Two things bend the chances. First, most cards are scrolled past, so training keeps only some of those rows. Each kept row must then count for the ones left out, or every chance of sending comes out too high.

Second, the first card gets more looks than the tenth. So we count only cards that came on screen, and tell the model which place each one had. When it scores a live pool, it's told the first place for everybody. That way nobody gets credit for where they stood.

### When Tara blocks someone {#block-now}

Tara blocks a man at noon, and opens the page a minute later. He's in her pool, and she is in his.

{{figure: block-path}}

The settings take the block under both names, on every copy that answers reads, before Tara is told it's done. So every later list holds it.

A list already on his screen may still show her for a few minutes. If he taps it, the request is checked again, and stops there. Emails with suggestions are checked when they are sent, not when they're written.

A contact deleted from a phone is a little slower. Within the hour, the builder takes out anyone it found only through that number.

### Testing before anyone sees it {#before-release}

Each part has its own test on old data, and the trainer runs them all.

{{figure: goal}}

- **Pools:** of the friendships that began without us, how many of those people were in the pool?
- **Ranking:** on a later week, how many friendships sit in the first three places? Look at new members and each country apart.
- **Rules:** a fixed set of pairs that must never appear, such as Tara and Raj. One slip stops the release.

Then the new ranker scores live lists for some days without showing them. Watch people like Kabir one at a time: an average can look fine while a few are swamped.

Old weeks only judge people somebody showed, in the order they were shown. The random cards judge the rest, each with its weight.

### When a part goes quiet {#quiet-faults}

Few failures here look like errors. The list is just worse.

{{figure: parts-down}}

| What goes wrong | What members see | How we notice |
|---|---|---|
| The ranker is down | The order by shared friends | The service counts lists made without it |
| The settings are down | No suggestions | An alarm at once, since it's empty on purpose |
| The night's run is late | Yesterday's pools, with the hourly changes | The age of each pool |
| The hourly run is late | New friendships show later | The age of the last change it read |
| An app update stops sending contacts | New members get thinner lists | People found per source, each day |
| A fact is worked out differently now | A slightly worse order | A daily sample, worked out again and compared |

One measure covers much of this: accepted friendships for every request sent. If it falls after a release, look there first.

### What the graph looks like in a year {#slow-effects}

A suggestion links people who are already close. Over a year, close circles get closer, and newcomers fall further behind.

{{figure: a-year-on}}

No test of a few weeks shows this. So keep a few circles on the old ranker for months, and compare three things: friends made by new members, friendships between circles, and how unevenly friends are spread.

If the short test says yes and the long one no, trust the long one. Give new members a larger share of the pool, or a first friendship a higher value. Then test that.
