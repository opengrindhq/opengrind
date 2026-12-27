## The question {#question}

Nadia lives in New York. On a trip to Paris she signed in on a library computer, and forgot to sign out. On Monday, at home, she remembers.

At 10:02 her phone lists every place she's signed in, and she taps Remove beside the library's. Someone in Paris is still clicking on it.

{{figure: question}}

Design the service that keeps people like Nadia signed in, across all of a company's apps. It must also end any session she wants ended.

One question measures every design on these pages. She taps Remove at 10:02. When does the last click on that computer still work?

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| Do we check passwords too? | No. A sign-in service does that. It tells you "this is Nadia", and which of her passwords it checked, by number. |
| How long should someone stay signed in? | For weeks, on the web and on the phone, as long as they keep coming back. But not for ever. |
| When a session is ended, how soon must it stop working? | Within {{end_promise_s}}, on every server we have. |
| Where do the apps run? | In two regions, America and Europe. A person is served by the nearer one. |
| And if one region is cut off from the other? | Let people go on reading, for up to {{short_min}}. Refuse anything that pays, or that changes an account. |
| Does a password change end the device it was made on? | No. It ends all the others. |

A **session** is one signed-in device. On every request, we must know whose session it is and that it hasn't ended. People see their own sessions and can remove one. And a copy of our database must not let anyone in.

We say whose session it is, and the app decides what that person may do. We're leaving out checking passwords or phone codes, and signing in to other companies' apps.

## The numbers that matter {#numbers}

Three numbers decide the design:

- **{{peak_checks}}** at the busiest moment, one for each click. One database can't answer that many. That's step 7.
- **{{end_promise_s}}** for an ended session to stop working. This decides which copies we may trust, and for how long. That's steps 7 and 11.
- **{{ocean_ms}}** from Europe to America and back. A check may add only {{check_budget_ms}}, except for the slowest click in a hundred. So Europe can't ask America every time. That's step 10.

These are assumptions, and so are the rest:

{{all-numbers}}

## Step 1: Remember Nadia between clicks {#one-row}

Each web request arrives on its own. Nadia signed in a second ago, and her next click looks like a stranger's.

> Think first: Nadia's password was right a second ago. How does the app know that her next click is hers?

Give her browser something to show, in a cookie: a small text that a site hands over, and the browser sends back with every request. What should be in it?

| Option | Verdict |
|---|---|
| Her user number | Breaks: anyone can change the number, and be someone else |
| Nothing, and the server that signed her in remembers her | Breaks: her next click may reach another server, and a restart signs everyone out |
| A long random text, and a row that says whose it is | Our pick |

That random text is a **session token**. It stands for one session, and whoever shows it is taken for its owner.

A small session service gives the tokens out, and keeps one table. When the sign-in service says "this is Nadia", we save a row for the session. It says whose it is, and on what device. Then we give her browser the token.

{{figure: next-click}}

In {{fig:next-click}}, her next click carries the token. The app's server asks us whose it is. We find the row, and answer "Nadia".

The token has two parts. The row's id finds the row. A long random secret proves that she is the one we gave it to.

The row doesn't hold the secret. It holds a hash of it, a scramble that can't be run backwards. We scramble what the browser shows and compare the two. So a copied table lets nobody in.

Signing out marks the row ended, and the next click fails.

The cost is that every click in every app is now a question to us. And one session is a problem already: Nadia walked away from the library computer, and nothing ends that one.

## Step 2: Keep her signed in, but not for ever {#end-dates}

Next week, Nadia's own laptop should still be signed in. The library computer shouldn't be signed in for ever.

> Think first: Her laptop should stay signed in for weeks. When should a session end if nobody ends it?

One fixed end, a day away, makes her sign in every morning. So let the end move. A session ends once nobody has used it for {{idle_days}}, and each visit pushes that date on. This is an **idle timeout**.

But someone who sits down at the library computer every day would keep it alive.

So each row gets a second date, one that never moves. It's set when she signs in, {{hard_days}} ahead. Whichever date comes first ends the session.

{{figure: two-dates}}

