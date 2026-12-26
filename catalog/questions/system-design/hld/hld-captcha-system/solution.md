## The question {#question}

Saffron is a busy recipe website, and every recipe has a comment form. Rosa wants to post one comment under a soup recipe. A bot wants to post thousands of adverts there. A bot is a script: a program that fills in forms.

{{figure: question}}

Design the service that websites like Saffron ask before they accept a form. Is this a person or a script?

Here's one problem to keep in mind. A script can send anything a browser can, and its owner can pay real people to help. So what can we ever be sure of? Step 9 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who calls us? | Websites. They put our widget on a page, and want a verdict before they accept a form, a login or a comment. |
| Which is worse, a bot that gets in or a person who is locked out? | A person locked out. Some bots will always get in. Make it slow and expensive for them. |
| Do we block visitors ourselves? | No. We say what we think, and the website decides. |
| Must everyone solve a puzzle? | No. Most people should have nothing to do. |
| What about people who can't see or hear a puzzle? | They need a way through that works for them, and not a weaker one that bots will pick. |
| What if we go down? | The websites' forms must keep working. |

So the service tells a website whether a form was likely sent by a person. Each solved puzzle, and each pass we give, works only once. A website never waits more than {{verify_timeout}} for us. And an attack on one website must not slow the others.

We're not judging the comment itself. Whether its text is an advert is Saffron's own check. We're also leaving out bots that only read pages.

## The numbers that matter {#numbers}

Thousands of websites use us, and together they send {{day_checks}}. Two numbers decide something.

- **{{peak_checks}}** at the busiest moment. This decides whether one store can count what every visitor does. That's step 5.
- **{{puzzles_day}}** a day, if one check in twenty ends in a puzzle. This decides whether people can make the puzzles by hand. That's step 7.

These rest on assumptions, and so do the limits we choose. The rest are here if you want them.

{{all-numbers}}

## Step 1: Show a puzzle and check the answer {#one-puzzle}

Saffron wants comments from people and none from scripts. So ask for something a person does easily and a simple script can't.

> Think first: Rosa and a script are both at Saffron's comment form. What's the simplest thing that lets Rosa through and stops the script?

Show a picture cut into squares, and say "pick the squares with a bicycle". We made a set of these by hand.

Saffron puts our widget on its page, a small piece of our code that runs in the visitor's browser. The widget asks our server for a puzzle. The server picks one and saves a row: an id, the right answer, and when the row runs out. One puzzle shown to one visitor, with its row, is a **challenge**.

{{figure: puzzle}}

{{fig:puzzle}} shows what goes where. The browser gets the picture and the id, never the answer. If the answer came along, a script would read it out of the page.

Rosa picks squares 2, 5 and 6. Our server takes the row out of the store, compares, and says yes or no. The widget then tells the page that she passed.

The row goes whether she was right or wrong. So each puzzle gets one try, and a script can't guess again and again at one picture.

The rows live in memory, in a fast store such as Redis. A challenge matters for only {{challenge_life}}, and then its row deletes itself.

It costs Rosa a few seconds, and one wrong square means a whole new puzzle.

But look at who tells Saffron that she passed. It's her own browser.

## Step 2: Let the website's server ask us {#ask-us}

The bot never opens the page. It sends a form straight to Saffron's server, with "passed: yes" written in it. Saffron believes it.

> Think first: The bot sends the form straight to Saffron's server and claims it passed. How can Saffron know?

Hiding that claim in scrambled code doesn't help. The bot's owner has the same page, and can work out how it's made.

So Saffron's server must hear it from us. When Rosa's answer is right, our server makes a **token**: a long random string that nobody can guess. It saves the token in the store, with the website it's for. The widget puts the token in the form.

{{figure: skip-page}}

Before Saffron's server accepts a comment, it sends us the token and asks, as {{fig:skip-page}} shows. We call this the verify call. We say yes only if we made that token, for Saffron. Asking from the website's own server like this is **server-side verification**.

Saffron has two keys for this. Its secret key stays on its server, and proves to us who is asking. Its site key sits in the page for everyone to see, and only says which website the widget is on.

