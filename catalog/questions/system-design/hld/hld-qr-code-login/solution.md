## The question {#question}

Asha wants to read her notes on a laptop in a cafe. The notes site, Fern, is already signed in on her phone. The laptop shows a square code. She scans it with the phone, taps a button, and the laptop opens her notes.

She never types a password. Design that.

{{figure: question}}

The code is on a screen, and a cafe is full of cameras. One belongs to Ravi, who sits behind Asha with a phone and a laptop of his own.

Keep one problem in mind. At 9:00:05, Ravi takes a photo of Asha's code. What does he now have? Later he gets her to scan *his* code, and that's harder to stop.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Is the person already signed in on the phone? | Yes, in our app. How the phone first signed in is not part of this. |
| How long does a code live? | It can be scanned for one minute. After that the page shows a fresh one. |
| How soon should the laptop react after the tap on the phone? | Within about a second. |
| Can people see the laptop's screen? | Assume they can, and that someone may photograph it. |
| How many people sign in this way? | About {{signins_day}} a day, with a busy hour at five times the average. |

So the design has to do three things:

- Show a fresh code on the laptop, and sign that laptop in when the owner approves on their phone.
- Let a code be scanned once, within a minute of being shown. Only the browser that asked for it gets signed in, and it has a deadline too.
- Say what happens when the wrong person scans a code, or the right person scans the wrong one.

We're not building the sign-in on the phone itself, the way back in after losing it, or paying by QR code.

## The numbers that matter {#numbers}

Most of this question is about who may do what. Only two numbers decide anything.

The first is {{code_life}}: how long a code can be scanned. It limits what a copied code is worth, and how long each page waits.

The second is how many pages wait at once. We assume four codes for each sign-in, because some people are slow and some leave. In the busy hour that makes {{codes_rate}}.

Each one waits for up to a minute, so {{open_codes}} wait at once. Step 7 uses that to decide how a laptop should wait.

{{all-numbers}}

## Step 1: Sign the laptop in with a scan {#one-code}

Asha's laptop has to be signed in as Asha, and she types nothing. The laptop doesn't know who she is. Her phone does.

> Think first: The laptop has no idea who Asha is, and her phone does. The two can't talk directly. How do we link them?

Both of them can reach our server. So we give them something to share: a code.

The laptop asks the server for one. The server makes up a random code and saves a row for it. The page draws the code as a QR code, which is a link in a form that a camera can read. Her phone scans it, and the link opens the Fern app.

A real code is a long random string. We'll write it as a word: Asha's laptop shows the code *kite*.

{{figure: first-sign-in}}

The laptop never says who is using it, because it doesn't know. The phone says it. Its request carries Asha's own sign-in, so the server can trust the name it writes on kite's row.

The laptop has been asking about kite every second. Once Asha's name is there, the server starts a **session**: a record that this browser is signed in as this person. The browser keeps the session's id in a cookie, a small value it sends back with every request.

Could the phone pass its own session to the laptop instead? It has no line to the laptop. And if both used one session, we couldn't end the laptop's without ending the phone's.

This is a whole working sign-in, with two weak spots. The laptop asks once a second, and nearly every answer is "not yet". Step 7 comes back to that. The bigger one is that whoever knows kite can ask about kite, and kite is on a screen in a cafe.

## Step 2: Give the sign-in only to the browser that asked {#bind-browser}

At 9:00:05 Ravi photographs kite. His laptop starts asking the server about kite too. Asha approves on her phone, Ravi's laptop happens to ask first, and he is in her account.

> Think first: Ravi has a photo of the code. How does the server tell his laptop from the one that asked for it?

Kite is doing two jobs. It names the sign-in, which needs a value everyone can see. And it collects the sign-in, which needs a value nobody else can see. So use two values.

{{figure: two-values}}

When the browser asks for a code, the server sends back kite, and also sets a secret in a cookie. We'll write that secret as *plum*. The page draws kite. It never draws plum, and scripts on the page can't read it.

To collect the sign-in, a browser must send plum. Asha's browser sends it without her noticing, since browsers send cookies by themselves. Ravi's photo shows only kite, so his laptop is refused.

