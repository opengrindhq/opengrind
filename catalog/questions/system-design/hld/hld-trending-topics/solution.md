## The question {#question}

A social app has a page for every city. It shows the ten topics people there are talking about right now, and it changes every minute.

It's Friday evening in Lisbon. At 18:00 the Old Bridge closes without warning, and Maya is stuck on it. At 18:04 she posts "Old Bridge is closed, not moving". By 18:15, 800 people have posted about it.

{{figure: question}}

The same quarter of an hour brings 5,000 posts about football, as every evening does. So the Old Bridge should be first on Lisbon's page, and football shouldn't be on it. Which rule puts them in that order? We'll build the rule first, and the system that runs it second.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is a topic that's big every day trending? | No. We want what's being talked about much more than usual, right now. |
| What's a region? | A city, a country, or the whole world. You see your city's list, and can pick another. |
| Does everyone in a region see the same list? | Yes. Ten topics, the same for everyone there. |
| How fast should a surge show up? | Within about five minutes, for something as big as a bridge closing. |
| Is a repost a post? | Yes. Someone who reposts is talking about it too. |
| If we aren't sure a topic is real, show it or hold it? | Hold it. A fake topic on the list hurts more than a real one a few minutes late. |

So we show each city, each country and the world its ten trending topics. We rank by how far a topic is above its usual level, not by how big it is. And we keep out topics pushed by one account, or by many accounts working together.

A topic also needs at least {{min_people}} in that place. Fewer isn't a trend, and the list could point at someone.

We're not picking a list for each person, and not searching the posts behind a topic. Another team decides what's true or allowed, and we obey its decisions.

## The numbers that matter {#numbers}

Two of the sizes we assume matter most. Each one breaks a simpler design later.

- **{{peak_posts}} at peak,** from everywhere. It decides whether one database can take every mention of a topic. It can't, which puts the counting in memory in step 9.
- **{{list_loads}},** all places together. It decides whether a list can be worked out when someone opens it. It can't, so step 7 works each one out once a minute.

{{all-numbers}}

## Step 1: Count the hashtags in one city {#one-table}

Lisbon's page should show what people there are talking about right now. Start with one city and one table. For now, pretend every post comes from Lisbon.

> Think first: What's the simplest thing that could show Lisbon's top topics for the last fifteen minutes?

When someone posts, the app server saves a row for each hashtag: the topic, the account, and the time by the server's own clock. When someone opens the page, a small service counts the rows of the last fifteen minutes.

```sql
-- Lisbon's page at 18:15
SELECT topic, COUNT(*) AS n
FROM mentions
WHERE at >= '18:00' AND at < '18:15'
GROUP BY topic
ORDER BY n DESC
LIMIT 10;
```

Those fifteen minutes are a **sliding window**: a stretch of time that moves forward with the clock. {{fig:last-quarter}} shows it at 18:15 and a minute later. The oldest posts drop out, and new ones come in.

{{figure: last-quarter}}

One running count for each topic would be simpler. But it can't forget, so last month's talk would still count.

At 18:15 the query finds Football with 1,800 rows, and it's first. Old Bridge has 90. Nine other topics have more than that, so the bridge isn't on the page at all.

Each page load also counts fifteen minutes of rows again. We'll come back to that. First, everyone in Lisbon is talking about the bridge. Why does it have only 90 rows?

## Step 2: Find topics in plain posts {#topics}

Maya wrote "Old Bridge is closed, not moving". There's no hashtag in it, so step 1 saved nothing. Nine in ten posts about the bridge are like hers.

> Think first: Maya's post has no hashtag. How do we know it's about the Old Bridge?

We have to read the text. A topic picker, a program between the app server and the table, reads each post before it's counted. It does three things.

1. It takes the hashtags, and finds the names in the text: places, people, teams, events. A small language model trained to mark names does this. The job is called **named entity recognition**.
2. It turns every spelling into one topic, with a table of known spellings. The table starts from lists of places, teams and people, and grows as new spellings turn up. {{fig:spellings}} shows three.
3. It keeps at most five topics from a post, so one stuffed with thirty hashtags can't feed thirty topics.

{{figure: spellings}}

We'll call one post naming one topic a mention. The picker saves a row for each.