In {{fig:two-dates}}, the library computer ends on the moving date if it's left alone, and on the fixed one if a stranger keeps using it. Nadia signs in again on her laptop four times a year or so.

Every check compares both dates with the database's clock. Never the browser's, because anyone can change that.

Pushing the date on is a write, and for weeks a day's precision is plenty. So we do it only when we last pushed it more than a day ago.

The cost is that the session she forgot stays open for weeks, and longer if a stranger uses it. She wants to end it herself, today.

## Step 3: Let her see and remove her sessions {#her-devices}

On Monday, Nadia has her phone, and no way to reach that computer.

> Think first: She wants to end the session in Paris from her phone. What does the page need to show, and what does Remove do?

It needs a page that lists her sessions: the device, the city, and when each was last used.

{{figure: her-list}}

The table is sorted by session id, and this page asks by person. Finding her rows would mean reading everyone's. So we add an **index** on the person: a second, sorted list that points at the rows.

```sql
-- the page on Nadia's phone
SELECT id, device, city, last_used
FROM sessions WHERE person = 'nadia' AND NOT ended;  -- only live ones

-- Remove, tapped at 10:02
UPDATE sessions SET ended = true
WHERE id = 't5' AND person = 'nadia';
```

The last line matters. Without `person = 'nadia'`, anyone who learned an id could sign that person out.

She taps Remove at 10:02. The next click in Paris reads the row, sees that it ended, and shows the sign-in page. So with one table, the last click that works is one we had already answered. An answer can't be taken back, so no design can do better.

The city is a guess from the network address, so the page says "near Paris". And the time is only right to the day.

One at a time is fine for a forgotten computer. But what if somebody knows her password?

## Step 4: Sign out the others when the password changes {#password-change}

Suppose a stranger has learned Nadia's password, and she changes it on her laptop. At that very moment he's signing in. The old password was checked a second ago, and his session isn't saved yet.

> Think first: A stranger is signing in with the old password at the very second she changes it. How do we make sure that session doesn't survive?

If we look up her sessions and end each one, his is saved just after the last, and stays.

Ending her old sessions must not cross with starting one that the old password allowed. Let one row decide. Each person gets a row with the number of the password now in force. For Nadia, that's 4.

A sign-in brings the number it was checked against, so we can tell an old one.

Both sides lock this row before they do anything: while one holds it, the other must wait. And each side does all its work in a **transaction**: several changes that the database saves together, all of them or none.

```sql
-- Nadia's new password, number 5
BEGIN;
UPDATE people SET password_no = 5 WHERE person = 'nadia';   -- locks her row
UPDATE sessions SET ended = true WHERE person = 'nadia' AND id <> 'm8';
COMMIT;

-- the stranger's sign-in, checked against number 4
BEGIN;
-- waits for the lock, then reads 5
SELECT password_no FROM people WHERE person = 'nadia' FOR UPDATE;
-- 4 is old, so save nothing
ROLLBACK;
```

{{figure: crossing}}

There are two orders. If the stranger gets the lock first, his session is saved, and then ended with the others. If Nadia gets it first, as in {{fig:crossing}}, he reads 5, and nothing is saved.

| Option | Verdict |
|---|---|
| Keep the password number in each session, and compare it on every click | Works at a cost: it's right, but every click now reads two rows |
| Lock her row, then change the number and end the others together | Our pick |

Her laptop, m8, stays signed in. It gets a new token in the same transaction, in case its old one was copied. The old one stops at once.

The cost is a new duty for the sign-in service. It must tell us about every change, and keep trying until we answer. Only then does her page say "done".

Every way of ending a session now works. But who else is holding a copy of her token?

## Step 5: Send the long-lived secret almost nowhere {#two-tokens}

One of our apps writes every request it gets to a log file, cookies and all. Nadia's token is in there. Whoever reads that file is Nadia, and stays Nadia for weeks.

> Think first: Her token is sent to every app, on every click, and is good for weeks. What would you change?

One token does two jobs. It proves who she is on every click, and it keeps her signed in for weeks. So split it into a pair, as {{fig:two-jobs}} shows.