The server stores only a hash of plum: a fixed scramble that can't be run backwards. Someone who reads our table finds nothing they can send.

```json
{
  "code": "kite",
  "state": "waiting",
  "secret_hash": "the hash of plum",
  "who": null
}
```

Tying a sign-in to one browser like this is called **session binding**.

| Option | Verdict |
|---|---|
| Tie the code to the laptop's network address, the number it has on the internet | Breaks: everyone on the cafe's wifi shares one address, Ravi too |
| Give the browser a secret that never appears on the screen | Our pick |

It costs one more cookie. If the browser loses it before the approval, that code is useless, and the page asks for a new one.

A photo of kite can't collect the sign-in any more. But the photo can still be scanned, and nothing ever ends it.

## Step 3: Let each code die after a minute {#one-minute}

Asha opens the page and goes to order coffee. Kite sits on the screen the whole time. Anyone who walks past can scan it, and so can anyone who gets a photo of it later.

> Think first: Asha walks away and the code stays on the screen. Who should decide that it's too old, and how?

The server should, because the server is the one that accepts a scan. When it makes kite at 9:00:00, it writes the time kite ends on the row: 9:01:00. A scan after that is refused.

{{figure: code-minute@ends}}

Only the server's clock counts. The page's countdown is just a help to Asha. When the {{code_life}} is up, the page asks for a fresh code. After {{max_codes}} it stops, and shows a button, so a forgotten page doesn't ask all night.

| Option | Verdict |
|---|---|
| Let the page hide the code after a minute | Breaks: a photo of it still scans, because the server never heard that it ended |
| Print the end time in the code, and let the phone check it | Breaks: a phone's clock can be wrong, and a changed app can skip the check |
| Keep the end time on the row, and check it on every scan | Our pick |

Dead rows pile up, though: {{dead_rows}}, each of no use after a few minutes. A cleanup job in the database would handle that. We make a trade instead, and move the codes to an in-memory store, such as Redis, which keeps its rows in memory and not on disk.

There, a row can have a **time to live**: when its time is up, the store drops it by itself.

What we give up is safety in a crash. A store in memory can lose its last moments, and then a few people scan again. Sessions stay in the database, because losing those would sign people out.

A minute is short, but it's still plenty of time for two phones to scan the same code.

## Step 4: Let only the first phone have it {#first-phone}

Asha and Ravi scan kite in the same second. Each request reads the row and sees "waiting". Each then writes its own name, and Ravi's lands last. Asha's phone says "done", and her laptop signs in as Ravi.

> Think first: Two phones scan the same code in the same second. What makes sure only one of them counts?

The trouble is the gap between reading the row and writing it. Both phones got into that gap. So close it: let the store check and change the row in one step.

```text
if kite is waiting, and it is before 9:01:00
    kite is now approved, by Asha
    answer: yes
otherwise
    change nothing
    answer: no
```

The store runs that whole block before it looks at any other request for kite. This is a **compare-and-set**: check a value and change it in one step, so nobody gets in between.

{{figure: two-scans}}

Here the store takes Asha's request first, and kite becomes hers. Then it takes Ravi's. Kite isn't waiting any more, so nothing changes, and his phone is told the code is taken.

That gives kite a life with a direction. Its state only moves forward, and each move is one such step.

{{figure: code-states@first-phone}}

Collecting the sign-in is a move too. Approved becomes used once, so one code gives one sign-in.

| Option | Verdict |
|---|---|
| Read the state, then write the new one | Breaks: both phones read "waiting" before either writes |
| Delete the row on the first scan | Breaks: the laptop still has to find out who approved |
| Check and change in one step inside the store | Our pick |

The cost is that all of a code's moves must happen on one machine of the store. That's easy here, because no move ever touches two codes. We can spread the codes over several machines, and each code's row still lives on one.

A lost reply also needs care, because a second try finds the state already changed. Go deeper covers that.

Exactly one phone wins now. Nothing says yet that it's the right phone, or that its owner meant it.

## Step 5: Ask Asha before signing anything in {#ask-first}