| Option | Verdict |
|---|---|
| Count hashtags only | Breaks: it sees 90 of the 900 posts about the bridge |
| Count every word and every short phrase | Works at a cost: dozens of counts for each post, nearly all for phrases like "is closed" |
| Hashtags and names, with spellings joined | Our pick |

A fixed list of topics to look for wouldn't do. The topics we want most are the ones nobody put on a list this morning.

Count the same fifteen minutes again. Football now has 5,000 posts, and Old Bridge has 900.

The picker makes mistakes. It misses a nickname that nobody has used before. Then someone gives it a hashtag, or the spelling table learns it.

It's also the biggest part of our bill, because it runs a model on every post. At peak we need about {{pickers}}, before spares. A picker keeps nothing between posts, so when they fall behind we add more.

The counts are fuller now. But they count posts, and one account can write as many as it likes.

## Step 3: Count people, not posts {#people}

A script on one account posts about FreeCoin 6,000 times. That beats Football's 5,000, so FreeCoin is first in Lisbon.

> Think first: One account posts about FreeCoin 6,000 times and takes first place. What should we count instead?

Count accounts. However often an account posts about a topic in the fifteen minutes, it counts once. That's a **distinct count**, and it changes one line of the query.

```sql
SELECT topic, COUNT(DISTINCT account) AS people
-- FROM, WHERE and the rest stay as they were
```

{{figure: one-voice}}

FreeCoin falls from 6,000 to 1, as {{fig:one-voice}} shows. Football has 3,800 people. Old Bridge has 800, and Maya is one of them, though she posted again at 18:09.

We could limit how often an account may post. That's worth having, but an account at the limit still counts many times over. Banning it works too, once someone has spotted it. Until then, FreeCoin leads the list.

The cost is memory. We must know who has posted about each topic, not only how many posts there were.

Someone with many accounts can still push a topic up, and step 11 comes back to that. There's a bigger problem first. Football is at the top again, as it was last night.

## Step 4: Compare each topic with its usual level {#usual}

Football leads with 3,800 people. But 3,000 people talk about football at this time every evening, and we were asked for what's unusual.

> Think first: Football leads every evening. What do we need to know about a topic to say it's trending?

We need to know what's normal for it. Look at the same fifteen minutes yesterday, which are still in the table. That count is the topic's **baseline**, its usual level.

{{figure: now-and-before}}

Divide people now by people then. Football has 3,800 against 3,000, or 1.3 times. Old Bridge has 800 against 100, or 8 times. So the Old Bridge is first.

Some topics had nobody yesterday, and we can't divide by nothing. So a usual level under 1 is taken as 1.

Now a topic can only trend against itself. Dinner has about as many people tonight as yesterday, so it comes out near 1 and stays off the list. A hand-made list of boring topics would also hide football, and it would still hide it on the night football really is news.

Why yesterday, and not the quarter of an hour before? Because talk of dinner and traffic rises every evening from one quarter to the next. That isn't news either.

It costs a second count for each page load, and the table has to keep rows for two days.

Dividing worked for two big topics. Most topics are tiny.

## Step 5: Score a surge by its normal wobble {#surge-score}

Kite Club goes from 5 people to 60. That's 12 times its usual level, so it beats the Old Bridge's 8 times.

> Think first: Kite Club goes from 5 people to 60. The Old Bridge goes from 100 to 800. Which should be higher, and what sum says so?

Dividing favours the tiny: a few friends can multiply a small count. So try subtracting. Football is up 800, and the bridge is up 700, so football wins again. Subtracting favours the huge.

Ask instead how big the jump is next to the topic's normal wobble. That's how much its count moves on a day when nothing happens.

> Know first: When people post independently, most of the ups and downs cancel out. What's left is about the square root of the count. A topic with 100 people on most days often has 90 or 110.

Weather and mood push many people the same way, and that doesn't cancel. So for a big topic we allow a tenth of its usual level. The wobble is the larger of the two.

The score is the jump divided by that wobble. Statisticians call a score like this a **z-score**.

{{figure: wobble}}

{{fig:wobble}} draws the two big topics. Here's the sum for all three.

| Topic | Usual | Tonight | The jump | The wobble | Score |
|---|---|---|---|---|---|
| Old Bridge | 100 | 800 | 700 | 10 | 70 |
| Kite Club | 5 | 60 | 55 | 2.2 | 25 |
| Football | 3,000 | 3,800 | 800 | 300 | 2.7 |