The cost is a call to us for every form, and Saffron waits for it. A website that skips the call has no protection at all. A form with no token isn't posted, and step 12 says what to do when that form is Rosa's.

The bot now needs a real token. How many comments is one token good for?

## Step 3: Make each token work once {#use-once}

The bot's owner solves one puzzle by hand, and copies the token. Then the bot sends it with 1,000 comments. We made that token, for Saffron, so we say yes 1,000 times.

> Think first: The bot solves one puzzle and sends the same token with 1,000 comments. What do we change?

Sending something again because it was good the first time is a **replay attack**. Giving the token a short life doesn't stop it. A script sends 1,000 comments in seconds.

So take the token out of the store when it's checked. The first verify call finds it, and the next one doesn't.

There's a trap here. Suppose a server first looks for the token, and then deletes it.

{{figure: same-token}}

In {{fig:same-token}}, the bot sends one token twice at the same moment. Both servers look, and both find it. Then both delete it, and both say yes.

Finding and deleting must be one step that nothing can come between. That's called an atomic step, and in-memory stores offer one.

{{figure: one-take}}

Now the store hands the token to one server, and tells the other there's nothing there.

An unused token deletes itself after {{token_life}}, so nobody can save up a pile for later. The widget therefore gets its token when Rosa presses Post. If it did that when the page opened, a long comment would outlive its token.

One cost is left. If our yes gets lost on the way back, Saffron asks again and finds no token. "When a website asks twice", under Go deeper, fixes that.

So one puzzle now buys one comment. That's fair to the bot. Is it fair to Rosa?

## Step 4: Skip the puzzle for most people {#risk-score}

Rosa now stops for a puzzle at every form, about {{puzzle_seconds}} each time. We promised that most people would have nothing to do.

> Think first: How can Rosa get through without a puzzle, while the bot still meets one?

Judge the visitor first, and show a puzzle only when in doubt.

| Option | Verdict |
|---|---|
| A puzzle for everyone | Works at a cost: every person pays for the bots, and some give up on the form |
| No puzzles, and refuse anyone who looks like a bot | Breaks: a person who looks odd has no way through |
| Judge first, and show a puzzle when in doubt | Our pick |

When Rosa presses Post, the widget asks our server for a token. The server adds up points from what came with the request.

What kind of address is it, a home or a data centre? Is a tool driving the browser? Have we seen this browser before?

The stronger the sign, the more points. The total is a **risk score**, from 0 for a likely person to 100 for a likely bot.

An address here is the network address each request comes from. We keep a table that says what kind each one is.

To know a browser again, the widget leaves a cookie in it, a small note sealed so that nobody can change it. It says when we first saw this browser, and at which address. With no cookie, or on another address, the browser counts as new. So a bot gains nothing by deleting its cookie or copying one around.

{{figure: score-card@risk-score}}

{{fig:score-card}} adds up the points. Rosa is at home, in an ordinary browser, and new to us: 20. The bot runs in a data centre, a tool drives its browser, and it's new too: 90.

Under 30, the token comes back at once, and Rosa sees nothing. At 30 or more, a puzzle comes first. We never refuse on the score. A wrong puzzle costs a person a few seconds, and a wrong refusal locks her out.

A browser can lie about itself. So what we see ourselves, such as the address, counts for more. The widget may also send how the visitor typed and moved the pointer. A bot can fake that too, so a strange pattern only adds points, and a missing mouse adds none.

We don't tell the browser its score, or the bot's owner would tune against it.

The points are guesses at first, and some people will score too high. "Setting the points", under Go deeper, says how to improve them.

This score judges one request at a time. What if the bot hides its two tells?

## Step 5: Count tries across every website {#every-website}

The bot moves to a home address and an ordinary browser. Now it scores 20, the same as Rosa. Then, in one minute, it makes 2 tries on each of 500 websites. No website sees anything odd.

> Think first: The bot now looks just like Rosa, and makes only 2 tries on each website. What can we see that Saffron can't?

Each website sees 2 tries. We see all of them, because all 500 websites ask us.

{{figure: many-websites}}