{{figure: two-jobs@split}}

The short token goes to every app, with every click. It lasts {{short_min}}.

The long one goes only to the session service. It does one thing: we swap it for a new short token. Its standard name is the **refresh token**. We'll call it the long token.

Now the copy in the log is worth {{short_min}} at most, and can't get another. One token, replaced every half hour, wouldn't do: the copy could ask for the replacement too.

Nadia never sees a swap. The page does it for her, on her first click in the short token's last {{early_min}}. After a week away, the first click of the visit does it.

But it happens only on a click. A page must never swap on a timer, or because it refreshes itself in the background. Otherwise a tab left open in Paris would swap for ever, and step 2's idle timeout would never come.

Each swap also pushes the moving date on, so the daily write from step 2 goes.

The cost is a write at the start of nearly every visit. And an open tab goes quiet after half an hour, until she clicks.

The long token still sits on her laptop for weeks, and it can be copied there.

## Step 6: Notice when two people hold one session {#swap-once}

Suppose a stranger copies the long token off Nadia's laptop. Call it L1. His copy looks exactly like the original, and it's good for weeks.

> Think first: A stranger has copied the long token. The copy is identical. What could still give it away?

We can't tell a copy from the original. But we can notice that there are two.

Make each long token work once. A swap gives back a whole new pair, and the old long token goes on a list of used-up ones. This is **token rotation**.

{{figure: same-token}}

In {{fig:same-token}}, at night the stranger shows L1, gets L2, and starts clicking. In the morning, Nadia's laptop shows L1. It is used up, so two people hold this session.

We don't know which of them is Nadia. So we end the session for both, and only she can sign in again. If her laptop had swapped first, the stranger's L1 would have given him away.

| Option | Verdict |
|---|---|
| Tie the token to her network address | Breaks: her phone's address changes every time it leaves the house |
| Refuse an old long token, and do nothing else | Breaks: here it's Nadia we would refuse, and the stranger carries on |
| Each long token works once, and a used-up one ends the session | Our pick |

But a reply can get lost. Her phone sends L1 in a tunnel, and L2 never arrives. That isn't theft. So the first click with a new pair writes "used" on the row.

Until then, the pair before it still works. A new password gives no such grace: the old pair stops at once.

We keep the hash of each used-up token until the session's fixed date, and only one of those ends a session. Any other wrong secret is refused, and changes nothing. Otherwise anyone who saw a session's id in a log could sign its owner out.

The cost is that it takes both of them to show a token. If Nadia never opens that laptop again, the stranger stays until she removes it, or until the fixed date. And each swap is now two writes.

Every need is met, and right, on one table. Now count the clicks.

## Step 7: Check every click from memory {#fast-check}

At peak, there are {{peak_checks}}. One database answers about {{db_reads}}.

> Think first: Peak is {{peak_checks}}, and one database answers about {{db_reads}}. A removed session must still stop within {{end_promise_s}}. Where do the checks go?

{{figure: check-load}}

A check needs only a few values from one row, so a copy can answer it. Here are four places to keep the copies.

| Option | Verdict |
|---|---|
| In the token itself, with our signature on it (a JWT is one kind). Each app checks it alone | Breaks: the fastest check there is, but nothing we do at 10:02 reaches a token given out at 10:00 |
| On each app server, for a few seconds | Works at a cost: it holds the promise but saves little, since her next click comes {{click_gap_s}} later, often to another server |
| In more copies of the database | Works at a cost: the reads fit, but each copy runs a little behind, and we'd have to know how far |
| In one shared **cache**, split by session id | Our pick |

A cache is a store that keeps its copies in memory, such as Redis. Ours is split over a few machines, and the session id picks the machine. So each session has its copy in exactly one place.

A click reads the cache. If there's no copy, that's a miss: we read the row, and save a copy that lasts a little longer than a short token. A secret that doesn't match the copy counts as a miss too, because a swap may have just changed the row. Only the row can say no.

Remove now changes the row first and then the copy. The very next click sees it, whichever server it reaches.

{{figure: last-click}}

