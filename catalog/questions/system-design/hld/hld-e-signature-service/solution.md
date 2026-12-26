## The question {#question}

A company wants a service where people sign contracts online. Each signer gets a link, reads the document and signs. Later, anyone must be able to see who signed, when, and that the file wasn't changed afterwards.

Here's the problem to keep in mind. Mira runs a design studio. She sent a contract to Ravi, a freelancer, who signed first. Lena, the studio's finance director, signed second.

A year later, Ravi shows a copy that says $9,000. Mira's copy says $6,000. Both say agreement 7, and both carry the same two signatures, as {{fig:two-copies}} shows.

{{figure: two-copies@copies}}

Which one did they sign? Taking a signature is easy. Answering this a year later is the hard part, and step 11 does it.

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Do signers need an account? | No. Most sign once and never come back. They get a link by email. Senders do have accounts. |
| Do they sign in a set order? | Yes. The sender sets it, and a signer hears from us only when it's their turn. |
| Can the document change after it's sent? | No. To change it, the sender cancels and sends a new one. |
| How long do people have to sign? | 14 days, unless the sender picks another deadline. A reminder goes out every three days. |
| Who checks a finished document, and when? | Either side, or a court, up to ten years later. They may not trust us. |
| How many agreements a day? | A million. Office hours are about five times busier than the average. |

{{figure: question}}

So we send a document to several signers in turn, and record who signed which file, and when. We remind people, close an agreement at its deadline, and give everyone a finished copy that can be checked later.

Two promises matter most. A signature we have confirmed is never lost. And any later change to a file or its record can be detected, even one made by someone who runs the database.

We're not building an editor: we take a finished PDF. We don't check passports, only who controls an inbox and a phone. And each country's law on online signing is out. We keep the evidence it asks for.

## The numbers that matter {#numbers}

People and the clock change an agreement about ten times. Behind that are {{jobs_each}}: emails to send, seals to make, files to build. Each is taken, then marked done. At the busiest time, that's {{peak_changes}}.

One database takes about {{db_writes}}, as {{fig:db-load}} shows. So one is enough, as long as closed agreements leave it, which step 10 sees to. Everything about an open agreement sits in one place, and one transaction can change it.

{{figure: db-load}}

Then there are the files. A million contracts a day, two files each, for ten years is {{files_kept}}. That needs a store made for files, not a database whose rows are tiny.

So load won't break this design. What breaks it is one contract meeting real life: a guessed link, a crash, a changed record.

{{all-numbers}}

## Step 1: Let Ravi sign a contract online {#first-signature}

Mira has a contract as a PDF. Ravi should open a web page, read it, and sign. Nothing lets him do that yet.

> Think first: Mira has a PDF and Ravi has a browser. What's the least we need to let him sign it?

Start with a web server, a database and a store for files. Mira uploads the PDF. The server saves it in **object storage**, a store for whole files, such as S3. Then it adds a row to the database: agreement 7, its sender, its signer, its file's name.

The server emails Ravi the address of a page. The page shows the file and a Sign button. He draws his name and taps Sign, and the server saves a signature row, as {{fig:first-rows}} shows.

{{figure: first-rows}}

We could keep the PDFs in the database too. It works at a cost: {{files_kept}} of files in a place built for small rows.

Two stores have to stay in step, so the order matters. The file is saved first, then the row. A crash between them leaves a file nobody points at, which is harmless. It never leaves a row that points at nothing.

Web servers keep nothing between requests. So we run several, behind a load balancer that shares requests out, and one can die without losing anything.

Read the signature row again. It names an agreement, and says nothing about what the file said.

## Step 2: Tie the signature to the exact file {#exact-file}

Someone replaces agreement 7's file with the $9,000 copy. Ravi's row still says "Ravi signed agreement 7". It fits both copies.

> Think first: The row says Ravi signed agreement 7. Two copies of agreement 7 exist. What should the row have kept?

| The row keeps | Verdict |
|---|---|
| The file's name and version number | Breaks: both stay the same when the bytes behind them are replaced |
| A second copy of the whole file | Works at a cost: it shows what was signed, but every signer adds another whole copy |
| The file's hash | Our pick |

A **cryptographic hash** is a short fingerprint worked out from a file's bytes. We use the standard one, SHA-256.