So keep a count for each address, whichever website the try was for. Each check adds one to its address's counts, for the last minute and the last hour, and reads them back. So does each wrong answer. This is a **velocity check**: a count of tries from one source over a short time.

A high count adds points. In {{fig:many-websites}}, one address made 1,000 tries in a minute. No home does that, so it adds 60 points to its 20.

{{figure: score-card@every-website}}

The bot is back at 80, on its next try at any of the 500 websites.

Where do the counts live? Not in each server's own memory. The bot's tries land on all our servers, so each one would see only a few. They go in the shared store beside the tokens, and delete themselves when their time is up.

{{figure: store-load}}

But one store can't keep up. Each check touches it {{ops_per_check}}: two counts, a token saved, and a token taken. {{fig:store-load}} shows the sum at peak, {{peak_ops}} against the {{store_ops}} one store takes.

So we run several stores, and the address decides which one holds its counts. That's called sharding.

The cost falls on people who share an address. A phone network can put thousands of people behind one, so its count is always high. They get puzzles they didn't earn. The next step makes that fairer.

And the count follows an address. An address is something the bot can change.

## Step 6: Catch a bot that changes address {#new-addresses}

The bot's owner now rents 3,000 addresses, all in people's homes. In one hour, each of them sends Saffron one comment. Every address's count is 1, and so is Rosa's.

> Think first: Now 3,000 comments come from 3,000 different home addresses, one each. What do they still have in common?

It's still one program on all of them. Every browser gives away dozens of small details, such as its version, the screen size, the fonts, and how it opens a connection. Together they make a **browser fingerprint**. It doesn't name a person. Many people with the same phone share one.

So count tries by fingerprint, for each website. A fixed limit won't work, though. A popular phone's group is always big, and a rare browser's group is always small. So compare each group with its own usual count for that hour.

{{figure: usual}}

In {{fig:usual}}, the bot's group usually sends Saffron 20 comments in this hour. Today it sends 3,000. Rosa's group is about where it always is.

Our first rule is simple. Under three times its usual, a group adds nothing. From three times it adds 25 points, and from ten times it adds 60. So the bot is at 80, and Rosa stays at 20.

{{figure: score-card@new-addresses}}

These counts live in the stores too, placed by website and group. A busy website would send one store thousands of tiny updates a second. So each of our servers adds up its own tries, and sends the store one sum a second.

A job saves each group's total every hour. Each night, it works out the usual count for every hour from the past weeks.

The same comparison makes step 5 fair to shared addresses. A phone network's address that always sends 1,000 tries a minute now adds nothing.

Noor's office is another case. It usually sends 40 tries an hour. Today the whole office is in a soup contest on Saffron, and it sends 120. That's three times its usual, so it adds 25.

We could keep a list of rented addresses instead. But they're real homes, so the people living there would be on the list too.

Comparing groups has a cost. A small group can double by chance, so the first few dozen adverts get in with no puzzle. Its score reaches 80 only once the group has sent 200, ten times its usual. Real people in that group get puzzles for the hour too.

And a bot can copy a different popular phone every time. Then only Saffron's total is left to compare, and everyone there scores higher.

So the bot gets a puzzle again. But it has seen many of our puzzles before.

## Step 7: Make puzzles faster than bots learn them {#fresh-puzzles}

We have {{old_set}}, made by hand. Spread over many addresses, a bot asks for {{fetch_rate}}. In {{collect_time}} it has asked for that many, and seen most of the set. Its owner solves each one once, by hand. From then on, the bot looks the answer up.

> Think first: The bot saves every puzzle it's shown, with the answer. How long does a fixed set last, and what do we do?

Ten times as many puzzles would last ten times as long, about a day. So use each puzzle once.

We show {{puzzles_day}} a day, and people can't make that many. A worker can: a program that runs in the background, away from the visitors. This one is the puzzle generator. It takes photos whose content it knows, then crops, bends and mixes them on a grid. It knows the right squares because it placed the bicycles there.

{{figure: pool}}

{{fig:pool}} follows one puzzle. Finished puzzles wait in a pool that holds a day's worth. The pictures sit in object storage, which is cheap storage for many files, such as S3. The answers sit in the database, with a list of the puzzles not used yet.