Kite Club is a real surge, and it sits below the bridge. {{fig:three-rules}} ranks the three by each rule. Only the last one gives the order we want.

{{figure: three-rules}}

A topic is listed only if it passes two bars.

- It's at least {{bar}} up. For a big topic that means twice its usual level. It's far more than chance would give, on purpose. People answer each other, so real talk moves in clumps.
- At least {{min_people}} are talking about it. With a usual level of 1, eleven people already score 10. Eleven friends aren't a trend.

The second bar on its own wouldn't have saved dividing. Kite Club has 60 people, so it passes, and it's still first with 12 times.

Both bars are judgements, tuned on past days. Too low, and the list fills with noise. Too high, and it reacts late. In a small town, most of its own topics will never reach {{min_people}}.

One thing in the table is still wrong. Yesterday was Thursday.

## Step 6: Compare a Friday with past Fridays {#same-weekday}

The topic "Friday" has 1,600 people tonight. Yesterday it had 150. So it scores 97, above the Old Bridge, and it will do so every week.

> Think first: The topic "Friday" jumps every Friday. How do we keep it off the list without naming it?

Compare it with other Fridays. A pattern that comes back with the clock or the calendar is called **seasonality**, and our usual level has to follow it. So it comes from the same quarter of an hour on the same weekday.

Each night a job counts every topic's people in each quarter hour of the day, and keeps {{past_weeks}} of those counts. From them it works out tomorrow's usual levels, ready before the day begins. The table now needs only today's rows.

On the last five Fridays at this time, "Friday" had 1,500, 1,570, 1,600, 1,540 and 1,620 people. We take the middle one, 1,570. Tonight's 1,600 scores 0.2, and "Friday" is gone.

Why the middle value, and not the average? {{fig:five-fridays}} shows football on the same five nights. One was a cup final.

{{figure: five-fridays}}

The final pulls the average up to 4,270, for five weeks. A night with 7,000 people is big news. It scores 13 against the middle value of 3,000, but only 6 against that average, so it would be missed.

An average of the last seven days fails too. Six of them aren't Fridays, so "Friday" still looks like a surge.

There are two costs. A public holiday looks strange against five ordinary weeks. And a new habit takes three weeks to become usual.

The rule is right now. Every topic in our table lands where it should. But we work it all out again each time someone opens the page.

## Step 7: Work out each list once a minute {#one-list}

The pages get {{list_loads}}. Each time, the service counts, compares and sorts. And everyone in Lisbon gets the same ten topics.

> Think first: {{list_loads}}, and each runs the whole query. What can they share?

They can share the answer. {{fig:minute-of-loads}} shows one minute, both ways.

{{figure: minute-of-loads}}

A program we'll call the ranker runs the query once a minute. It saves the finished ten, with the time, in a cache: a store that answers from memory, such as Redis. The list service now only hands out what's saved.

In front of it goes a **CDN**: servers close to the readers that keep copies. Each copy is used for {{path_cdn}}, then fetched again. So most page loads never reach us. Keeping it longer would make the list older.

| Option | Verdict |
|---|---|
| Add copies of the database | Breaks: each copy still counts and sorts for every load. At {{copy_queries}} each, that takes {{query_copies}} |
| Push each change to every open app | Works at a cost: millions of open connections, for a list that changes once a minute |
| Save the finished list, and copy it close to readers | Our pick |

The cost is age. A list can be {{list_age}} old when it's read, which fits the five minutes we were given.

There's one ranker, and it can die. A second one stands by, and takes over when the cache shows a minute with no new list. Each list carries its minute, and the cache refuses an older one, so the two can't undo each other's work. Until then, readers see the last list with its time, not an error.

This is one list, for Lisbon. We owe one to every city and country, and one to the world.

## Step 8: Give every place its own list {#areas}

So far only Lisbon has a list, and we've pretended that every post comes from there. Someone in Porto, someone who picks Portugal and someone who picks the world each need their own.

> Think first: The Old Bridge matters in Lisbon, a little in Portugal, and not at all in Tokyo. What do we count, and where?

Each place keeps its own count and its own usual level for each topic. One person counts in three places: their city, their country and the world.

{{figure: three-places}}

