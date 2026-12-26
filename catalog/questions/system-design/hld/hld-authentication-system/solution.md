## The question {#question}

Asha has an account with a company, and signs in to its apps with an email and a password. Victor wants that account, so he opens the same page and types the same email. Design the system that lets her in and keeps him out.

{{figure: question}}

All we can do is ask for proof. But every proof can be copied, guessed or lost.

So here's a problem to keep in mind. One day Asha loses her phone, and with it the best proof she has. Victor says he's Asha, and that he lost his phone too. Which one do we let in? Step 11 answers it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who signs in, and to what? | Customers of one company, to its own apps. All the apps sit under one web domain for now. |
| Does everyone use a second factor? | Yes. An app on the phone that shows a code. Text messages can come later. |
| How long does someone stay signed in? | On a device she trusts, for weeks. On a borrowed one, until the day is over. |
| When someone signs out everywhere, how fast must it take effect? | Within a few minutes in the apps. At once for anything sensitive, such as changing a password. |
| If someone loses her phone, may a support agent let her in? | Not on the agent's word alone. We'd rather she waits than hand her account to a thief. |

A **second factor** is a second kind of proof, asked for after the password.

So the system must sign people in with a password and a code from their phone, and keep them signed in on devices they trust. It must limit guessing, and let someone who lost her phone back in. And a copy of our database must not let anyone sign in.

We say who someone is, and the app decides what they may do. We're leaving out signing in with another company's account, and checking passports or faces.

## The numbers that matter {#numbers}

We hold {{accounts}}. Two rates decide something.

- **{{sign_ins_peak}}** at the busiest hour. This decides how many processor cores we need, once checking a password is slow on purpose. That's step 4.
- **{{session_checks}}** at peak, if every click in every app asks us who is clicking. This decides whether the apps can keep asking. That's step 9.

These rest on assumptions, and so do the limits we choose. The rest are here if you want them.

{{all-numbers}}

## Step 1: Let Asha sign in with a password {#check-password}

Asha has an account. An app must know it's her before it shows her anything.

> Think first: What is the least we need to know that it's Asha at the sign-in page?

One service and one table, with a row for each account. Asha types her email and password on our sign-in page. The sign-in service finds the row with her email, compares the password, and answers yes or no.

{{figure: accounts-table}}

{{fig:accounts-table}} shows two rows. Ben is another customer, and he happens to have chosen the same password as Asha. Keep that in mind for step 3.

The apps never see a password. Only the sign-in service does. If each app checked passwords itself, the weakest app would give Asha's away for all of them.

For now, the table keeps each password as it was typed. That's a mistake, and step 3 fixes it.

First, Asha's very next click is a new request, and nothing in it says who she is.

## Step 2: Remember her on the next click {#session}

Each web request arrives on its own. Asha signed in a second ago, and her next click looks like a stranger's.

> Think first: The password was right. How does the app know it's still Asha on her next click?

Give her browser something to show. A **cookie** is made for this: a small piece of text that a site gives a browser, and the browser sends back with every request. So what should go in it?

| Option | Verdict |
|---|---|
| Her password | Breaks: the browser must keep her password, and every app sees it |
| Her account number | Breaks: Victor changes the number, and is someone else |
| A long random id, and a row that says whose it is | Our pick |

After a good sign-in, the service makes a long random string, a **session id**. It saves a row that says whose the id is and when it ends. Then it sets the id as a cookie.

{{figure: next-click}}

Now each click carries the id. In {{fig:next-click}}, the app asks the sign-in service whose it is, and the service finds the row. The row ends {{session_hours}} after the sign-in, which covers a day on a borrowed laptop. Signing out deletes it.

The id is random because anything Victor can work out, he can send. The cookie travels only over an encrypted connection. And we mark it so that scripts on the page can't read it, in case a bad one slips in.

It has two costs. Whoever holds the cookie is Asha until the row ends. And every click in every app now asks our service. Step 9 comes back to that.

It all works for Asha. Now for Victor.

## Step 3: Make a stolen table unreadable {#salt}

One night, Victor gets a copy of our database. Asha's row says sunshine1, in plain words. So does Ben's.