{{fig:last-click}} plays the same minute on three designs. With a signed token, the library computer clicks on until 10:30. A copy on each app server, kept for a minute to be useful, gives 10:03. With one shared copy, the next click fails.

Is it big enough? One cache machine answers about {{cache_reads}}. We run each at half that, so a busy evening still fits. That takes {{cache_machines}}, each with a standby that copies it.

The database keeps the writes. We count a transaction as one write, even when it changes two rows. Most are swaps, at two each: the swap, and then "used".

With the sign-ins and the ends, that's {{home_writes}}, and one database takes about {{db_writes}}. It fits, with less room than we'd like. The last part of this page, Go deeper, splits it.

A check is two short hops inside one region: the app to us, and us to the cache. A slow one takes a few milliseconds, so the {{check_budget_ms}} holds.

The cost is that every click still depends on us. The end dates are now compared with the cache machine's clock, and a second's difference is nothing in weeks. And there are two places that can disagree.

## Step 8: Stop an old copy from coming back {#stay-ended}

At 10:02, a click from Paris finds no copy, so our server reads the row: fine. Before it saves that, Nadia's Remove ends the row and deletes whatever the cache holds. Then the slow server saves what it read. The session is ended in the table, and alive in the cache.

{{figure: late-save}}

> Think first: Remove ended the row and deleted the copy. A moment later the cache says "fine" again. How, and what stops it?

A delete leaves nothing behind, so the cache can't tell that the late copy is old.

So give each row a version, a number that goes up with every change, and store it with the copy. The cache takes a copy only if its version is higher than the one it holds. It compares and saves in one step, so nothing can slip in between.

And don't delete. Write "ended" as the next version, and leave it there. A mark like that, kept where the thing itself was, is a **tombstone**.

{{figure: late-save-again}}

In {{fig:late-save-again}}, the library's row was at version 7. Remove makes it 8, and writes an "ended" copy with that number. The slow server then tries to save 7, and the cache says no.

Swaps follow the same rule, so a slow one can't undo an end either.

| Option | Verdict |
|---|---|
| Delete the copy twice, the second time a moment later | Works at a cost: the second delete is lost if that server stops |
| Write "ended" as a newer version | Our pick |

A tombstone must outlast any late save. Reading a row and saving a copy takes milliseconds, so a server gets one second for both.

When the cache has no copy that matches, it gives its own time with that answer. The save hands that time back, and the cache refuses it if more than a second has passed on its clock.

We keep the tombstone for {{tombstone_min}}, and the cache may not drop one early to make room.

The cost is a little memory, and one strict rule: every write to the cache carries a version.

All this holds only if the tombstone gets written.

## Step 9: Make sure every end arrives {#ended-list}

Our server ends the library computer's row at 10:02, and crashes before it writes to the cache. The table says ended, and the cache says fine. Paris keeps clicking until its short token ends.

> Think first: Our server ends the row, and crashes before it tells the cache. Who finishes the job?

Not that server. Only it knew, and it's gone. Writing to the cache first is no better. A crash in between leaves the row alive. Once the tombstone has gone, the next miss reads that row, and the session is back.

Two stores can't change in one step. So write down what is still owed, in the same place as the change. The transaction that ends the row also adds a line to a second table, the **revocation list**: "t5, version 8, ended". Both are saved, or neither is.

{{figure: crash-between}}

A small worker, the end reader, asks the list for new lines every second, and writes the tombstones. We run two of them, in case one stops. They repeat each other's work, but writing a tombstone twice changes nothing.

Our server still writes its own tombstone right away. The reader catches what a crash left out.

Lines aren't always saved in the order they were numbered. A slow transaction can save line 41 after line 42. A reader that asks only for "lines after 42" would never see it.

So each read goes back over the {{overlap_s}} before the last one. We stop any transaction long before that.

A password change writes a line for each session it ends, and one for the laptop too. That one says "ask the row", so that copies of the laptop's old secret go as well.

The cost is one more table and one more worker. And things pile up, so a nightly job deletes lines after a day and ended sessions after a month. Used-up tokens go with their session.

One region works. But the library is in another.