Each of our servers takes a few off that list at a time, in one atomic step, as in step 3. So no two visitors get the same one.

The cost is a worker that runs all day, and a pool to watch. If the pool runs dry, we hand out used puzzles again and raise an alarm. Some bots will know the answers.

A new puzzle stops a bot that looks answers up. It doesn't stop software that can read a picture. Step 9 comes to that.

And every puzzle we make is a picture. Not everyone can see one.

## Step 8: Give everyone a way through {#other-ways}

Noor is blind, and uses a screen reader, a program that reads the page aloud. It's contest day at her office, so she scores 45: 20 for being new, and 25 for the busy address. She gets a grid of bicycles. Her screen reader says "image".

> Think first: Noor is blind and gets a picture puzzle. What do we offer her that doesn't become the bots' favourite way in?

| Option | Verdict |
|---|---|
| Describe the picture in text | Breaks: words good enough for Noor give a script the answer |
| Offer sound as the only other way | Breaks: someone who can neither see nor hear is still locked out |
| A picture, a sound, or unlocking a device | Our pick |

So let her choose among three ways, as {{fig:ways}} shows. The first is the picture. The second is sound: type the words you hear. The puzzle generator makes these too, and each is used once.

The third needs neither sight nor hearing. She unlocks her phone or laptop the way she always does. The device then signs our challenge: it adds a seal that only its own key can make.

That key sits in its hardware, and its maker vouches for it. So we know it's a real device. This is **device attestation**. Not every device or browser offers it, so it can't be the only other way.

{{figure: ways}}

Every way starts from the same score, gets one try for each challenge, and ends in the same kind of token. No way skips the score or gives a better token.

The rest has to be fair too. Moving by keyboard, with no mouse, is how a screen reader works, so it adds no points. A challenge lasts {{challenge_life}}, because listening takes longer than looking.

This has a real cost. Bots pick the easiest way, and speech software is good at sound. Someone can also unlock a rack of real phones. So we count the passes for each way.

When sound is used far above its usual, a pass by sound adds 20 points. That's kept small on purpose. Noor would go from 45 to 65, and step 9 shows that her comment still gets in. But it lands on blind people too, and one who already scored higher may have to wait. We never switch sound off.

Someone with none of the three still needs help from the website, such as a link by email.

And here's what no puzzle can fix, of any kind. A right answer only shows that somebody solved it.

## Step 9: Tell the website how sure we are {#how-sure}

The bot sends our puzzle to people who are paid to solve them, about {{solve_price}} for each one. The right answer comes back in seconds. Our token is real, and Saffron gets an advert.

> Think first: The bot pays a person to solve the puzzle. The answer is right and the token is real. What can we still tell Saffron?

These paid solvers are a **CAPTCHA farm**. They solve any puzzle that people can. Image software now solves many too.

So a puzzle is a price, not a wall. That's the answer to the problem from the start: we can never be sure. And our token hides that, because it turns all we know into a plain yes.

So say what we know. Save the risk score with the token, and return it from the verify call: "solved, risk 80". The website decides what that means for this form.

{{figure: decide}}

{{fig:decide}} shows Saffron's choice. A comment under 70 is posted, and the rest wait for a person to read. Rosa has 20, so she's in. Noor solved her puzzle, and her 45 is well under the line. The bot's puzzle was solved too, but its 80 is held.

A solved puzzle doesn't lower the score. It only shows that someone paid the price.

| Option | Verdict |
|---|---|
| Harder puzzles | Breaks: paid people still solve them, and Rosa and Noor find them harder too |
| Return the score, and let the website act on it | Our pick |

The cost is reading. Someone at Saffron has to go through the held comments, and a few will be from real people. They read the lowest scores first, so a bot's pile sits at the bottom. We suggest 70 as a line to start from, and each website moves its own.

The design works now, but all of it runs in one place.

## Step 10: Check a token made in another region {#two-regions}

That one place is Frankfurt. If it goes dark, every form on every website stops. And a visitor or a server near Virginia waits {{region_trip}} on each call to us. So we run everything in a second region too, a separate group of machines in Virginia. Each browser and each website's server asks the nearer one. Each region has its own puzzle pool, and either pool can last everyone a day.