> Think first: Victor has a copy of the table. What should a row hold, so that he can't read Asha's password?

We could encrypt the passwords. But then a key opens all of them, and it has to sit near the servers that use it.

And we never need to read a password back. We only need to know if the next one typed is the same.

A **hash** does exactly that. It's a fixed scramble that's easy to work out one way, and that nobody can run backwards. We store the hash of the password. At sign-in, we scramble what Asha typed, and compare the two.

That isn't enough yet. The same word always gives the same hash.

{{figure: same-password@hashed}}

Both rows in {{fig:same-password}} read 284fff. Long ago, Victor made a list of common words, each with its hash. He finds 284fff on it, and has two passwords.

So give each row its own short random text, a **salt**. Mix it into the password before hashing, and store it beside the hash.

{{figure: same-password@salted}}

Asha's salt is k7 and Ben's is q2. Their rows now differ, though their passwords don't. Neither hash is on Victor's list, and he can't make a list ahead of time, because he didn't know the salts. Each guess now tests one row, not all {{accounts}}.

We hash session ids too, so a copied table holds no working cookies. Those need no salt. They're long and random, so no two match, and no list holds one.

A salt isn't a secret, though. Victor's copy has the salts in it. He can still take Asha's, add it to a word, hash that, and compare. How fast can he do that?

## Step 4: Make every guess expensive {#slow-hash}

The hash in step 3 was built to be fast. And a graphics card, a chip that does thousands of small sums at once, is built for it. One card tries a list of {{list_size}}, leaked from other sites, against Asha's row in {{fast_guess_time}}.

> Think first: Each guess at a stolen row takes Victor almost nothing. What can we change about the hash?

Use a hash that is slow on purpose, and that needs a lot of memory for each try. That's a **slow hash**. Argon2id is one. The card has thousands of small cores, but not enough memory to feed them all. So it loses most of its lead.

{{figure: guess-race}}

{{fig:guess-race}} shows the same card with the same list. On a slow hash it needs {{slow_guess_time}}, for Asha's account alone. He pays it again for every person.

Rules about symbols don't help much. People write Sunshine1!, and the lists already have that.

A slow hash can't save the worst passwords. The {{common_words}} people choose most still fall in {{common_time}}. So we refuse any new password that is on a leaked list.

That rule covers new passwords only. Asha and Ben chose sunshine1 before it. We see it when they next type it, and ask for a new one then. Until that day, an old common password stays weak.

We pay for slowness too. One sign-in keeps one of our cores busy for {{hash_ms}}. At {{sign_ins_peak}}, that's {{hash_cores}} doing nothing else.

So hashing moves to its own workers, with twice that many cores, for a lost machine and for wrong guesses.

A wrong guess costs us as much as a right one. And Victor doesn't need our table to guess. Our own sign-in page answers anyone, as often as they ask.

## Step 5: Limit guesses at our own page {#limit-guesses}

Victor writes a script. It sends passwords for Asha's email to our sign-in page, all night. Nothing stops it.

> Think first: Victor's script sends guess after guess to our sign-in page. What do we count, so that it stops?

Count the wrong tries, and refuse once there are too many. But count by what? {{fig:two-counts}} shows three ways he can guess.

{{figure: two-counts}}

He can send many words for Asha's email. A count for each email typed stops that at {{account_tries}} an hour.

Or he can try sunshine1 on a thousand people from one computer. The email counts see one try each, and miss it. A count for each network address stops that at {{address_tries}} an hour. This limit is higher because a whole office can share one address.

A limit like these is called a **rate limit**. The counts sit in a small store that keeps them in memory, such as Redis, and each is forgotten after an hour.

The order matters. The service adds one to both counts before it starts the slow hash, and takes it back if the password was right. Adding and checking are one step in the store.

So a thousand tries at the same moment can't all slip under the limit. And a refused try never reaches the hash workers.

| Option | Verdict |
|---|---|
| Lock the account until she calls support | Works at a cost: Victor can lock out anyone, and each stays out until support takes a call |
| Count by address only | Breaks: he rents a thousand addresses, and guesses at Asha from each |
| Count by email and by address, for an hour | Our pick |