The same bytes always give the same hash. Change one byte, and the hash is different. Nobody knows how to make a second file with a given file's hash, so a swapped file always shows.

A real hash is 64 characters long, so we show the first four. To keep the example small, let one line of text stand in for each contract:

```text
SHA-256 of "Fee: $6,000"  starts 66c6
SHA-256 of "Fee: $9,000"  starts f42d
```

The server hashes the PDF when Mira sends it, and that hash belongs to the agreement for good. Each time the signing page loads the file, the server hashes it again. If it doesn't match, the page refuses to show it. When Ravi signs, his row keeps the hash of the file he was shown.

Here are both files, as sent.

{{figure: two-copies@hashed}}

Ravi's row now fits the $6,000 copy and not the other one.

The cost shows up when there's a typo. Fixing it changes the hash. So Mira must cancel, send a new agreement, and collect every signature again.

We now know what was signed. We don't know that it was Ravi who signed it.

## Step 3: Know that it was Ravi {#right-person}

Ravi's page is at `/agreements/7/sign`. Anyone who types that address can sign as Ravi.

> Think first: Ravi has no account with us. How do we know the person who taps Sign is Ravi?

Asking him to type his name proves nothing, since anyone can type "Ravi". We could make every signer open an account. That's a password for someone who signs once, and it still starts from an email link.

So give each signer a link of their own, sent only to their email. The link holds a **bearer token**: a long random text that lets in whoever holds it.

Nobody can guess it. It works for one signer on one agreement, until the deadline. The database keeps only the token's hash, so reading the table gives nobody a working link.

A link still lets in whoever holds it. If Ravi forwards the email, a friend can sign as him. For contracts that matter, Mira adds Ravi's phone number, and signing also needs a code that we text to it. {{fig:link-and-code}} shows who gets past each one.

{{figure: link-and-code}}

The signature row keeps which checks he passed: "email link, phone code". And opening the link never signs. Many companies run a mail scanner, which opens every link in an email to see if it's safe. So only the Sign button counts.

Mira does have an account, and logs in. Whenever she sends, cancels or changes an agreement, the server checks that it's hers.

The cost is one more thing for the signer to do. And it has a limit. It shows that someone held Ravi's inbox and his phone, which isn't the same as seeing his passport.

Ravi can sign now. Lena must sign too, and only after him.

## Step 4: Ask Lena only after Ravi has signed {#signing-order}

Lena signs for the studio only once Ravi has agreed. If both links go out at once, nothing stops her signing first.

> Think first: How does the server know whether Lena may sign right now?

It writes down whose turn it is. Each signer has a place in the order and a state: waiting, invited or signed. {{fig:turns}} follows agreement 7.

{{figure: turns}}

When Ravi signs, two things change together: he becomes signed, and Lena becomes invited. When Lena signs, nobody is left, so the whole agreement becomes signed.

The agreement has a state of its own too. It starts open, and can end in only four ways: signed, declined, cancelled or expired.

{{figure: agreement-states}}

A fixed list of states, with only certain moves allowed between them, is a **state machine**. An expired agreement can never become signed, because no such move is on the list.

The server checks the state when Sign is tapped, not when the page is drawn. Hiding the button isn't enough: a request can be sent straight to the server. If Lena has a link early, the page says it isn't her turn yet.

The cost: one signer who does nothing holds up everyone after them. Step 6 deals with that.

First, a smaller gap. Ravi's signature moves the turn to Lena in the database. Lena doesn't know that until an email reaches her.

## Step 5: Make sure Lena's email goes out {#next-invite}

Ravi's signature is saved. Then the server crashes, before it emails Lena. She waits for an email, and Mira waits for her.

> Think first: The server crashes right after saving Ravi's signature, before it emails Lena. How do we make sure she still gets it?

| Order | Verdict |
|---|---|
| Email Lena, then save the signature | Breaks: if the save fails, Lena is invited though Ravi hasn't signed |
| Save the signature, then put a message on a queue | Breaks: a crash between the two loses the message, just as it lost the email |
| Save the signature and an email job together | Our pick |

A queue is a separate list of messages that workers take from, and a crash can come between any two systems.