## Step 10: Check clicks in Europe without crossing an ocean {#second-region}

The library's clicks are served in Europe, and the table is in America. Asking it on every click breaks our limit.

> Think first: Clicks from Paris are served in Europe, and the table is in America, {{ocean_ms}} away there and back. How do we check them within {{check_budget_ms}}?

Europe gets its own session service, cache and end reader. The table stays where it is. America is the **home region**: it holds the rows, and it decides the order of changes.

{{figure: across}}

The first click in {{fig:across}} finds no copy, so it crosses the ocean once. The second stays in Europe, and so do the clicks after it.

Sign-ins, swaps and removals still go home, because one place must decide which came first.

| Option | Verdict |
|---|---|
| Give each session a home where it was made | Works at a cost: quicker swaps in Europe, but her list and a password change now span two homes |
| Copy the whole table to a database in Europe | Works at a cost: it still needs a cache for the clicks, and it runs behind by an amount we must watch too |
| A cache in Europe, filled when asked, and the list to end things | Our pick |

Europe's end reader reads the same list, across the ocean, every second. So Remove at 10:02 reaches Paris a second or so later, well inside {{end_promise_s}}.

A copy in Europe can also be behind on a swap that went through America. So a copy's "no" is never the last word. Before Europe refuses anyone, it asks home. A tombstone is the one exception, since an ended session never comes back.

The cost lands on the first click of a visit. A miss, a sign-in or a swap waits {{ocean_ms}} for home. The reply to a sign-in or a swap brings the new row along, and Europe saves its copy from that. So no click waits twice.

Only about {{swap_share}} of clicks start a swap, so the budget of {{check_budget_ms}} holds for all but the slowest click in a hundred.

The "used" note from step 6 goes home too, but no click waits for it. If it's lost, the next click sends it again.

All this works as long as Europe's reader hears the list. What if it hears nothing?

## Step 11: Know how old the copies are {#how-old}

At 10:01, Europe loses its line to America. At 10:02, Nadia removes the library computer. Europe's reader has no new lines, and that looks just like a quiet minute.

> Think first: Europe's reader has had no new ends for a minute. Did nothing end, or can't it hear?

An empty answer is good news: the list was asked, and nothing had ended. No answer is no news at all. So the reader must write down when it last got an answer.

{{figure: quiet-line}}

Before each read, the reader asks every cache machine for its time. The list answers, and the reader writes any tombstones. Then it saves that time on the same machine: "complete up to 10:00:59". We'll call this the freshness mark.

Every check, in both regions, reads the mark along with the copy. The machine's own clock says how old the mark is, so no two clocks are ever compared.

- Up to {{trust_s}} old: the copy's "yes" is good. That's inside the promise of {{end_promise_s}}.
- Older, in Europe: ask home. That's slower, but right. Its cache was sized in step 7 for every click there is.
- Older, in America: only the table is closer to the truth, and it can't take every click. So a click that pays, or changes the account, reads the row. Those are {{careful_share}} of clicks, about {{careful_checks}}. Reading goes on from the copy.
- Home can't be reached: do what was agreed. A session whose copy in Europe matches goes on reading. Paying says "try again soon", and so does any click with no copy to match.

A copy may be out of date, but never by more than a limit we chose. That's **bounded staleness**.

Now play the minute again. At 10:01:03 the mark is {{trust_s}} old, and Europe stops trusting its copies alone. Home doesn't answer. Each server goes on trying it once a second, so that no click waits for it.

When Nadia taps Remove at 10:02, the library computer can already do nothing but read. Its short token was given out at 10:00, so it reads until 10:30. It gets no other, because a swap needs home. Refusing every check would be safer, but then one cable locks out a continent at once.

So while Europe is cut off, the promise is broken for reading, for up to {{short_min}}. We say so to Nadia.

After each read, a reader notes in the home database when that read began, by the database's clock. Her phone says "removed" only when both regions have finished a read that began after her Remove was saved. A line number wouldn't do, since step 9's late line can be passed before it's there. Until then her phone says "ending, by 10:30 at the latest".