Our pick has a cost of its own. Victor can use up Asha's tries on purpose, and do it again every hour. While he does, she sees "too many tries, wait an hour". That shuts her out just as a lock would.

What we gain is that it ends by itself when he stops. Step 8 gives her own laptop a count that he can't reach. On a new device, she has to wait, and Go deeper has a way round that.

An hourly limit doesn't save a weak password either. {{page_guesses_day}} a day still get through, so the {{common_words}} people choose most take {{page_common_days}}. Step 6 has to stop him even then.

The last way in {{fig:two-counts}} is one guess each at a thousand accounts, from a thousand addresses. Each account sees one try, so neither count stops it. And some of those guesses will be right.

## Step 6: Ask for something only she has {#second-factor}

Asha used the same password at a shop, and the shop is broken into. Victor types it on our page. It's right the first time, so there's nothing to count.

> Think first: Victor has the right password. What can we ask for that a leak at a shop doesn't give him?

A secret question wouldn't help: her friends know the answer. So ask for something she has, her phone.

The phone and our server share a secret. Each of them mixes that secret with the current half minute, and gets six digits. Half a minute is long enough to type them, and soon they're useless to anyone else.

{{figure: code-maker}}

In {{fig:code-maker}}, both sides know the secret and both have a clock. So at 10:00:00 both get 381 190, and half a minute later both get 601 124. Asha reads the digits off her phone and types them. Nothing is sent to the phone, so it works with no signal.

This is a **time-based one-time password**, or TOTP.

A phone's clock can be a little off, and typing takes a moment. So the server also accepts the code of the half minute before, and of the one after.

{{figure: code-windows}}

So at 10:00:10, all three codes in {{fig:code-windows}} are good. Only after a match does the server create the session.

And a code works once. The server notes the last half minute used, and refuses it and any before it.

Whoever types a wrong code has already typed the right password. So after {{code_tries}} in a month, we ask for a new password before we take any more codes.

Here too, we count the try first, in one write that refuses once the count is full. Only then do we compare the code, and a right one takes its try back. Otherwise, a thousand guesses at the same moment could all slip under the limit.

| Option | Verdict |
|---|---|
| Send a code by text message | Works at a cost: far better than nothing, but a thief can talk a phone company into moving her number to his card |
| Ask her phone to approve with a tap | Works at a cost: easy, but someone sent twenty requests at night taps yes to make them stop |
| A code worked out from a shared secret and the time | Our pick |

It's one more thing to type, and one more thing to lose. A fake page can also pass a live code on to ours within seconds. Go deeper has the stronger key that stops it.

All of this leans on the shared secret. How did it get onto her phone?

## Step 7: Put the secret on her phone {#enrol}

The code only works if the phone and the server hold the same secret, and nobody else has seen it.

> Think first: How does the secret reach her phone, and how do we keep our own copy?

Suppose we showed the secret to anyone who signs in with a password. On an account with no phone yet, Victor would use the leaked password, and set up his own.

So we ask for a second proof first: her mailbox. {{fig:enrol-flow}} shows the whole exchange.

{{figure: enrol-flow}}

The secret crosses once, from our page to her camera. It isn't in use until she types a code back. Without that check, a failed scan would lock her out from the next sign-in on.

We can't hash our copy, because we need the secret back to work out each code. And we can't store it as it is, or one copied backup would make everyone's codes.

So we encrypt it: we lock it with a key, and only that key opens it. A separate **key service** holds the key. It opens one secret at a time for the sign-in service, and never hands the key out. A copy of the database alone gives Victor no codes.

Accounts from before we had a second factor go the same way. At the next sign-in, the password isn't enough: we send the link, and she sets up a phone before she gets in.

Two risks stay. A server that's broken into while it runs can still ask for secrets. And until an old account has a phone, a thief with its mailbox can set up his own first. The mailbox gets him the password too, with a forgotten-password link. The notice at the end is how the owner finds out.

Asha is safe now, and annoyed. She types a code at every sign-in, even on the laptop she uses every day.

## Step 8: Remember a laptop she trusts {#trusted-device}

Asha uses the same laptop each day. She wants to stay signed in there, and not to reach for her phone each time she isn't.