So save the email as a job in our own database, in the same transaction as the signature. A transaction is a group of changes that all happen, or none do. Either Ravi has signed and Lena's email is on the list, or neither is true. This list is called a **transactional outbox**.

```sql
-- Ravi signs agreement 7: all of this, or none of it
BEGIN;
UPDATE signers SET state = 'signed'  WHERE agreement = 7 AND place = 1;
UPDATE signers SET state = 'invited' WHERE agreement = 7 AND place = 2;
INSERT INTO signatures (agreement, who, file_hash, checks, signed_at)
  VALUES (7, 'Ravi', '66c6...', 'email link, phone code', clock_timestamp());
INSERT INTO jobs (kind, agreement, place) VALUES ('invite', 7, 2);
COMMIT;
```

A separate worker, the email sender, takes jobs from the list, sends them, and marks them done. If a job is taken and not done within a minute, it goes back on the list. {{fig:crash-gap}} shows the same crash, before and after.

{{figure: crash-gap}}

The email sender makes Lena's link just before it sends, and saves the token's hash first.

The cost is a possible repeat. If the sender crashes after sending, and before marking the job done, Lena gets two emails, with two links. A signer can hold several, and each one works, so that's harmless.

One more machine can fail here: the database itself. So we keep two live copies of it, on other machines. With two, one can be down and signing goes on.

A signature counts as saved only once one of the copies has it too, which takes a few milliseconds. Only then does Ravi see "signed".

If neither copy answers, his page says "We can't confirm your signature yet", and keeps asking. Lena isn't emailed until it's certain.

Now her email is sent. An email sent isn't an email read.

## Step 6: Remind Ravi, and stop at the deadline {#reminders}

Go back a few days. Ravi got his email on Monday, and by Thursday he hasn't signed. We promised a reminder every three days, and a close at the deadline.

> Think first: Millions of agreements are open, each with its own next reminder. How do we find the ones due this minute?

A timer in the server's memory won't do, because a restart forgets every timer. So save the time in the database, with the agreement.

Each open agreement needs just one: when we must next do something about it. For agreement 7, that's 5 March at 10:00, three days after Ravi's link went out. {{fig:fourteen-days}} shows all of them, if nobody ever signs.

{{figure: fourteen-days}}

A **scheduler** is a worker that wakes on a clock and does whatever is due. Ours wakes every minute, and asks the database for agreements whose time has passed.

It must not read all {{open_now}} that are open. So we add an index on that column: a list the database keeps sorted by time. The scheduler reads from the front, and stops at the first one that isn't due.

{{figure: due-list}}

On average, that's {{due_a_minute}}. For each one, a transaction adds a reminder to the jobs and sets the next time, three days on. For agreement 7, that's 8 March.

We only store hashes of tokens, so a reminder can't repeat the old link. It carries a new one, and the earlier links keep working.

Ravi signs on 6 March, a day after his reminder. His transaction sets the next time to Lena's first reminder instead. The last time is always the deadline, 16 March at 10:00. Then the scheduler sets the state to expired, and tells everyone.

| Other ways | Verdict |
|---|---|
| Read every open agreement each minute | Works at a cost: millions of rows read, to find the hundreds that are due |
| A queue message that arrives in three days | Works at a cost: Ravi may sign first, so it must check the state anyway, and many queues can't hold one that long |

The cost: a reminder can be a minute late. If the scheduler is down for an hour, reminders are an hour late, and each agreement still gets just one.

What if someone taps Sign at the very second the scheduler closes the agreement?

## Step 7: Let only one change win at the deadline {#one-winner}

Suppose Lena taps Sign just before the deadline, as the scheduler wakes to expire the agreement. Both read "open". Lena is told "signed". Then the scheduler overwrites that with "expired", and emails everyone.

> Think first: Lena taps Sign as the scheduler expires the agreement. Both saw it open. How do we get one answer?

Checking the state before writing isn't enough, because both checks can pass before either write. So take turns.

Every change to agreement 7 first takes a **row lock**: a hold on its row, which only one transaction can have at a time. It reads the state again, and only then writes. Whoever comes second waits, then sees what the first one did.

{{figure: last-second}}

In {{fig:last-second}}, Lena gets the lock first. The scheduler finds the agreement signed, and does nothing.