Now Ravi changes his plan. He opens Fern's sign-in page on his own laptop, and it shows a code. We'll call that one *moth*. He turns the laptop to face the cafe, and puts a card over the top of the screen: "Free wifi, scan here".

Asha scans moth. So far, a scan is an approval. So Ravi's laptop is signed in as Asha.

> Think first: Asha scans a code under a card that says "Free wifi", and it's the sign-in code on Ravi's laptop. What should her phone do?

Every rule we have says moth is fine. It's real and fresh, because our server made it for Ravi's page a moment ago. And the browser that asked for it holds its secret. That browser is Ravi's, so tying the code to it only helps him.

Tricking someone into scanning a code that signs a stranger in as them has a name: **QR phishing**. The fix is that a scan should start a question, not answer it.

{{figure: poster}}

The scan claims the code for Asha, and moves it to a new state, scanned. Her phone then says what is asking to be let in, and where it is. We get the browser from the laptop's own request. The city comes from the laptop's network address: there are lists that say roughly where each address is used.

Only Approve moves the code on, and only for the person who scanned it. "Not me" cancels it. Asha wanted wifi, and her phone is asking about a laptop. That's her chance to stop.

{{figure: code-states@ask-first}}

There are now two waits, so there are two deadlines. A code can be scanned for one minute, and one scan uses it up. The sign-in then gets {{claim_life}} of its own, for Approve and for everything after it. The scan moves the row's end time to match, in the same step.

{{figure: code-minute@second-clock}}

Asha scanned kite at 9:00:12, so that sign-in must be finished by 9:02:12. That's more than a minute after kite was shown, and it's fine, because nobody else can scan it by then.

The cost is one more tap for every sign-in. And the city is a guess, so it can be wrong for an honest laptop.

The phone's side now asks first. The laptop still accepts whoever approves.

## Step 6: Show the laptop who scanned {#show-who}

Back to kite, on Asha's laptop. Ravi scans it before she does, and approves with his own account. Her laptop opens Ravi's Fern, and she starts typing without noticing. Her new notes land in his account, and he reads them on his phone.

> Think first: Ravi scans the code on Asha's laptop and approves with his own account. What goes wrong for Asha, and who can notice it?

We can't refuse his phone. Until someone approves, the server has no idea that the laptop is Asha's. But Asha knows. So show the laptop the name before anything opens.

{{figure: wrong-name}}

As soon as a phone scans kite, the page swaps the code for the name of whoever scanned it. If it says Ravi, Asha presses "New code". That cancels kite, and Ravi's approval is refused.

If it says Asha, she approves on her phone. The page then shows one button, "Continue as Asha". The click sends plum, and also the account the page was showing, so she can't agree to one name and get another. The store checks both in the same step that moves kite to used, and refuses if either is wrong.

{{figure: code-states@show-who}}

So an account opens on a laptop only when two people say yes: the one holding the phone, and the one at the laptop.

| Option | Verdict |
|---|---|
| Sign in at once, and show the name at the top of the page | Works at a cost: no extra click, but Asha may type a note before she looks up |
| Show the name, and wait for a click on the laptop | Our pick |

The cost is that click. And whoever sits at the laptop sees the name of the person who scanned. We show the username beside it, because Ravi can change his display name to Asha. He can't take her username.

Both sides are covered now. But the page is still asking every second.

## Step 7: Tell the laptop, so it stops asking {#push}

In the busy hour, {{open_codes}} wait at once. Each one asks "any news?" every second, and nearly every answer is "not yet".

> Think first: {{open_codes}} wait, and each asks "any news?" every second, and the answer is nearly always no. What else could they do?

{{fig:wait-load}} compares that with one machine of the code store, which answers about {{store_rate}}.

{{figure: wait-load}}

This doesn't break anything. The pages ask for {{poll_rate}}, and codes spread easily over two or three machines. So asking is a fair answer for a first version. But that's a lot of work to say "not yet", and we were asked for a laptop that doesn't ask over and over.

So turn it round. The page opens one request, and the server keeps it open. When kite is scanned or approved, the server writes a line down it. Browsers have this built in, under the name **server-sent events**, and they open a dropped request again by themselves.