{{fig:three-places}} shows why. The bridge is big news in Lisbon, and still listed in Portugal. In the world it scores only 4. Other cities have an old bridge as well, so 1,000 people a quarter of an hour is normal there.

How do we know where someone is? The picker looks up the account's home city, where it has mostly been over the last month. The place written in a post won't do. Anyone anywhere can write "Lisbon".

| Option | Verdict |
|---|---|
| Rank the world, then filter by city | Breaks: the bridge never makes the world's list, so there's nothing to filter |
| Save one row for each place | Works at a cost: three rows for one mention, when the city already tells us the other two |
| Save the city, and count it in all three places | Our pick |

We assumed {{areas}} in all, and the ranker now makes every one of them each minute. A town too quiet to fill its ten gets the rest from its country's list, marked as such.

The cost is that a visitor counts at home, not where they're standing. And every topic needs a usual level in each place it's talked about.

We now save every mention from everywhere, in one table.

## Step 9: Count in memory {#in-memory}

An average post names two topics. So at peak, {{mention_rate}} arrive, and each one is a row to write.

> Think first: {{mention_rate}}, and one database takes {{db_writes}}. Each row matters for fifteen minutes. Where should it live?

{{figure: mention-load}}

Each row matters for only fifteen minutes. So stop putting them in a table, and keep them in memory.

First, the picker adds each mention to a **log**, such as Kafka. That's a list on disk that's only added to, and that a reader can go back and read again.

Then a counter, a program that holds its counts in memory, reads the log. For each topic, it keeps the accounts that mentioned it, each with its city and the minute of its last mention. An account leaves fifteen minutes after that.

{{figure: last-seen}}

{{fig:last-seen}} follows Maya. Her 18:04 post puts her under Old Bridge. Her 18:09 post only changes the time beside her name. She's still one person, and she leaves at 18:24 unless she posts again.

A mention that's read twice changes nothing either. That will matter when a counter restarts.

Does it fit? Fifteen minutes of mentions at peak, one entry each, takes {{voice_memory}}. One machine holds that easily.

| Option | Verdict |
|---|---|
| Spread the table over many databases | Works at a cost: {{db_count}} with no room to spare, writing to disk what we drop in fifteen minutes |
| Estimate the people with a HyperLogLog, a tiny summary that guesses how many different accounts it has seen | Works at a cost: good when memory is short. Ours isn't, and it can't name the accounts or take one out |
| Keep a small summary of the biggest topics, such as a Count-Min Sketch, a grid of counters that can only overcount | Works at a cost: it also saves memory we don't need to save. It can't tell that an account came twice, and it needs a summary for each minute to forget |
| Keep the accounts themselves in memory, fed by a log | Our pick |

Each night, the counter loads tomorrow's usual levels. Each minute, it scores its topics in every place, and sends its best {{shortlist}} for each place to the ranker. Each quarter of an hour, it saves its counts, because the night job no longer has a table to read.

The cost is that memory is lost when the counter stops. It could read fifteen minutes of mentions again, but catching up would take longer than the five minutes we promised.

So once a minute it saves a copy of its memory, with its place in the log. A restarted counter loads that copy and the usual levels, then reads only the last minute or so again. Until it catches up, readers see the last list.

The memory fits on one machine. The work doesn't.

## Step 10: Split the counting by topic {#split}

One counter takes {{counter_rate}}, flat out. We get {{mention_rate}}. With a second counter, which of them gets Maya's next post?

> Think first: We need more than one counter. How do we choose which counter gets a mention?

Say we spread the mentions evenly. Then Maya's two posts can reach two counters, as the left of {{fig:two-counters}} shows. Each one counts her, and she's added up as two people.

{{figure: two-counters}}

So choose the counter by topic. The log is cut into parts, and the topic's name decides the part. The field that decides is called the **partition key**.

Now every mention of Old Bridge, from everywhere, reaches the same counter. Maya's posts meet there, and she counts once.

| Option | Verdict |
|---|---|
| Send each mention to any counter | Breaks: Maya counts twice |
| One counter for each place | Breaks: every mention is in the world, so the world's counter gets all of them |
| Split by topic | Our pick |

The city, the country and the world are all counted on the topic's own counter. Each counter sends its best for each place, and the ranker merges them. A topic comes from one counter only, with its whole count, so the merged list is exact.