```sql
SELECT state, deadline FROM agreements
WHERE number = 7 FOR UPDATE;     -- waits for its turn
SELECT clock_timestamp();        -- the time, once the lock is held
```

One clock decides what "before the deadline" means: the database's, read once the lock is held. At or past the deadline, a signature is refused, even if the scheduler is late and the row still says open.

Cancelling, declining and tapping Sign twice go through the same lock. Ravi's second tap finds him signed, and shows the same confirmation.

A lock kept in a separate in-memory store, such as Redis, works at a cost: it can expire while its holder is still working. Checking a version number on each write is as good as a row lock.

The cost: a tap in the last second may be refused. Lena is told that the agreement expired and her signature wasn't recorded, and Mira can send it again. And nothing slow may happen while the row is locked, so no emails and no PDF work.

The live record is now right. But it's rows in a database, and rows can be edited later.

## Step 8: Notice when an old record is changed {#history}

Months later, someone with access to our database changes the hash in Ravi's row, from 66c6 to f42d. The row now fits the $9,000 copy, and nothing looks wrong.

> Think first: Someone with database access edits Ravi's old record. How could the records themselves show it?

Take away most people's right to edit, of course. But someone always runs the database, and their edit would leave no trace. A hash saved beside each record doesn't help. Whoever edits the record updates that too.

Instead, keep a history that breaks when it's edited. Every act on an agreement adds an event: sent, signed, declined, cancelled, expired or finished. Reminders and opened links aren't acts, so they go in an ordinary log.

Events are only ever added. And each event also holds the hash of the event before it. The first has none before it, so it holds 0000.

Here are agreement 7's first three. Each is hashed as one long line, split here to fit:

```text
agreement 7, Mira sent it to Ravi, then Lena,
  2 March 10:00, file 66c6, after 0000        its hash: c659
agreement 7, Ravi signed, email link, phone code,
  6 March 09:12, file 66c6, after c659        its hash: de55
agreement 7, Lena signed, email link, phone code,
  6 March 15:30, file 66c6, after de55        its hash: c193
```

Each line names its agreement, so an event can't be passed off as another agreement's. Events linked this way are a **hash chain**.

{{figure: chain@linked}}

Now change 66c6 to f42d in Ravi's event. Its hash becomes 9c56. But Lena's event still says it comes after de55.

{{figure: chain@one-edited}}

The two no longer match, so something before Lena's event was changed.

Each agreement has its own chain. One chain for all of them would make every signature wait for the one before it, and checking one contract would need everyone else's events. An event is added under the same row lock, in the same transaction, as the change it records.

The cost: an event is never corrected. A mistake is fixed by adding another event that says so.

Two edits still pass. Nothing follows the last event, so an edit to that one breaks no link. And someone who can edit one event can edit the ones after it too, and work out every hash again.

## Step 9: Notice when the whole history is rewritten {#seal}

The insider edits all three events and works out each hash again: 8b51, b80c, b32e. Every link matches. The $9,000 copy now has a perfect history.

{{figure: chain@all-edited}}

> Think first: The insider edits every event and works out every hash again, so the chain matches. What can we add that they can't redo?

A longer hash won't help. Anyone can work one out. A live copy of the database repeats the edit within a second. An old backup shows a difference, but not which side is true.

We need something the insider can't make. A **digital signature** is a seal made with a private key, which anyone can check with the matching public key. Nobody can make one without the private key. This is our service's seal on the record, not Ravi's signature, so we'll call it a seal.

The private key lives in a key service. It makes seals, but never hands out the key. Only one worker may call it: the sealer. The people who run the database can't.

1. Each event's transaction also adds a seal job.
2. The sealer takes the job, and reads the last hash it sealed for this agreement from the seal store.
3. It reads every event after that one, in order. It works out each hash, and checks that each event follows the one before. If one doesn't, an alarm goes off.
4. The key service seals each hash, and the sealer saves each seal.
5. Ravi is emailed a receipt: his event's full line, which holds 66c6, with its hash and its seal.

The seal store is separate from the database, and only the sealer can add to it. It takes one seal for each event, and refuses a second. So a seal can't be replaced by a later one.