{{figure: one-wait}}

Here is the news that reaches Asha's laptop:

```text
event: scanned
data: {"name": "Asha K.", "username": "asha.k"}

event: approved
data: {}
```

The browser sends plum when it opens this request, so Ravi can't listen in with kite alone.

The session isn't in those lines. The page's own scripts read everything sent that way, so one bad script would be enough to steal it. The click from step 6 collects it instead. That's an ordinary request, and its answer can set a cookie that scripts can't read.

| Option | Verdict |
|---|---|
| Keep asking every second, over more store machines | Works at a cost: simple and quick, but our servers and the store spend their day saying "not yet" |
| Ask every five seconds | Works at a cost: a fifth of the questions, but the laptop can sit still for five seconds after the tap |
| Hold each question open until there is news (long polling) | Works at a cost: quick, and a good fallback, but the page asks again after every piece of news and every timeout |
| Open a two-way connection (WebSocket) | Works at a cost: quick, but the laptop has nothing to say, and no reconnecting is built in |
| Keep one request open, and write news down it | Our pick |

We buy quiet and speed. The store no longer answers all those empty questions, and the news arrives within about a second.

We pay with a connection for every waiting page. An idle one takes only a little memory. At {{streams_per_server}} for one server, we need {{push_servers}}, one of them a spare.

With several servers, a new problem appears. The one holding Asha's laptop is often not the one her phone reaches.

## Step 8: Reach the server that holds the laptop {#right-server}

A load balancer, which shares requests out over our servers, sent Asha's laptop to Server A. It sent her phone to Server B. B saves "approved" on kite's row. A is holding the laptop's request open, and it has no idea.

> Think first: The laptop is connected to Server A, and the approval arrives at Server B. How does A find out?

{{figure: two-servers}}

Give each code a channel: a named place where one server posts a message and others hear it. When Asha's page opens its request, Server A starts listening on kite's channel. When Server B changes kite's row, it posts "kite changed" there. A hears it, reads the row, and writes the news to the laptop.

This is **publish-subscribe**: one side posts to a channel, and whoever is listening there gets it. Our code store can run the channels too, as Redis does.

The row stays the truth, and the message is only a nudge. That decides the order in which A starts. It listens first, and reads the row second.

{{figure: listen-first}}

Turn it round, and there's a gap. A reads "waiting", then the approval lands, then A starts to listen. The message has already gone by, and nobody heard it.

Listening first closes that gap, but a message can still be lost. Server B can die just after it writes the row, and before it posts. A channel keeps nothing, so nobody can ask for the message again. Asha's laptop would show the old screen until her time was up.

So Server A also reads each open code's row again every {{reread_s}}. After a lost message, the laptop shows the approval at most that much late. The second look costs the store {{reread_rate}}, a tenth of what the pages asked for before.

| Option | Verdict |
|---|---|
| Have the load balancer send the phone to the laptop's server | Works at a cost: a plain one picks by connection, so it must learn to pick by the code. Adding or losing a server then moves codes away from their open requests |
| Let every server read all its open codes each second | Works at a cost: cheap in batches, but it's still a look at every code each second, for almost no news |
| A channel per code, and a slow second look | Our pick |

The machinery is done. One trick still gets past all of it, and it needs no machinery at all.

## Step 9: Make a borrowed code harder to use {#fake-page}

Weeks later, from another country, Ravi sends Asha a link. It opens a page on her laptop that looks just like Fern, and says "Scan to verify your account". The code on it is moth, copied live from Ravi's own sign-in page. Asha believes the page, so she scans it and taps Approve.

> Think first: A fake page shows Asha a live code from Ravi's laptop, and she taps Approve. Which of our rules stops it?

None of them. The code is fresh, because the fake page copies Ravi's screen as it changes. The scan is the first. Asha said yes, and Ravi is glad to press "Continue as Asha".

Passing on something real from somewhere else, as if it were your own, is a **relay attack**.

{{figure: borrowed-code}}

The phone sees the code, but it can't see the page around it. So it can't tell a fake page from the real one.