If the line stays down longer, people in Europe can't read either. As their short tokens end, they see "try again soon".

## The final design {#final}

{{figure: map}}

Three flows run through it. The first is nearly every click.

{{figure: flow-click}}

The second starts most visits.

{{figure: flow-swap}}

The third is Nadia's tap at 10:02.

{{figure: flow-remove}}

On a normal day, clicks in Paris stop about a second after her tap. Here's what each part stores. Everything in a cache can be built again. The home database can't.

{{figure: stores}}

## In the interview {#interview}

Spend your time on how an ended session stops everywhere. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: how long signed in, how soon an end must work, which regions |
| 8 | Steps 1 to 3: a row for each session, two end dates, her list |
| 10 | Steps 4 to 6: the password change, two tokens, a copied token |
| 12 | Steps 7 to 9: the cache, late saves, and an end that must arrive |
| 10 | Steps 10 and 11: Europe, and how old a copy may be |

Settle signed tokens early. Many people start with a JWT. Hold it against the promise: how late may an end be?

Expect a push on one of these, all answered under Go deeper.

- A phone loses the reply to a swap. Is it signed out?
- A thief's software is still on her laptop. What now?
- A cache machine dies and its replacement is empty. What reaches the database?
- The home database fails. Who notices?
- The table outgrows one database. How do you split it?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one session, from a library in Paris to a tap in New York.