Jobs can run late, or out of order. If Lena's seal job runs before Ravi's, it seals his event and then hers. Ravi's job finds nothing left to do.

A refused seal is fine too, if the one already there is for the same hash. If it's for a different hash, the alarm goes off.

{{figure: chain@sealed}}

The dashed boxes are the seals made in March, for c659, de55 and c193. The rewritten history ends in b32e, and no seal fits it. The last event is covered now too, since it has a seal of its own.

We could instead mix a secret that only our servers know into each hash. That works at a cost: checking needs the same secret, so an outsider would have to take our word.

The cost is a gap and a limit. A seal comes seconds after its event, and an edit in that gap would be sealed. If the key service is down, signing goes on, seals wait, and that gap lasts until it's back.

And a seal shows that a record hasn't changed since. It can't show the record was true. Someone who controls the sealer as well as the database could still seal a lie, so different people run them.

Everyone has signed, and the history is sealed. But nobody has a document to keep.

## Step 10: Make a copy everyone can keep {#finished-copy}

Mira, Ravi and Lena want one file with both signatures. But drawing a signature on the contract changes its bytes, and so its hash. And a file that can be deleted or replaced leaves nothing to check.

> Think first: Everyone wants a file with both signatures on it. What happens to the hash if we draw them on the contract?

It would no longer be the file they signed. Keep only that file, and Ravi's event no longer fits it. Drawing each signature as it's made works at a cost: Lena signs a different file from Ravi, so there's a hash for each signer to explain.

So keep two files. The original stays as it was sent, and 66c6 still fits it. A worker called the copy maker builds the finished copy. It has the same pages with both signatures drawn on, and a certificate page.

The certificate lists agreement 7, each signer, the time, how they were checked, and the original's hash. It also carries a check code: a long random text, made when the last person signs. Step 11 uses it.

{{figure: two-files}}

The finished copy has a hash of its own, f3fa. That goes into the chain as the fourth event, and gets a seal, so a changed finished copy would show too.

```text
agreement 7, finished,
  6 March 15:31, file f3fa, after c193        its hash: a4ed
```

Once all four seals exist, the sealer adds one last job. The copy maker takes it, and saves the events and their seals together in one more file, the evidence file.

All three go in **write-once storage**: a store that refuses to change or delete a file until a set date. Ours is ten years away. The original is locked from the day it's sent, so the swap in step 2 can no longer happen at all. That first lock is short, and is extended to ten years once everyone has signed.

Why bother with the chain and the seals, if the store can't change a file? They protect an agreement while it's still open, before there's an evidence file to lock. And they let an outsider check the record without taking our word for how we store it.

Now the database can let go. Once the evidence file is saved and read back, agreement 7's events, signatures and jobs leave the database. One short row stays, so Mira can still find it in her list. Kept there, ten years of full rows would be {{rows_kept}}.

Declined, cancelled and expired agreements leave the same way, each with its history saved and locked.

The cost is three files for every signed agreement, and none can be deleted early, even one saved by mistake.

We have the evidence. Someone has to be able to use it.

## Step 11: Settle the argument a year later {#check-later}

Ravi shows his copy, which says $9,000. Mira's says $6,000. Both show agreement 7 and the same two signatures, so comparing them by eye gets nowhere.

> Think first: Two copies, two fees, the same signatures. How does a stranger find out which one was signed?

They could ask us to look in our database. But then they have to trust us, and we work for Mira. So we build a check page for anyone who holds a copy.

You give it the file, and the check code from its certificate page. The agreement's number won't do, because numbers can be guessed, and the evidence holds people's names and emails. The evidence file is saved under a name made from the code's hash, so the code is enough to find it. Then the page asks three questions.

1. Is this file's hash the original's, or the finished copy's?
2. Does each event follow the one before it?
3. Is each seal good, by our public key?

{{figure: three-checks}}

{{fig:three-checks}} has the answer to our problem. Mira's copy passes all three. Ravi's fails the first: no event in the history has that file's hash. The original we kept says $6,000, and its hash is in Ravi's own event.

That event's full line is also in the receipt we emailed him the day he signed.

Evidence strong enough that a signer can't credibly deny signing is called **non-repudiation**.