We run {{counters}}. Each takes {{counter_share}}, half of what it can. If one dies, the others share its topics. Then they take {{counter_share_down}} each, and still keep up.

The cost is that all of one topic sits on one counter. While a dead counter's topics move, they stand still on the lists for about a minute. All other topics stay fresh.

And some nights, half the world posts about one thing. With all {{counters}} running, the busiest one still keeps up. With one dead, it has nothing to spare. Go deeper has the sum, and the fix.

It's fast, and every account counts once. So the person behind FreeCoin gets more accounts.

## Step 11: Check who's talking before we show it {#check}

FreeCoin is back. This time 900 accounts in Lisbon post about it, once each. It has no usual level, so it scores 899, and it's first.

> Think first: 900 accounts each post about FreeCoin once, so counting people doesn't help. What gives them away, and when do we look?

One person running many accounts is a **Sybil attack**. One post at a time, it looks innocent. We have to look at the accounts together, as in {{fig:look-alikes}}.

{{figure: look-alikes}}

When a topic is about to be shown in a place, the ranker asks a checker first. The checker takes up to {{sample_accounts}} from the topic's counter, all from that place. It looks for groups of {{group_min}} or more that share two of these three signs.

- Nearly the same words, or a repost of the same post.
- The week they joined.
- The address they post from: one office's or one server's. An address that a phone company shares among its customers doesn't count.

A group counts as one person. Of FreeCoin's 900 accounts, 892 posted the same sentence and joined in the same week. With the other 8, that makes 9 people, far too few to list.

The Old Bridge's 800 people wrote different things, or reposted, and they joined over many years. All 800 count, and the bridge is first.

The join week is in the account store. The other two signs have to travel with the mention. So the app server passes on the address a post came from, and the picker adds two short codes to each mention.

One is for the address. The other is for the words, and posts that share most words get nearly the same one. A repost carries the code of the post it repeats, and a mark.

The counter keeps them beside each account. They're a few bytes each, so an entry still fits in the {{voice_bytes}} we allowed.

Why two signs? News makes people write the same few words, and a whole campus can share one address. And why {{group_min}}? In any thousand people, a few joined in the same week by chance.

Reposts need one more rule. When a campus reposts Maya, hundreds share a post and an address, and they're all real. So for a repost, the second sign must be the join week. That still catches a script whose new accounts all repost one post.

The checker answers with a share: the people it found, divided by the accounts it looked at. For FreeCoin that's 9 in 900, or one in a hundred. The ranker multiplies every later count by that share, as {{fig:later-minutes}} shows. So more accounts of the same kind gain the script almost nothing.

{{figure: later-minutes}}

A share also works for a topic with far more people than one check looks at. It's used for {{recheck_min}}, then checked again. If a topic's count doubles before that, it's checked at once.

When bots pile onto a real topic, the next check takes them out of the count, and the real people keep it on the list. But one share covers everyone until the check after that. Bots that arrive just after a clean check count in full, and real people who arrive after a bad one are marked down too.

| Option | Verdict |
|---|---|
| Leave out accounts less than a week old | Works at a cost: cheap, and we can do it too, but older accounts can be bought |
| Check every post as it arrives | Works at a cost: {{peak_posts}} to look at closely, and one post alone looks innocent |
| Check the accounts behind the topics about to be shown | Our pick |

The ranker works down each place's list until ten topics pass, and asks about {{shortlist}} at most. With every list full, that's {{checked_topics}} every {{recheck_min}}, or a steady {{checks_rate}}. New topics and early re-checks come on top. When too many arrive at once, the highest on a list go first.

A pile of fakes could fill a counter's {{shortlist}} and hide the real topics below. So the ranker sends each share back to the topic's counter, which applies it before it picks. The fakes drop out a minute after their check.

What does it cost? A new topic waits up to {{path_check}} for its check. That's part of the {{show_delay}} from a post to the page, at the slowest. The Old Bridge passes the bar about two minutes after it closes, so it's listed within our five.

Real people can look like a group too. Students on one campus who each paste the same slogan share words and an address, and count as one.

And a patient group still gets through: accounts bought from many different years, which vary their words or repost one post from many addresses. They share one sign at most. That's why people at the company can overrule a check, or take a topic down by hand.