> Think first: Asha wants no code on her own laptop. How do we know it's the same laptop next week?

Its network address won't tell us. Everyone in a café shares one, and hers changes. Its browser and screen size won't either, because Victor can copy those values.

So we mark it ourselves. After a good code, Asha can tick "trust this laptop". The service gives that browser a second long random id, a **device token**. It saves a row: whose the token is, the laptop's name, and when it ends.

The row holds only a hash of the token, as with session ids. And the browser sends it only to the sign-in service, never to an app.

A trusted laptop then has two clocks:

- Its session ends once it goes unused for {{idle_days}}. She signs in again with the password alone.
- Its row ends {{trust_days}} after she ticked the box, however much she uses it. Any session on it ends too, and we ask for a code again.

{{figure: what-we-ask}}

The second clock is what stops a copied cookie from working for ever. A thief who used it every day would keep the first one going. The service notes when a session was last used at most once an hour, so this isn't a write on every click.

The laptop also gets its own count of wrong tries. When Victor uses up the count for Asha's email, she can still sign in from here.

The cost is that the laptop now stands in for the code. A thief with the laptop and the password gets in. Asha can see her devices and remove one, which deletes its row and its sessions.

That leaves step 2's problem. Every click still asks us whose session it is, {{session_checks}} at peak.

## Step 9: Check every click without asking us {#short-token}

One database answers about {{db_reads}}. We need {{session_checks}}, just to learn who is clicking.

> Think first: Every click in every app asks us who this is. How can an app know without asking?

There's a simple fix. Step 5 brought an in-memory store, and session rows would fit in one too. A few machines of it would answer every click, and a sign-out would take effect at once.

But every click in every app would still wait for us, and every app would stop when we stop.

The other way is to let the apps check for themselves. The sign-in service gives the browser a small note: "this is Asha, until 10:05". It signs the note, using a pair of keys. The private key makes signatures, and only we hold it.

The public key can only check them, so every app may have it. The signed note is an **access token**.

| Option | Verdict |
|---|---|
| Keep the session rows in the in-memory store | Works at a cost: the reads fit and a sign-out is instant, but every click still calls us, and stops when we stop |
| Only signed notes, good for weeks, with no session row | Breaks: nothing can take one back when a laptop is stolen |
| A signed note for minutes, and a session row for weeks | Our pick |

A token lasts {{token_life}}. A minute before it ends, the page asks us for the next one. Only then do we read the session row. {{fig:check-rates}} shows what's left for the database: {{renewals}}.

{{figure: check-rates}}

The session id now goes only to the sign-in service, so the apps never see it. The token travels as a cookie that every app receives.

That has a cost. If one app is broken into, whoever is inside can use a token on all the others until it ends. If that's too much, give each app a token of its own, with the app's name in it. Each app then refuses the others' tokens, and we sign more of them.

When Asha comes back the next morning, her token has long ended. The app sends her browser to us, and we send it back with a new token. She sees no form.

What we bought is independence from us. An outage of ours under a minute stops nobody who is already clicking. What we paid is a late sign-out.

{{figure: token-life}}

In {{fig:token-life}}, Asha signs out everywhere at 10:02. Her session rows go at once, so no new token is made. But the one handed out at 10:00 works until 10:05. The scope said "within a few minutes", so that's allowed.

Anything sensitive can't wait that long. A new password or a new phone goes straight to the sign-in service, which reads the row and asks for a fresh code.

The front door now holds. Then Asha drops her phone in a lake.

## Step 10: Let her in without her phone {#recovery-codes}

Asha gets a new phone. It has no secret on it, so she can't give a code.

> Think first: Her phone is gone, and she still knows her password. What could she have that proves it's her?

Most quick answers open a weaker door.

| Option | Verdict |
|---|---|
| Email her a link that switches the second factor off | Breaks: a link to reset the password goes to the same mailbox, so the mailbox alone would open everything |
| Let a support agent decide on a call | Breaks: Victor calls too, and he sounds just as upset |
| One-use codes, handed out while she still has the phone | Our pick |

So we prepare before it happens. When she sets up the phone, the page also shows ten **recovery codes** to print or save. Each is long and random, works once, and takes the place of a phone code.