Nobody has to trust our page, or our storage. Whoever has the code can download the evidence file, and run the same checks on any computer. The public key doesn't come from that file, since a forger could put in their own. We publish it, and an outside company, trusted to check who owns a key, vouches that it's ours.

Looking a file up by its hash alone works at a cost: a changed file and one we never saw both give "not found". With the code, the page can say "this isn't the file that was signed".

The cost is that the match is on exact bytes. A copy saved again by a PDF app fails too, though its words are the same. So the page never says "forged". It shows our stored copy, to compare.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. The first is Ravi signing.

{{figure: flow-sign}}

The second starts when Lena, the last signer, signs.

{{figure: flow-finish}}

The third can happen any time in the next ten years.

{{figure: flow-check}}

And here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

Spend your time where the interviewer will push: the exact file, the crash after a signature, the deadline, and the record nobody can quietly edit. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: accounts, order, deadlines, and who checks later |
| 9 | Steps 1 to 3: a first signature, the file's hash, the right person |
| 14 | Steps 4 to 7: whose turn it is, the outbox, reminders, the deadline |
| 12 | Steps 8 and 9: the hash chain and the seal |
| 5 | Steps 10 and 11: the finished copy and the check |

Say early that the load fits one database, and that the hard part is evidence.

Expect a push on one of these, each answered under Go deeper.

- What if two people can sign in any order?
- How do you know that Ravi saw the same words you hashed?
- The database dies just after Ravi signs. What does he see?
- Who checks a seal in ten years, if the key has changed?
- Could your own staff add a signature that never happened?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one contract, and fixed each thing that went wrong.

1. A replaced file: each signature keeps the file's hash.
2. A guessed link: a secret link, and a code to his phone.
3. The wrong order, and a crash: turns, and an email job saved with the signature.
4. Silence, and a tap at the deadline: one next time for each agreement, and changes that take turns.
5. An edited or rewritten record: linked events, and a seal the database's people can't make.
6. A copy to keep, and an argument: locked files, and three checks that anyone can run.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### Links that are scanned, guessed or stolen {#link-safety}

Many companies scan incoming mail, and the scanner opens every link. So opening a link can only ever show a page.

{{figure: link-opened}}

A token is 128 random bits, so guessing one is hopeless. A six-digit phone code can be guessed, so it gets a **rate limit**, a cap on tries. After five wrong tries, a code is dead. Every code dies after ten minutes anyway.

Asking for new codes needs a cap too. Without one, a friend with the forwarded link could guess all day and flood Ravi's phone. So a signer gets at most three codes an hour and ten a day, over all their links. That's 50 guesses, out of a million possible codes.

At the daily cap, signing locks for that signer. Mira is told, and can send a new link once she's checked with Ravi.

If an email bounces, Mira is told, and can correct the address. That turns off every link sent to the old one, and sends a new link. She does the same if a link reached the wrong person. If that person already signed, she cancels the agreement, and the chain keeps both events.

### Signers who can sign in any order {#any-order}

Suppose Ravi has a partner, Omar, and either may sign first. Give them the same place in the order. Both are invited at once, and Lena waits for both.

{{figure: shared-turn}}

When someone signs, the transaction asks whether anyone with the same place is still invited. If nobody is, it invites the next place. The row lock from step 7 matters here. If Ravi and Omar sign in the same second, whoever gets the lock second sees the first, and invites Lena once.

A decline ends the agreement for everyone. To replace a signer halfway, Mira names someone new for the same place. The old links stop working, and a "signer changed" event joins the chain. If anyone has already signed, she must cancel and start again, because they agreed to a contract with somebody else.

### Was the file on screen the file we hashed? {#on-screen}

A PDF can hold hidden layers, and scripts that change what it shows. So the hash can be right, and Ravi can still say he saw something else.

Deal with it when Mira uploads. Refuse a file with scripts. Flatten the rest: turn the layers and form fields into plain page content. The flattened file is the one we hash and lock, and Mira approves it first.

Then the signing page shows images of each page, made by our server from that same file. Ravi's event also keeps the hash of the images he was shown, and the words next to the Sign button.

### The database fails just after Ravi signs {#database-fails}

If the copies were allowed to lag, this would lose his signature. The main machine says "saved", then dies, and the copy that takes over never heard of it. That takeover is called **failover**.