One fact is off, though. The laptop that asked for moth isn't where Asha is. The server saw both network addresses, and can look each one up, as it did for the city.

So before it accepts an approval, it compares the two countries. If they differ, it cancels the code, and both screens say why. If they match, the phone shows the laptop's city in large type above Approve.

| Option | Verdict |
|---|---|
| Show a number on the laptop, and have Asha pick it on the phone | Breaks: Ravi's page copies the number, just as it copies the code |
| Prove by Bluetooth that the phone is next to the laptop | Works at a cost: it stops this trick wherever the plain scan is turned off, but the browser has to run it, and both devices need Bluetooth on |
| Refuse when the two devices are in different countries | Our pick |

A bank should take the Bluetooth check and turn the plain scan off. Go deeper shows how it works.

Ours only raises the price of the trick. Ravi can rent a computer near Pune and run his browser there. Then both devices are in one country, and only the city on the phone is left to warn Asha.

It also refuses some honest people. A laptop may go out through a company network abroad. A traveller's phone often reaches the internet through its home country, while the laptop beside it looks local. They have to use another way in.

So a careful Ravi, with a rented computer near Pune, is now signed in as Asha.

## Step 10: Let Asha throw a laptop out {#end-session}

Ravi is in. Asha can't see him, and his session would last for weeks.

> Think first: Suppose Ravi did get in. What must be true of his session for Asha to end it from her phone?

Our server has to look at a record it controls, on every request. Then ending the session means deleting the record. So we make a wrong approval easy to see and to undo.

- Every sign-in by code saves a session row: whose it is, which browser, which city, and when.
- All of Asha's devices get an alert: "New laptop signed in, Chrome on Windows, near Pune".
- The Fern app lists her laptops, each with a Remove button.

{{figure: throw-out}}

Remove deletes the row. Ravi's next click sends his session id, the server finds no row for it, and he sees the sign-in page. Ending a session before its time is called **revocation**.

A laptop's session is also weaker than the phone's. It can't approve another code, and it can't remove the phone. So Ravi can't use his way in to open more of them, or to shut Asha out.

What if the laptop belongs to the cafe? Her phone offers "Not my laptop" beside Approve. That session ends when the browser closes, or after a few hours if nobody closes it.

| Option | Verdict |
|---|---|
| Give the laptop a signed token, which any server can trust without looking it up, good for a month | Breaks: nobody looks it up, so Remove does nothing until it runs out |
| A signed token good for five minutes, renewed from the row | Works at a cost: fewer lookups, but Ravi keeps up to five minutes after Remove |
| Look the session up on every request | Our pick |

The cost is one small read on every request to Fern. And what Ravi read before Asha pressed Remove, he has read.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. In the first, Asha signs in and nobody interferes. Server A holds the laptop's request, and Server B takes everything from the phone.

{{figure: flow-sign-in}}

In the second, Ravi scans her code before she does.

{{figure: flow-stranger}}

And this is what each part keeps. Only the database's rows have to survive a crash.

{{figure: stores}}

## In the interview {#interview}

Get to a working sign-in quickly, then attack it yourself before the interviewer does. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who is signed in where, how long a code lasts, who can see the screen |
| 6 | Step 1: a whole working sign-in |
| 11 | Steps 2 to 4: a photo, an old code, two phones at once |
| 9 | Steps 5 and 6: the wrong code, and the wrong person |
| 9 | Steps 7 and 8: how the laptop hears |
| 5 | Steps 9 and 10: the fake page, and undoing a mistake |

Keep two attacks apart, since many people only find the first. In one, a stranger goes after Asha's code. In the other, Asha scans a stranger's. The secret in the browser answers the first and does nothing for the second.

Say plainly what you can't stop. Someone who believes a fake page will approve. So tell her at once, and let her undo it.

Expect a push on one of these. Each is answered in a step or under Go deeper.

- Could someone guess a code?
- The page refreshes just as she scans. What happens?
- The approval is saved, but the laptop never hears. How long does it wait?
- The store fails over and forgets the last second. Can it sign in the wrong person?
- How would you stop the fake page completely?