That breaks something. Rosa's token was made in Frankfurt. Saffron's server is in Virginia, and asks our servers there. They have never seen it.

> Think first: Rosa's token was made in Frankfurt, and Saffron's server asks Virginia. How does Virginia check it, and make sure it's used once?

We could copy every token to both regions. But the bot sends its token to both at the same moment.

{{figure: spent-twice}}

In {{fig:spent-twice}}, both regions say yes before either hears about the other.

Instead, let the token carry its own facts. Frankfurt writes them in: an id, the website, the form, the score, when it runs out, and where it was made. Then it adds a signature, made with a key that only our own servers hold. Change one letter, and the signature no longer fits. This is a **signed token**.

{{figure: token}}

Virginia can check most of {{fig:token}} by itself. It turns away fakes on the spot, and tokens that ran out some seconds ago by its own clock. The score is encrypted, so the bot can't read it. Both regions hold every website's keys.

One fact can't be in the token: whether it has been used. One place must decide that, and it's the region that made it. Virginia asks Frankfurt. Frankfurt writes the id down as used, but only if it isn't there yet, in one atomic step.

{{figure: first-use}}

Two clocks never quite agree, so in a close case Frankfurt's clock decides whether the token has run out. That's why it can forget a used id after {{token_life}}. By then the token is dead anyway.

| Option | Verdict |
|---|---|
| Put the region's name on the random token, and look it up there | Works at a cost: every fake crosses the ocean too, and we save tokens nobody uses |
| Sign the facts, and let the region that made it decide on the first use | Our pick |

The verify call takes {{region_trip}} longer when the token came from the other region. Counts stay in each region, and the regions swap their highest ones every few seconds. So a bot that works both gets a short head start.

Every website still shares each region. What if one of them is attacked?

## Step 11: Keep one website's attack to itself {#one-flood}

A concert goes on sale on another website, Ticketline. Bots send {{flood_rate}} there. All our websites together make {{peak_checks}} at peak. Rosa's comment on Saffron now waits behind the bots.

> Think first: Bots send Ticketline far more checks than all our websites make together. How do we keep Rosa's comment on Saffron quick?

Adding servers takes minutes, and we'd pay to serve bots. Turning Ticketline's protection off is what the bots want: the tickets would be gone in a minute.

So give each website a share, the most checks a second that each region takes for it. Ticketline's is {{website_share}}. A thin layer of front servers now takes every browser's call first. These are cheap machines that only count calls and pass them on. They hold each website to its share.

{{figure: shares}}

Each front server lets in its own slice of the share, counted in its own memory. A try over the share gets a tiny reply: wait a few seconds, then try again. Turning extra work away early is **load shedding**.

That's far cheaper than a check, so we can size the front servers for the flood in {{fig:shares}}. Giving every try a puzzle would do the opposite. A puzzle is work for us, and our work is what the flood uses up.

Who should wait first? Each front server also keeps a short list, in memory, of the addresses far above their usual. It fetches the list from the stores every few seconds. While Ticketline is over its share, those addresses are told to wait first. So a flood from few addresses leaves the share for the fans.

Behind the front servers, each region has room for the whole peak plus one website at its full share: {{region_room}}. That also covers losing the other region. Verify calls don't pass through the front servers. They come from websites we know by their secret key, and have a share of their own, so a flood of browsers can't push them out.

When the flood comes from many addresses, real fans wait too. That's the cost. If several websites are flooded at once, we cut every share that's over its usual until the region fits again.

A share protects websites from each other. It doesn't help if we stop answering altogether.

## Step 12: Decide what happens when we don't answer {#no-answer}

Websites wait for our verdict on every form. If we go silent, comments, logins and sign-ups stop on thousands of websites at once.

> Think first: Saffron's server asks us about a token, and no answer comes. What should it do with Rosa's comment?

Settle it before it happens. Saffron's server gives the nearest region half a second, then asks the other one. After {{verify_timeout}} in all, it follows a plan its owner chose for that form.