1. A row for each session, a token that points at it, and two dates that end it.
2. Her own list, with Remove, and a password change that ends the rest in one transaction.
3. A short token for every app, and a long one that only we see and that works once.
4. Too many clicks: copies in one shared cache.
5. An old copy that comes back: versions and tombstones.
6. A crash between two stores: a list saved with the row, and a reader.
7. An ocean: a cache in Europe, which knows how old it is.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A lost reply, and two tabs at once {#lost-reply}

Nadia's phone swaps L1 in a tunnel, and the reply never arrives. It still holds L1.

{{figure: tunnel}}

The row keeps two pairs, the newest and the one before. We compare a long token with those first, and only then with the used-up list. L2 was never used, so L1 still works. The phone gets L3, and L2 is now used up.

L3's reply could be lost too. So a swap made with the pair before replaces only the newest, and L1 stays "the pair before". It works until the phone at last uses a new pair.

If a thief sent that first L1, he now holds L2. The moment he shows it, the session ends for both.

Two tabs in one browser are trickier. Both wake up, and both send L1. The browser keeps one cookie for both, and it could end up with the pair that is already used up. So the tabs share a lock, and only one of them swaps.

The lock can fail. So for a few seconds after a swap, any older long token of that session is told "try again", and nothing ends. By then the browser holds the new pair.

### Where the tokens live on her devices {#on-her-devices}

Both tokens are cookies that scripts can't read, so a bad script on one page can't copy them. They travel only over encrypted connections. The long one is sent only to our own address. On a phone, both sit in the system's protected storage.

Another site can still make her browser send us a request, with her cookies on it. So we mark the cookies as not for other sites. And every sign-in makes a fresh token, so nobody can plant one beforehand.

Step 6 has a limit. A thief whose software is still on her laptop copies every new pair as it arrives, or swaps from there himself. We never see two.

The strongest answer is a key inside the laptop's security chip, which can't be copied off. Each swap must be signed with it. So the thief can't carry the session away.

He can still act from the laptop itself. So for anything sensitive, such as a new password or a payment to someone new, ask for the password again.

### A page that never clicks {#open-connections}

A chat keeps one connection open for hours. It was checked once, when it opened. Then Nadia taps Remove, and messages keep arriving in Paris.

{{figure: open-line}}

So the app checks each open connection again every few seconds, in batches. An app with a lot of idle chats may then ask more often than all the clicks.

If that's too much, our end readers can tell the app about each end instead. Such a message can get lost, though, so the promise is no longer sure. Keep a slow check behind it.

Arriving messages don't count as use. Only what Nadia does herself counts. So a chat left open closes when its short token ends, and opens again when she comes back.

### The cache loses a machine {#cache-lost}

A cache machine dies, and its standby takes over. The standby copies a moment behind, so the last tombstones may be missing.

So it first throws away its freshness mark. Without one, its "yes" isn't trusted alone. The end readers go back over the last {{tombstone_min}} of the list, which for one machine is about {{hour_lines}}. That takes seconds, and then the mark is back.

If the standby is lost as well, a new machine starts empty. It holds no old copies, so its first read of the list sets the mark. The trouble is the database.

{{figure: cold-start}}

An eighth of the devices now miss, all within a few seconds. {{fig:cold-start}} shows that this is more than the database can answer.

So we let through only {{refill_reads}}, and read each session's row once, however many clicks wait for it. The others are told to try again, which the page does by itself. The machine is full again in well under a minute.

### When a signed token is the better choice {#signed-tokens}

A **signed token**, usually a JSON Web Token or JWT, says "this is Nadia, until 10:30", with our signature on it. Any app can check it alone, with no call. If our service stops, every app carries on.

It's the better choice when an end may be minutes late. If tokens last five minutes, so can an ended session. For a news site, that's fine.

It also fits inside. One click may pass through twenty internal services, and each wants to know who it's for. So check once at the front, as we do, and pass on a signed note that's good for a minute.

The signing key must be changed now and then, so apps accept the old key and the new one for a while. And some people add a list of ended tokens that every app checks. That brings back steps 8 to 11, once in each app.

### The home database fails {#home-down}

The home database has a standby. Each write is on both before we answer, so no end is lost when one fails. Changing over takes about {{failover_s}}.

In that time, nobody can sign in, swap or remove. Most people never notice.

{{figure: failover}}

A short token may be swapped in its last {{early_min}}. If the swap fails, the old one still works, and the next click tries again. Only someone just coming back has to wait.

The list can't be read either, so every freshness mark grows old. By step 11's rule, anyone with a matching copy can read, and paying says "try again soon".

The old database must not come back and answer. A reader that asked it would hear "nothing new", and trust that. So it may answer only while it holds a lease, a permit that runs out by itself. The standby waits for that before it takes over.

Losing the whole region is rarer. We keep a copy of the database in Europe, a second or so behind. An engineer decides when to move home there, and first makes sure that the old home can't answer.

The last second of changes is missing. So a cache may hold version 9 of a session whose row says 7. An end would then be written as version 8, and the cache would refuse it.

So each home has a number, and it goes in front of every version. The new home's number is higher, so whatever it writes wins.

Here's what becomes of the changes in that second.

- A swap is lost. That person clicks on until the short token ends, and then signs in again.
- An end must not be lost once her phone has said "removed". So her phone also waits until Europe's database has her line.
- An end still shown as "ending" may have left a tombstone in Europe's cache. We write those we find to the rows before the new home opens. If there's none, the session is still in her list, and she removes it again.
- A new password is sent again by the sign-in service.

### When one database isn't enough {#split-table}

Writes run out first. We have room for {{growth}} today's peak, and no more.

Space comes later. The rows take {{rows_bytes}}, and the used-up tokens more, up to {{used_total}}. One database holds {{db_holds}}.

So split by person. Everything of Nadia's then lives in one database, and every transaction in steps 4 to 9 still works. Splitting by session id would spread her over all of them.

A click has a session id, not a person. So the id starts with the number of its slice, one slice to a database.

Each slice has its own list. So each cache machine keeps a freshness mark for each slice. With only one mark, a single slow database would make every copy look old.

### Signing everyone out at once {#everyone-out}

After a break-in, we may have to end every session. There are {{sessions}}. A row at a time, that takes {{end_all_hours}}.

So don't touch the rows. Put people in groups by user number, and keep one date for each group in the home database. A session that began before its group's date isn't valid.

Every miss and every swap compares the date there. For the other clicks, each end reader reads the dates along with the list, and saves them beside the freshness mark. A cache machine gets no mark until it holds the dates, so an empty one can't let an old session back in.

If we moved every date now, millions would sign in again at once, and our peak is {{sign_ins_peak}}. So move one group's date at a time, over a day. If the danger can't wait, sign-ins form a queue, and the page says so.