If the checker is down, new topics wait. Topics that have passed keep their last share.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is Maya's 18:04 post.

{{figure: flow-post}}

The second is one minute, from the counts to a reader's screen.

{{figure: flow-minute}}

Each topic's share stays with the ranker, and is saved beside the lists. So a ranker that takes over doesn't have to check everything again. {{fig:stores}} shows what each part keeps.

{{figure: stores}}

The fleet is lopsided. {{pickers}} read the posts, and {{counters}} do all the counting. So the first place to save money is a smaller model in the picker.

## In the interview {#interview}

Most of the time should go to the rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: trending or just big, which places, how fast, what to do when unsure |
| 7 | Steps 1 to 3: one table, topics from plain text, people instead of posts |
| 13 | Steps 4 to 6: the usual level, the score, past Fridays |
| 12 | Steps 7 to 10: one list a minute, every place, counting in memory, splitting by topic |
| 8 | Step 11: many accounts, and what the check costs |

Put a few topics with numbers on the board early. Then rank them again each time you change the rule.

Expect a push on one of these. Each is answered under Go deeper, or in the step named.

- Why not a Count-Min Sketch? (Step 9)
- Why fifteen minutes?
- A story stays big for a week. Is it still trending?
- A counter dies. What do readers see?
- Half the world posts about one match. What breaks?
- How would you know the list is any good?

What each level should show:

{{levels}}

## Recap {#recap}

We ranked one small table again and again, and each new row broke the last rule. Then we made the rule fast.