| Option | Verdict |
|---|---|
| Refuse every form, called failing closed | Works at a cost: no bot gets in, and nor does Rosa. Right for a few forms, such as moving money |
| Accept every form, called failing open | Works at a cost: forms keep working, and now knocking us over pays off for the bots |
| Accept it, but hold it or ask for one more proof | Our pick |

To **fail open** is to let things through when the check gives no answer. The middle way is better here. Saffron takes the comment and holds it for a person to read. Rosa's page says it will appear soon. A login could ask for a code by email.

{{figure: silence}}

{{fig:silence}} shows two cases. First, only Frankfurt is quiet. The widget gets no answer there, so it goes to Virginia, which makes new tokens. That leaves the tokens Frankfurt had already made. Their signatures are good, but were they used?

Virginia waits {{peer_timeout}} for Frankfurt. Then it writes the id down itself, in the same atomic step. It answers "real, first use not confirmed", with the score. So a second try with that token fails in Virginia.

At worst, the bot had spent it in Frankfurt just before, and the token passes once in each region. All of those tokens run out within {{token_life}}. Without that write, one token would pass again and again until then, which is the trick step 3 stopped.

In the second case, both regions are quiet, and Saffron follows its plan.

Then there's a form with no token at all. Perhaps Rosa's browser couldn't load our widget. The bot will send the same thousands of times, even on a day when we're up. If Saffron held them all, the adverts would bury the real comments.

So Saffron asks for one more proof first: open a link that it sends by email. A script that only fills in forms never does, and its comment goes nowhere. Rosa opens hers, and then her comment is held.

A bot can open emails too, and in an outage it can send made-up tokens. So this list has limits: {{held_address}} from one network address, and {{held_form}} for the whole form. Past either one, Saffron takes no more that hour. It asks Rosa to try later, and keeps her words on her page.

The cost is delay: Rosa's comment appears late. If a bot fills the list during an outage, she has to come back. And each website must try its plan out before it's needed.

Two cases are still open. Our yes can get lost on the way, and a store can restart and forget which tokens were used. Go deeper takes both.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. In the first, Rosa posts a comment and sees no puzzle.

{{figure: flow-post}}

In the second, Noor gets a puzzle and picks sound.

{{figure: flow-puzzle}}

Here's what each part stores.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: reuse, risk, and what happens when you're down. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who calls, which mistake is worse, who can't see or hear a puzzle |
| 8 | Steps 1 to 3: a puzzle, the verify call, tokens that work once |
| 12 | Steps 4 to 6: the score, counts across websites, groups against their usual |
| 8 | Steps 7 to 9: fresh puzzles, other ways through, a score for the website |
| 12 | Steps 10 to 12: two regions, a flood on one website, no answer |

Give the checks a second, then do each sum when it decides something: the load on the counts, the puzzles in a day, one website's flood.

Expect a push on one of these. Go deeper answers each.

- The website asks twice about the same token. Does Rosa get refused?
- The store that remembers used tokens restarts. What can be reused?
- A token earned on the comment form is sent with a login.
- How do you know your scores are any good?
- You see visitors on thousands of websites. What do you keep?

What each level should show:

{{levels}}

## Recap {#recap}

We put Rosa and a bot at one form, and let the bot make its next move each time.