{{figure: recovery-sheet}}

We keep only a hash of each, as {{fig:recovery-sheet}} shows. A fast hash is enough here. No list holds a code like these, and there are too many to try. Wrong ones count toward the same {{code_tries}} a month as phone codes.

With her password and one recovery code, Asha goes straight to setting up the new phone. Once she types a right code from it, its secret takes the place of the old one. She gets ten fresh recovery codes. And every other session and every trusted device ends, because the old phone may be in someone's hands, and not in a lake.

But she has to keep the sheet somewhere safe. One day she can't find it, and Victor says he can't find his.

## Step 11: Let time tell the owner from the thief {#slow-recovery}

Two people write to us: "I'm Asha, and I lost my phone and my codes." One of them is Victor. He has her password, and it opened her mailbox too.

> Think first: Two people say they are Asha, and have lost everything but the password and the mailbox. How can we tell which one is lying?

Nothing they can show us tells them apart. Questions don't help: Victor has had months to look up the answers, and Asha forgets hers. A senior agent hears the same stories. Turning both away would cost honest owners their accounts.

One difference is left. If it's Victor asking, the real Asha still has her phone. So we make the last way in slow and loud, and give her time to speak up.

1. It takes the password, and a one-use link sent to her email.
2. Then nothing happens for {{recovery_wait}}. At the start, and each day after, we write to her email. We also show a notice on every device she's signed in on. If a day's notice can't go out, the end moves back a day.
3. A phone code or a signed-in device can cancel it. We then ask for a new password, and tell her to change the one on her mailbox.
4. If nobody cancels, we email a fresh link. With it and the password, she sets up a new phone. That ends every other session, as before.

Cancelling and setting up the phone both change one row, and only if the wait is still open. So whichever comes first wins, and the other is refused.

{{figure: the-wait}}

{{fig:the-wait}} shows both stories. On Monday, Victor asks. A notice shows on Asha's laptop that evening, and she cancels.

Another month, Asha asks. Nobody cancels, and {{recovery_wait}} later she's in.

Support can start this for her, but can't cancel it or cut it short. So there's nothing to gain from fooling an agent.

A thief with her stolen laptop, still signed in, could cancel Asha's wait again and again. So a signed-in device can cancel only once. After that it takes a phone code. If Victor is the one asking, the real Asha still has her phone and can give one. A thief with her phone, unlocked, can still block her, but he lets nobody in.

It costs the real Asha {{recovery_wait}}. A laptop that's still signed in goes on working in the meantime.

It also has a hole. The password is no hurdle to someone who holds her mailbox: he asks for a forgotten-password link, and picks a new one. So the mailbox alone starts the wait.

Suppose Asha isn't signed in anywhere. Victor deletes our emails before she sees them, and after {{recovery_wait}} he gets in. A longer wait makes that rarer, and makes every honest owner wait longer.

## The final design {#final}

{{figure: map}}

Three flows run through it. The first is Asha on a new laptop.

{{figure: flow-sign-in}}

The second is what happens about a thousand times more often: a click in an app, and now and then a renewal.

{{figure: flow-click}}

The third is the way back in with a recovery code.

{{figure: flow-recover}}

Here's what each part stores.

{{figure: stores}}

And here's what Victor may hold.

{{figure: what-stops-him}}

The first three rows of {{fig:what-stops-him}} are answered. The next two are risks we accept, and can shrink but not remove. The last one has a fix, under Go deeper.

## In the interview {#interview}

Here's one way to use 45 minutes. Spend them where a thief would.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who signs in, how long, how fast a sign-out must work, what support may do |
| 6 | Steps 1 and 2: a password check and a session |
| 12 | Steps 3 to 5: the stolen table, slow hashing, limits on guessing |
| 12 | Steps 6 to 8: the phone code, setting it up, trusted devices |
| 10 | Steps 9 to 11: checking every click, and the two ways back in |

Name the thief's next move before you add each part.

Expect a push on one of these, all answered under Go deeper.

- A fake page passes the code on. What stops it?
- Can someone guess a six-digit code?
- Software on her laptop copies the cookie. What then?
- Thousands of addresses send wrong passwords. Who gets served?
- The sign-in service is down. What do people see?