That's why step 5 waits for a copy before saying "signed". The two copies are compared, and the one that's further ahead takes over, so it has every confirmed write. If only one of them answers, we wait, since it may be the one that's behind. The old machine is shut out first, or two machines could both accept signatures.

{{figure: failover}}

{{fig:failover}} shows the awkward case. The write reached the copy, but the answer never reached Ravi. His page said "We can't confirm your signature yet".

When he taps Sign again, the row says he's already signed, so he sees the confirmation with its original time. If the write hadn't reached the copy, the row would say invited, and his second tap would count.

Failover can take a minute. Until it's done nobody can sign, and the page says to try again shortly.

If one database is ever too small, split by agreement number. Every transaction here touches just one agreement.

### A worker that stops halfway {#worker-dies}

A worker takes a job for one minute. If it hasn't marked the job done by then, another worker may take it. That covers a crash. It also means that a slow worker and its replacement can both do the job.

{{figure: taken-twice}}

So every job must be **idempotent**: safe to do twice.

- **An email** may go out twice, with two links that both work.
- **A seal** is refused by the seal store if that event already has one. If it's for the same hash, the job is done.
- **A finished copy** is saved only if agreement 7 has none. If the slow worker's save is refused, it reads the saved file and uses that one's hash. The check code was made when Lena signed, so there's only one.
- **The fourth event** is added under the row lock, only if there isn't one.
- **The evidence file** is saved only if there isn't one. Its job is added only after the agreement's last seal is saved, so it never runs too early.

A job that fails is tried again after a delay, and the delay doubles each time, up to ten minutes. If the key service or the email service is down, its jobs wait, and those failures aren't counted. When it's back, they run by themselves.

Any other job that fails five times is set aside for a person. And we watch how old the oldest waiting job of each kind is. If an email has waited ten minutes, so has a signer.

### Checking a seal ten years later {#ten-years}

Keys get replaced, and can be stolen. Suppose we change our key after four years. Old seals still have to pass, so we publish every public key we've used, with the dates it was in use.

Now suppose the first key is stolen in year five. The thief can make a seal and claim it's from year one, so the date can't come from the seal itself.

When we seal an event, we also send its hash to a **timestamp authority**: an outside service that signs the hash together with the time it saw it. A seal counts only if its outside time falls in its key's dates.

{{figure: seal-years}}

In {{fig:seal-years}}, the thief's seal gets a stamp from year five. The first key was out of use by then, so the seal fails. This also stops us back-dating a seal ourselves.

The stamp goes into the evidence file beside the seal.

Hash and seal methods weaken over decades. Before one does, we seal the old evidence again with a stronger method, and stamp it. A public blockchain can also give an outside time, but says nothing about who signed.

### What a seal can't show {#false-event}

A seal says "this hasn't changed since". Suppose an insider adds a new event, "Lena signed", with its job. The sealer sees a well-formed event that follows the last one, and seals it.

Three things help catch this. Lena gets a receipt for a signature she never made. The text service has no record of sending her a code. And a change to our own code needs a second person's approval, so one insider can't quietly skip the checks.

These make a lie harder to hide, not impossible.

We could give each signer a private key of their own, so that only Ravi could make Ravi's signature. But somebody has to check who he is, hand him the key, and replace it when he loses it. Some contracts need that. For someone who signs once, it's too much.

### Keeping files, and deleting them {#keep-and-delete}

A lock can be made longer but never shorter. So the original's first lock runs until a month after the deadline. If everyone signs, it's extended to ten years. If not, it runs out, and only the evidence file stays.

Suppose Ravi asks us to forget him. Many privacy laws let a business keep a contract it may need as evidence. So we delete only what isn't evidence, such as the log of when he opened his links.

A court may still order a locked file gone. So each agreement's files are encrypted with a key of their own. That key is itself encrypted with the customer's key, and kept in the agreement's short row, where the check page can read it.

Deleting that one key, from the backups too, makes this agreement's files unreadable, though the locked bytes stay. That's **crypto-shredding**. Mira's other contracts still open.

Before an agreement's rows are deleted, its evidence file is read back, and the links and seals in it are checked. The short rows that stay add up to {{short_rows}} in ten years, which one database can hold.