1. It guesses: a puzzle, one try each, with the answer on our side.
2. It lies to the website: the website's server asks us.
3. It sends a token twice: find it and delete it in one step.
4. Rosa shouldn't pay for it: a score first, and a puzzle only when in doubt.
5. It spreads over websites: count each address across all of them.
6. It changes address: compare each group with its usual.
7. It learns the puzzles: a worker makes new ones, each used once.
8. Noor can't see them: sound or her own device, from the same score.
9. It pays people: tell the website how sure we are.
10. The load and the outages: signed tokens, a share for each website, and a plan for silence.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a website asks twice {#repeated-call}

Saffron's server asks about Rosa's token. We write it down as used and say yes, but our yes is lost on the way. Saffron asks again, and we'd say it's used already. Rosa's comment is refused, though she did nothing wrong.

So Saffron's server makes a **request id** for each form, and sends it with the token. We save that id beside the used token. If the same token comes back with the same request id, it's the same question, and it gets the same yes.

{{figure: asks-twice}}

The bot can't use this. Two comments are two forms, so Saffron's server gives them two request ids.

Saffron should ask twice within its {{verify_timeout}}, half a second each. The slowest answer is one where Virginia waits {{peer_timeout}} for Frankfurt, and that fits.

### When a store restarts {#store-restart}

Used token ids and counts live in memory. Each store has a copy on another machine that follows it, a moment behind. If the store stops, the copy takes over within seconds. But the last few writes may be missing, so a token that was just used can look unused.

{{figure: switch}}

For {{token_life}} after the switch, that store answers "first use not confirmed" for any token made before it, and the website follows its plan. It still writes each id down, so a token passes at most once more.

The counts lose only that last moment. If the copy is lost too, that store starts empty. Its counts are right again within the hour, and until then some bots skip a puzzle.

Each region runs {{stores}}, and each copy can carry its store's whole load. With addresses spread evenly, no store works at more than half of what it can take, even in a flood. That leaves room for an uneven moment.

### When a token is used in the wrong place {#passed-on}

A bot can earn an easy token on the comment form, then send it with a login. So the token names its form. Saffron's server says which form it's checking, and we refuse a token made for another one.

It can also copy Saffron's site key onto a page of its own, and collect tokens from the people who visit. But the browser tells us which website the widget runs on, and we make tokens only on the websites Saffron listed. A script can lie about that. It then gets a token scored on its own address, which is no better than asking directly.

Last, a token can be sold and used from somewhere else. Saffron may send us the address the form came from. If the token was made on another one, that adds points, and never refuses. A phone changes address when it leaves the house.

### Setting the points {#better-points}

The first points are picked by hand. To do better, we need labels: past requests where we know the truth.

Websites can report them. Saffron tells us which comments its readers marked as adverts, and which held ones were fine. A login page tells us which logins turned out bad. A solved puzzle is no label, because bots pay people to solve them.

With enough reports, a trained model can replace the hand-picked points. Run it silently beside the old score first. Watch one number above all: how many real people get a puzzle.

How a visitor types and moves can go into the model too. Watch that it doesn't quietly punish a screen reader, or a hand that shakes. And bots play back recordings of real people, so it never clears anyone.

A new website has no usual counts. Until it has a few weeks of its own, compare it with websites of its size. And a patient bot can grow slowly, until its traffic looks usual. The reports catch that one.

### What we keep about people {#privacy}

We see visitors on thousands of websites. That's a lot to know, so keep little.

- Addresses are kept scrambled, with a key that changes every day, and deleted after some hours.
- A fingerprint is boiled down to the name of its group, and we keep only that. The name stays the same for weeks, or we couldn't compare a group with its usual. A group is never stored beside an address, and very small groups are counted together as one.
- The cookie stays in the visitor's own browser. We keep no list of browsers.
- We don't keep which pages someone visited. A count says how many tries, not where.
- We don't record who chose sound. A list of blind visitors is one that nobody should have.

Shared addresses need a usual count too, and a daily key would break it. So those few busy addresses are kept unscrambled, in a list of their own.

### When a flood empties the puzzle pool {#pool-dry}

Each region's pool holds a day of puzzles for everyone, at the normal rate. Now Ticketline runs at its full share in Frankfurt, and every try there gets a puzzle. That empties Frankfurt's pool in {{pool_drain}}.

So each website may take only part of the pool in an hour. When Ticketline has had its part, its visitors get puzzles that were used before, oldest first. Saffron's visitors still get new ones. Meanwhile we add workers to the puzzle generator.

Some bots will know the reused answers. They still carry a high score, and Ticketline still sees it.

### Changing the signing key {#signing-key}

Anyone who has the signing key can make tokens. So we change it regularly, and each token names the key that signed it.

New tokens use the new key. Both regions still accept the old one for {{token_life}}, until its last token has run out. Then we delete it.

If a key leaks, we can't wait. We drop it at once, and every token it signed is refused. Anyone posting at that moment presses Post once more, and the widget brings a fresh token.