What each level should show:

{{levels}}

## Recap {#recap}

We started with a sign-in that works, and let one stranger try to spoil it. Each rule answers one thing he tried.

1. The laptop and the phone can't talk: a code they both show our server.
2. He copies the code: a secret that never reaches the screen.
3. He keeps the copy: an end time, by the server's clock.
4. He scans at the same moment: check and change in one step.
5. He gets her to scan his: a scan asks, and only Approve answers.
6. He scans hers with his own account: the laptop shows who, and waits for a click.
7. Every page keeps asking: one open request, and news written down it.
8. The news is on another server: a channel per code, and a slow second look.
9. He borrows a live code on a fake page: compare the two countries.
10. He gets in anyway: an alert, and a session she can end.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### Passkeys: the same scan, without the trick {#passkeys}

Step 9 could only make the fake page harder to use. A **passkey** stops it, for an account that accepts nothing weaker. It's a key pair for one real site, kept by a person's device, that signs instead of a password. On the surface it looks the same: a QR code on the laptop, and a tap on the phone.

{{figure: passkey-scan}}

First, the laptop's browser draws the code, not the web page. While the phone answers, it sends out a short Bluetooth signal, and the laptop's browser must hear it. Ravi's laptop is in another country, so it hears nothing, and the sign-in stops there. A rented computer near Pune hears nothing either.

Second, the phone signs with a key made for Fern's real address, and the browser tells it which site is asking. On a fake page, the browser names the fake site, and the phone has no key for that. There's nothing for Asha to misjudge.

The price is what it asks for. Both devices need Bluetooth on, and the laptop's browser must support it. And Asha must have set up the passkey before. Shared and locked-down computers often fail one of these.

None of this helps while the account still accepts the plain scan. Ravi's page would show a plain code, and Asha would be as exposed as before.

So pick by what an account is worth. A bank should require passkeys, and turn the plain scan off. A notes app can let each person choose to do that.

### How long must a code be? {#code-length}

A short code would be easy to guess, because so many are live at once. Six digits make {{short_codes}}. In the busy hour, a stranger hits a live one in about {{guess_tries}}, on average. We can limit wrong guesses, but he can spread them over many addresses.

So a code holds {{code_bits}}, far too many to guess. Nobody types it, so its length costs nothing.

Still, ask what a right guess would give. Ravi couldn't collect the sign-in, because he doesn't have the browser's secret. He could only scan a stranger's code, and she would see his name on her laptop.

### A scan in the code's last moment {#refresh-race}

Asha scans kite at 9:00:59. One second later, the countdown on her laptop runs out, and the page asks for a fresh code. If the server simply ended kite, her phone would say "scanned" about a code that's gone.

{{figure: last-moment}}

So the page asks to swap kite for a new one, and the server ends kite only if it's still waiting. That's one step, as in step 4. If the scan got there first, the page is told who scanned, and keeps kite. If the swap got there first, her phone hears that the code is too old, and she scans the new one.

The "New code" button in step 6 is different. There, Asha has seen the name and wants the code gone. So it cancels kite in the scanned state, and in the approved state too.

Two tabs in one browser can also clash. With one fixed cookie name, the second tab's secret would overwrite the first's, and the first tab's code could never be collected. So the cookie's name includes the code, and each tab says which code is its own. Each cookie ends with its sign-in, so they don't pile up.

### When a reply gets lost {#lost-reply}

Asha taps Approve. The server saves it, but the answer never reaches her phone. The app tries again, and finds that kite is already approved.

So the server looks at who is asking. If kite is already approved by the same person, it answers "yes" again. A repeated scan works the same way. A repeat from anyone else is refused.

The laptop's click is harder, because it changes two places. First kite becomes used in the code store, and then the database saves the session. The server can die between the two, or the answer with the cookie can be lost. Either way, Asha's browser has plum but no session, and kite is already used.

So we let the click be tried again, within limits:

- it must be the same browser, sending the same secret;
- it must come before the sign-in's own deadline, {{claim_life}} after the scan. The used row stays until then.