1. Plain posts: read the text, and join the spellings.
2. One loud account: count people.
3. Football every night: compare each topic with its own usual level.
4. Tiny topics: divide the jump by the normal wobble.
5. Every Friday: take the middle of five past Fridays.
6. Thousands of page loads: one saved list for each place, once a minute.
7. Too many mentions to write: a log, and accounts in memory, split by topic.
8. A crowd of fake accounts: check who's talking, and keep the share that's real.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Why fifteen minutes? {#window}

Say people start posting about the bridge as soon as it closes, at the same pace all through. That's {{bridge_extra}} more than usual in the quarter of an hour. When does the topic pass the bar of {{bar}}?

{{figure: time-to-show}}

Count an hour at a time, and its usual level is 400. The wobble is 40, so it needs 400 extra people. That takes {{pass_long}}, which breaks our promise. With fifteen minutes it needs 100 extra, and passes after {{pass_ours}}.

Five minutes would be quicker still, at {{pass_short}}. But it costs the quiet places. Kite Club's 60 people become about 20, which is below the {{min_people}} we ask for. Small counts also jump about more.

Now add up the promise. The bridge needs {{pass_ours}} to pass the bar. Then its latest posts take a path, each part at its slowest.

| Part of the path | At the slowest |
|---|---|
| From a post to its counter | {{path_log}} |
| Waiting for the next minute's ranking | {{path_wait}} |
| Scoring and merging | {{path_score}} |
| The check of a new topic | {{path_check}} |
| A copy near the reader running out | {{path_cdn}} |

That's {{show_delay}}, so the bridge is on every screen a little over four minutes after it closes. Real talk starts more slowly than this, which is why the promise says "about five".

### Where the usual level comes from {#usual-level}

Each quarter of an hour, each counter saves how many people each topic had in each place. Nearly all topics had one or two. We don't save those: a missing count is read as 1, which is where the score starts anyway.

The fifteen minutes before 18:07 cover parts of two quarter hours. So the usual level is a mix of the two, by how much of each it covers.

Times are local to each city. When the clocks change, "Friday at 18:00" still means the same part of the evening. A country with several time zones, and the world, use one fixed clock.

Some days aren't like any other. For public holidays, a small calendar tells the night job to use the last Sunday's levels, or last year's holiday. It's a rough guess.

A topic with no past gets a usual level of 1. So a new name needs {{min_people}} and a clean check, and nothing more.

### How a topic leaves the list {#leaving}

Mostly, talk dies down by itself. As people stop posting, they leave the count after fifteen minutes, and the score falls.

But a score doesn't fall in a straight line. The one in {{fig:enter-and-leave}} crosses the bar five times in an hour, so the topic would flicker on and off.

{{figure: enter-and-leave}}

So a topic needs {{bar}} to get on the list, and only 7 to stay. It now leaves once. A higher bar to enter than to stay is called **hysteresis**.

A story can also stay big for weeks. Against past Fridays, it would score high until three of the five hold it. So we compare with yesterday too, and use the higher of the two levels. Then yesterday's news has to grow again to stay.

The cost: a second, different surge in the same topic is harder to see the next day.

### A counter dies {#counter-dies}

The log has a coordinator, which keeps track of which counter reads which part. Each counter reports to it every few seconds. After {{dead_after}} of silence, the coordinator gives its parts to the other counters, as {{fig:counter-restart}} shows. That gives each part a new owner.

{{figure: counter-restart}}

Each new owner loads the last copy for its parts, which takes about {{copy_load}}. The copy is up to {{copy_every}} old. So it goes back to the place in the log that the copy names, and reads on from there. Some mentions are read twice this way. That's harmless, since they only set the same account's time again.

The others have speed to spare, so they catch up in {{catch_up}} from the moment the counter died. Without a copy they'd read the whole quarter of an hour again, and take {{no_copy}}. That would break our promise.

Until then, the ranker uses the last report it had from the dead counter, for {{recheck_min}} at most. Those topics stand still, and no reader sees an error.

What if the old counter was only slow, and wakes up? Each part has a **fencing token**, a number that goes up with each new owner. Every report, saved count and copy carries it. The ranker and both stores refuse a number lower than the last one they saw.

### When half the world posts about one thing {#huge-topic}

On the night of a World Cup final, {{huge_share}} of all posts may name one match. All of them go to one counter, on top of its share of everything else.

{{figure: final-night}}

With all {{counters}} running, that counter takes {{huge_load}}, and keeps up. With one dead, whoever has the match takes {{huge_down}}. That's exactly the limit. And if the dead one is the counter that had the match, its new owner starts behind and never catches up.

We know when finals are played. So before one, we run {{night_counters}}. Then the busiest takes {{huge_ready}} even with one dead. Parts of the log move to the new counters with their copies, as they do when one dies.

If the match's own counter dies now, its new owner has speed to spare, and is up to date in {{huge_catch_up}}. Until then the match stands still on the lists.

A surprise of that size can't be planned for. If one counter falls behind, we split its topic by account over several counters.

1. Each helper loads the topic's accounts from the last memory copy, and keeps only its own: say, ids ending in 0 or 1. Without this, people already counted would be counted again when they next post.
2. Pickers send the topic's new mentions to the helper that has the account.
3. The old part of the log still holds a backlog. Each helper reads it from the copy's place, and skips the accounts that aren't its own. Skipping is much cheaper than counting.
4. The old counter skips the topic, and catches up with its others.

Each account is now in one place, and a repeat just keeps the later time. So no one is counted twice, and the ranker adds the parts up. Until the helpers catch up, it uses the old counter's last report.

### Two names for one story {#same-story}

"Old Bridge" and "Bridge Closure" may both be on the list, for one event. The words don't tell us they belong together. The people do.

The ranker asks the two counters for a sample of each topic's accounts, chosen the same way on both: say, all accounts whose id ends in 7. If more than half of the smaller topic's people are also in the larger one, we show only the larger. This works only because we kept the accounts.

### Taking a topic down now {#take-down}

Sometimes a topic has to go at once: it names a private person, or it slipped past the check. The review team adds it to a block list, with the place and the reason.

{{figure: clear-copies}}

The ranker looks at the block list every few seconds, and before every save. When it sees the new row, it saves the list again without the topic, then tells the CDN to drop its copies. If that call fails, the copies still run out within {{path_cdn}}.

If the block list can't be read, the ranker uses the last version it has.

What if Maya deletes her post? She still counts until her fifteen minutes are over. The list only ever shows a topic's name, never who posted.

### Is the list any good? {#tuning}

Each day, a few reviewers mark a sample of listed topics as real or not. They also mark well-known events that never made the list. That gives three numbers to watch: the share of false topics, the events we missed, and how late each real one came.

To change a bar, we don't guess. A small job copies every mention from the log to files, and keeps them for two weeks. We run those days again with the new bar. Then we compare the lists with the marks. Lower the bar, and we find more real surges and more false ones.

A rise in small, new topics at the top is the first sign of a new trick. So is a day when the checker finds far fewer groups than usual.