What each level should show:

{{levels}}

## Recap {#recap}

We handed the thief one more thing at a time.

1. A copy of the table: a salt for each row, and a slow hash.
2. A script at our page: a count per email, and one per address.
3. The right password: a code from her phone, set up with proof from her mailbox.
4. A copied cookie: sessions that end, and a sign-out that reaches every app in minutes.
5. A story about a lost phone: codes handed out ahead of time, then a slow and loud wait.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### A fake page that passes the code on {#phishing}

Victor builds a page that looks like ours, and sends Asha a link to it. She types her password and a live code. His page types both into ours within seconds, and he gets the session.

{{figure: relay}}

A shorter code life doesn't help, because he's faster than any limit she could live with. Asha can't tell the two pages apart. So let the browser do it.

A **passkey** is a pair of keys, made for one site's address. The private half stays on her device, or in her password manager. We keep the public half.

To sign in, we send a random challenge, and her device signs it along with the address of the page that asked.

On Victor's page, as {{fig:relay}} shows, the browser has no key for that address. There's nothing to pass on.

Offer it first. But a phone code stays as the fallback for people without one, and Victor's page can always say "type your code instead". So once someone has two passkeys, let her turn the phone code off.

### A code that is watched, or guessed {#code-checks}

Someone reads the six digits over Asha's shoulder, and types them at the same moment she does. If the service checks first and marks the code used after, both can win. So checking and marking are one write. The same write takes back the try we counted first.

```sql
-- :half_minute is the one whose code matched
UPDATE accounts
SET last_half_minute = :half_minute, wrong_codes = wrong_codes - 1
WHERE id = :asha AND last_half_minute < :half_minute;
-- one row changed: go on. None changed: refuse
```

What about guessing? Three codes are open at any moment, out of {{code_space}}. So one try has three chances in a million.

An hourly limit sounds safe, but the tries add up. At {{account_tries}} an hour, all day and every day, a guesser gets a right one within a year with a chance of {{code_chance_year}}.

{{figure: code-odds}}

That's why step 6 counts by the month, and asks for a new password when the count is full. The chance over a year is then {{code_chance}}.

A new password starts the count again. Someone who holds her mailbox could keep resetting it to buy more tries. So allow {{reset_limit}} a month, and after that only step 11's wait. If he uses them all, his chance over a year is {{code_chance_resets}}, the short bar in {{fig:code-odds}}.

That holds only if no try goes uncounted, so counting comes first, in a write of its own. Wrong recovery codes take the same path.

```sql
UPDATE accounts SET wrong_codes = wrong_codes + 1
WHERE id = :asha AND wrong_codes < :limit;
-- one row changed: compare the code. None changed: refuse
```

We also write to Asha after a few wrong codes, since each one means somebody typed her password.

### What a copied database gives away {#copied-database}

Each secret is kept in the weakest way that's still safe, and {{fig:how-kept}} lists them.

{{figure: how-kept}}

The weak spot is still an old, common password. A **pepper** helps there: one secret key, mixed into every password hash, and kept in the key service. With a copy of the database alone, Victor can't test a single guess.

It costs a call to the key service at each sign-in. If that service is down, nobody can use a password, even on a trusted laptop. And it can't be changed easily, because we'd need every password again.

Cards get faster, so the hash must get slower. Each row says which hash and which cost it was made with. When Asha next signs in, we check her password the old way, then store it the new way. Accounts that never sign in keep the old hash, so hash that old hash again with the new one.

### A stolen cookie {#stolen-session}

Software on Asha's laptop copies her session id. Victor puts it in his own browser, and he's Asha, with no password and no code.

We can notice. Give her browser a new session id once an hour, as part of a renewal, and mark the old one as replaced. Then two browsers can't both keep up.

{{figure: copied-cookie}}

In {{fig:copied-cookie}}, Victor's copy comes back after it was replaced. If he renewed first, then Asha's own browser brings the old one. Either way, we end the session, and she signs in again.

Two tabs can also renew at the same moment, and one of them holds an id that's a second old. So an old id is still taken for ten seconds after it's replaced.