A second try must not make a second session. So the server doesn't pick the session's id at random. It works the id out from plum, with a key that only our servers hold. The same plum always gives the same id.

Now every try does the same thing: save the session with that id, unless it's already there, and send the same cookie. It doesn't matter where the first try stopped, or whether two arrive at once. One code still gives one session.

Suppose Asha presses Remove inside those two minutes. The database keeps that id marked as removed until they're over, so a second try can't bring the session back. After the deadline, the page shows a fresh code, and she scans again.

### When a server or the store dies {#server-dies}

Say Server A stops in the busy hour, with {{pages_each}} open.

{{figure: after-a-crash}}

Left alone, the browsers would all reconnect at about the same moment. So the page does this part itself. It closes the dropped request, waits a random moment of up to {{spread_s}}, and opens a new one.

Each new request listens and then reads its row, so it finds any news it missed. The three servers left hold {{pages_after}} each, and that's what the spare is for.

A server can also hang without dropping anything. So each one sends a small `ping` event down every open request every {{reread_s}}. A page that hears nothing for twice that long closes its request and opens a new one. It has to be a real event: a blank line keeps the connection alive, but the page's script never hears it.

The code store runs as a main machine and a second copy, which gets each change a moment later. If the main one dies, the copy takes over, and the last moments may be missing. For a few seconds nobody can get a code. People who are already signed in notice nothing, since sessions are in the database.

The channels go down with that machine. So each server listens again on the new one, and then reads its open rows: the order from step 8.

What can be lost, and what does each person see?

| What was lost | What happens |
|---|---|
| A new code | The scan is refused, and she scans the next one |
| Her scan or her Approve | The next tap is refused, and she scans again |
| Her "New code", after Ravi's scan | The old code is alive again, but her page has moved on from it |
| Her click on the laptop | Kite looks unused, but only her own browser can collect it |

One case needs care. Asha's scan and approval are both lost, so kite is waiting again. Ravi scans it and approves, while her page still says "Continue as Asha". If the click sent only plum, her laptop would open Ravi's account.

That's why the click also sends the account the page was showing. The row says Ravi and the click says Asha, so the store refuses, and the page shows a fresh code.

The database has a copy too, and a change counts as saved only once the copy has it. So a removed session stays removed. While the copy takes over, nobody can finish a sign-in, and Fern says "try again in a moment". Nobody is signed out.

Every lookup reads the main machine, because a copy that other reads use can lag, and would still let Ravi in.

### What the phone sends {#the-phone}

The phone never tells us who it is by name. A request that said "approve kite, I am Asha" could be typed by anyone. The server reads the person from the phone's own session, and ignores any name in the request.

Approve also needs Asha's face or the phone's PIN. Otherwise, a phone left unlocked on a table could approve Ravi's laptop.

The phone signs the approval with a key in a protected chip, and the chip lets that key sign only after her face or PIN. The server checks the signature with the key's public half, which it saved when the phone signed in. So a changed app can't just say that the check passed.

Some cases around the phone:

- **She scans with the camera app, not Fern's.** The link opens the Fern app. Without the app, it opens a page that says how to get it. Opening the link never approves anything.
- **The phone has no signal.** It can't reach our server, so nothing happens and the code runs out.
- **The phone is stolen.** Without her face or PIN, it can't approve. Asha removes it from another phone or tablet with the app, and its session ends as in step 10. If she has none, she needs the way back in that we left out.

### A flood of new codes {#floods}

Anyone may ask for a code, since nobody is signed in yet. So a script can ask for thousands. Each request costs us a row for a minute, and maybe an open connection.

The rows are small. All the live codes of the busy hour take about {{store_bytes}} of memory. Connections run out first, so they're what we protect.

Each code gets one open request, and the server closes it when the code ends or is cancelled. So a script can't sit on old ones.

Count new codes by network address, and allow {{address_limit}}. That sounds high, but a whole office often shares one address, and everyone there signs in at nine. Over the limit, the page shows a small puzzle first, which costs a person a few seconds and a script much more.

A script can use many addresses, and then our servers fill up with open requests. A full server stops taking them, and new pages fall back to asking every {{slow_poll_s}}.