This limits a theft to about an hour of Asha being active. If she's away, nobody brings the old id, and he goes on. So ask for a fresh code before a new password, a new phone or a new email address.

The stronger fix ties the session to a key inside a chip in the laptop, one that never gives its keys out. The browser signs each renewal with it, so a copied cookie is useless elsewhere. Use it where the browser can.

### A forgotten password {#forgot-password}

Send a one-use link to her email, good for fifteen minutes. It replaces the password and nothing else, so we still ask for a code from her phone. Once she gives one, every other session and every trusted device ends, because someone else may have known the old password.

Until that code, her other devices stay signed in, and show a notice. With only her mailbox, Victor can change the password, but he can't sign Asha out.

Give the same answer whether or not the email has an account: "If there's an account, we've sent a link." Otherwise, Victor learns who our customers are. The sign-in page could leak it by its speed, since an unknown email has no hash to check. So hash the typed password anyway, and take just as long.

Now suppose she has lost both, the password and the phone. The link gives her a new password. A recovery code covers the phone.

With no codes either, step 11's wait starts. A thief with her mailbox can go the same way, so the wait and its notices are all that stop him.

### A flood of guesses {#guess-flood}

Victor rents thousands of addresses, and sends wrong passwords for thousands of accounts. No single count fills up. But our {{hash_fleet}} do {{hash_rate}}, and the honest peak already takes half. The rest is soon gone, and real people wait.

- Keep the queue in front of the hash workers short. A try that has waited two seconds is refused with "we're busy, try again".
- Serve trusted devices first. A flood has none.
- Give everyone else a puzzle that's cheap for a person and slow for a script, while the flood lasts.
- Watch the share of sign-ins that fail. It jumps long before the workers fill.

Then there's the owner he keeps out on purpose, from step 5. When the count for her email is full, the page offers to send her a link. Opening it gives that one browser its own count. It doesn't sign her in, so the password and the code are still asked for.

If the store of counts is down, each sign-in server keeps its own counts, with a small part of the limit each. If the store restarts empty, Victor gets one extra round of tries.

### When a part is down {#parts-down}

The sign-in service or its database stops. Nobody can sign in. But a person who is already clicking has a token, and the page renews it a minute early.

{{figure: failover}}

In {{fig:failover}}, a renewal falls due while the database is failing. A standby, a second copy kept ready, takes over in {{failover_s}}. The page tries again, and the old token covers the gap.

After a longer outage, people are sent to the sign-in page as their tokens end. The page says so, and keeps what they typed.

The standby must have every write before we answer. If it ran a second behind, a failover could bring back a session that Asha had just ended, or a code she had just used. That adds a little time to each write.

After a long outage, everyone comes back at once. That's {{active_peak}} with no token. So each page waits a random moment of up to a minute, which makes it {{renewal_rush}}. One database can answer that.

If the key service is down, we can't check phone codes. People on trusted laptops sign in with a password, and everyone else waits. With a pepper, they wait too. So run it in two places.

If the notice job or the email sender is down, step 11 is in danger: a wait could end with nobody warned. So the job saves each notice on the wait's row once the email is handed over. The wait can't end until every one is saved, and we're alerted when a day is missed. The notice on her devices doesn't need the job. A device reads the open wait whenever it renews.

The key that signs tokens has to change now and then. Give the apps the new public key first. Then start signing with the new private key. Keep the old public key for another {{token_life}}, until the last old token has ended.

### Apps on other web domains {#other-domains}

The company buys another one, whose app has its own domain. A browser never sends one domain's cookies to another, so our cookies don't reach it.

{{figure: one-use-code}}

So the app sends her browser to us, as in {{fig:one-use-code}}. Our own cookie arrives there, so she's already signed in. We send her back with a one-use code that lasts under a minute. The app's server swaps the code for a token, and proves which app it is with a secret of its own.

The app also checks that it started this sign-in itself, so nobody can slip Victor's code into Asha's browser.

The token itself never goes in the address. Addresses end up in the browser's history and in server logs. A used code there is worth nothing.

This is the standard flow called OpenID Connect, so use a library for it. Signing out everywhere works as before. The app renews with us every few minutes, and after a sign-out we refuse.
