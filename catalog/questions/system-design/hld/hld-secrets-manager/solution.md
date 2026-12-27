## The question {#question}

A company has many services, and each one needs passwords: for its database, for outside APIs, for its certificates. Design one place that keeps them safe, and hands each to the service that needs it.

{{figure: question}}

We'll follow one password the whole way. Checkout is a service with 60 running copies, owned by the Payments team. It logs in to the Orders database as `orders_a`, with the password `maple-42`. (Real ones are long and random.)

At each step, we'll ask two things. Who can still get it who shouldn't? And what could stop Checkout from getting it?

## What we're building {#scope}

Ask before you design. These answers shape everything after.

| You ask | They say |
|---|---|
| Who reads secrets, people or services? | Mostly services, when they start and while they run. Engineers save them, and seldom need to read one. |
| Can we use the cloud's own key service? | Yes. It keeps keys inside special hardware, and runs across the region's zones, groups of data centers that fail separately. |
| Does something we trust start every service? | Yes. One platform starts every copy, and knows which service each copy is. |
| Who decides which team may read what? | Each team has a named owner, who decides for that team's secrets. |
| May a service pause while its password changes? | No. A change must not fail a single customer's request. |
| What if the secrets manager is down? | Running services carry on. New copies should wait a minute at most if we lose one zone. |
| If we can't log a read, may we still hand out the secret? | No. Better a refused read than one nobody knows about. |

So it must do four things:

- hand a secret to a service at run time;
- let only the right teams and services have it;
- change it without breaking anyone;
- record every read, and every refusal.

And a stolen copy of our database must give nothing away.

It serves {{copies}} of services, and each uses {{secrets_per_copy}}.

We're not building the key service, or the platform that starts services. Customers' own passwords are a different problem too. Those are only ever checked, never read back.

## Step 1: Take the password out of the code {#one-place}

Checkout's password is written in its code. So it's on every engineer's laptop, on the build machines, and in every old version of the code. Deleting the line today removes none of those copies.

> Think first: Checkout's password is written in its code. What's the simplest thing that gets it out?

Keep the password in one place, and let the code hold only its name. Priya, an engineer on Payments, saves it as `payments/orders-db` in a small service of ours. For now that's one secrets server and one database, with a row for each secret.

{{figure: today}}

When a copy of Checkout starts, it asks for that name over an encrypted connection, which nobody in between can read. It first checks that it really is talking to our server.

```text
GET /secrets/payments/orders-db

200 OK
{ "version": 1, "login": "orders_a", "password": "maple-42" }
```

It keeps the answer in memory, and logs in to the Orders database. The login name travels with the password, so the code holds neither.

An environment variable, a setting passed to the program when it starts, gets the password out of the code too. But the value still sits in some deploy file, copied wherever that file goes, and nobody can say who has read it.

The password itself hasn't changed, and every old version of the code still has it. So `maple-42` must change too, once we can do that without failing an order.

It costs something: Checkout now needs our server in order to start. And every team's passwords sit in one database, in plain text. We've made one very good thing to steal.

## Step 2: Make a stolen backup useless {#encrypt}

A backup of our database is copied to the wrong place. Whoever opens it reads `payments/orders-db`, `maple-42`, and every other team's passwords.

{{figure: stolen-row@plain}}

> Think first: Someone has a copy of our database. How do we make sure it tells them nothing?

| Option | Verdict |
|---|---|
| Hash the password, as sites do with their users' logins | Breaks: a hash is scrambled for good, and Checkout needs the real password to log in |
| Encrypt the database's disk | Works at a cost: it covers a stolen disk, but an export or a query still shows plain passwords |
| Encrypt each value in the server, before it's saved | Our pick |

A site only checks that the hash of what you type matches the one it saved. We have to hand the real password to Checkout.

So the server encrypts each value before it saves it, and decrypts it when a service asks. The database, its copies and its backups only ever hold scrambled bytes. That's **encryption at rest**: data is scrambled wherever it is stored.

{{figure: stolen-row@encrypt}}

The key must not sit in the database, or the thief gets both. For now it's in a file on the secrets server.

The key now matters more than any password. Lose it, and every secret is gone. And it's a secret in a file, the very thing we set out to stop.

## Step 3: Keep the key where nobody can copy it {#master-key}

Someone who copies the key file and a backup can read every secret at home, for years, without us knowing.

> Think first: The encryption key is itself a secret. Where can it live so that nobody can copy it?

Encrypting the key with another key, on another server, doesn't help. That second key is now the file to steal. The chain has to end at a key that can be used but not copied.

> Know first: a KMS, or key management service, holds a master key inside special hardware. You send it something small, and it encrypts or decrypts that with the master key. The master key itself never comes out.

What should we send it? There are three choices.

| Option | Verdict |
|---|---|
| Send the KMS every value to encrypt | Works at a cost: fine for a short password, but a KMS takes only a few kilobytes at a time, and a certificate file can be larger. And it then sees every secret |
| One key for all secrets, which the KMS decrypts when the server starts | Works at a cost: few calls, but that one key, leaked once from memory, opens everything |
| A new key for each version of each secret, encrypted by the master key | Our pick |

To save `maple-42`, the server makes a fresh random key, a data key, and encrypts the password with it. Then it asks the KMS to encrypt the data key. It stores the two encrypted things side by side, and forgets the plain data key.

{{figure: stolen-row@master-key}}

Picture two locked boxes. The first holds the password, and its key is inside the second. Only the KMS can open the second. This is **envelope encryption**: a value has its own small key, and a master key that never leaves the KMS encrypts that key.

Reading works backwards, as {{fig:key-chain}} shows. The server sends the encrypted data key to the KMS, gets the plain one back, and opens the value itself. The KMS never sees the password.

{{figure: key-chain}}

This has costs. Every read now needs the KMS as well. And it protects copies, not a running server: someone who takes over our server can ask the KMS just as we do. But they must ask for one key at a time, and the KMS records each call.

A stolen copy is useless now. But a thief doesn't need one. Our server hands `maple-42`, in plain text, to anyone who asks for it by name.

## Step 4: Know who is asking {#identity}

Any program on our network can ask for `payments/orders-db` and get it. The server can't tell whether it's talking to Checkout.

> Think first: How can Checkout prove it's Checkout, without a password of its own?

An API key for the secrets server would need a safe place too. Trusting our own network fails as well: every service is inside it, and so is anyone who breaks into one.

But something already knows Checkout: the platform that started it. So the platform vouches for it. It gives each copy a token, a short signed note that says who the copy is and whom the note is for.

The platform signs with a private key that only it holds. Anyone with the matching public key can check the signature, but can't make one. So our server needs only the platform's public key, which is no secret.

{{figure: prove-it}}

None of this had to be stored beforehand. A running service that proves itself this way has a **workload identity**. "Meant for us" matters, because otherwise another service could take Checkout's token and use it here.

A stolen token works for anyone until it expires. So it lasts only {{token_min}}, and the platform keeps handing out new ones. And we trust the platform completely: whoever may deploy as Checkout is Checkout.

Now we know who's asking. But we still say yes to everyone who can prove a name.

## Step 5: Give each team only its own secrets {#grants}

Search is another team's service. It proves it's Search, asks for `payments/orders-db`, and gets the Payments team's password.

> Think first: Search has proved it's Search, and asks for the Payments team's password. How should the server decide?

Refuse by default, and allow by a written rule. A secret's name starts with the team that owns it. A grant says who may do what to which names.

```json
{ "who": "service payments/checkout", "may": "read", "name": "payments/orders-db" }
{ "who": "team payments", "may": "save", "name": "payments/*" }
```

On every request, the server looks for a grant that fits. None means no.

{{figure: who-may}}

People sign in with their company login. Grants name teams and services, never one person, and the company's directory says who is on each team.

| Option | Verdict |
|---|---|
| A list of allowed people on each secret | Works at a cost: when Marco changes teams, someone must find every list he's on, and one will be missed |
| Grants to teams and services, refused by default | Our pick |

So when Marco, an engineer on Payments, moves to Search, his access goes with one change in the directory. Nobody edits any secrets.

Look at Priya's two rows in {{fig:who-may}}. Saving and reading are separate, so she can save a password that she can't read back. This is **least privilege**: each person and service may do only what it needs.

Priya can't give herself a read grant either. Only a team's named owner writes that team's grants, and for Payments that's Dana. A grant that lets people read a secret also needs a second yes, from security, and ends by itself after a day.

It costs some waiting. A new service gets nothing until its team's owner writes a grant. And a change in the directory takes up to {{directory_min}} to reach us.

So within {{directory_min}} of his move, Marco is refused. But that only stops his next read. In March, Payments had a read grant for a day, to chase a bug, and Marco was on the team. Did he use it?

## Step 6: Record every read before it happens {#audit}

The Payments team asks who has ever read `payments/orders-db`. Today nobody can answer.

> Think first: Every read must be on record. When exactly should the server write that record?

For each request, the server writes a record: who asked, for which secret and version, when, and whether it was allowed. It never writes the value.

```json
{ "when": "12 March, 14:20", "who": "marco", "through": "team payments",
  "did": "read", "secret": "payments/orders-db", "version": 1, "allowed": true }
```

Writing it after the answer seems natural, and keeps reads fast. {{fig:value-first}} shows the trouble: the server crashes in between, and a password is out with no record of it.

{{figure: value-first}}

So turn the order round. The server saves the record first, and only then does the value leave.

{{figure: record-first}}

A crash now leaves a record of a read that never finished. That's a false alarm, which we can live with. The other way round loses a real read.

And if the record can't be saved at all, nothing is handed out. We **fail closed**: when a check can't be made, the answer is no.

The records don't go in the server's own log file, where whoever takes over that server could delete the lines about themselves. They go to a separate store that only adds lines. Nobody who runs our servers can erase one. Whoever takes over a server could still skip writing one, and Go deeper covers how that shows.

It's filed by secret, so one question about one password doesn't read everyone's records. It also keeps every save, and every change to a grant.

Reads now stop when the audit log does. We agreed to that at the start. Running copies carry on with the password they already have, and new ones wait. The log has a limit too: it shows who received a password, not what they did with it.

It answers our question, though. Marco read `payments/orders-db` in March. Nothing says he misused it, but he may still have it. So `maple-42` has to change, and 60 running copies of Checkout hold it in memory.

## Step 7: Get a new value to running copies {#refresh}

Priya saves a new password. But Checkout's copies read theirs when they started, some of them this morning. They'd hold `maple-42` until they restart.

> Think first: The password changes while Checkout is running. How does each copy find out?

| Option | Verdict |
|---|---|
| Ask the server on every customer request | Breaks: at peak that's {{ask_always}}, one for each customer request. Each needs the KMS, which takes only {{kms_limit}} from us. Every order would also wait on us |
| Push each change to the copies | Works at a cost: faster, but it holds a connection open to every copy, and a copy that missed the push must still ask |
| Ask again every few minutes | Our pick |

Asking again on a timer, instead of waiting to be told, is **polling**. At one ask every {{refresh_min}}, all our services together make only {{reads_per_s}}, as {{fig:ask-rates}} shows. Traffic isn't the hard part here.

{{figure: ask-rates}}

We don't want every team to write that timer. So next to each copy runs a small helper of ours, the agent. It fetches the copy's secrets, keeps them in memory, and asks again every {{refresh_min}}. Agents start at random moments, so they don't all ask at once.

Checkout asks its agent, on the same machine, each time it opens a database connection. So no copy needs a restart. The agent answers only its own copy, and carries that copy's token to us. So the grants and the log work as before.

The price is freshness. A copy can be {{refresh_min}} behind, and a service whose grant ends keeps its value until its agent next asks.

Each ask is also a record. That's {{audit_day}}, kept for {{audit_days}}. Nobody can search that from end to end, which is why the log is filed by secret.

Now try a change. The password changes at 10:00 in the Orders database. Until 10:05, some copies still log in with `maple-42`, and the database refuses them. Customers see failed orders.

## Step 8: Keep the old password working for a while {#two-logins}

The database switches in an instant, and the 60 copies switch one by one over {{refresh_min}}. In between, one side has the wrong password.

{{figure: one-login}}

> Think first: The database changes in an instant, and the copies over a few minutes. How do we change the password so that no login fails?

At night, fewer orders would fail, but we agreed on none. The way out is to let both passwords work until every copy has moved.

| Option | Verdict |
|---|---|
| Change the one login's password | Breaks: copies that haven't asked yet are refused, for up to {{refresh_min}} |
| Give one login two passwords for a while | Works at a cost: just as good, but only some databases can do it |
| Two logins that take turns | Our pick |

The Orders database keeps two logins for Checkout, `orders_a` and `orders_b`, with the same rights. Copies are using `orders_a`. A rotation worker, a small job of ours, does the rest.

It gives the idle login, `orders_b`, a new password, `cedar-77`, and logs in once to test it. It saves the pair as version 2 of the secret, and makes version 2 current. If the test fails, it stops there, and Checkout has noticed nothing.

Over the next {{refresh_min}}, each agent picks up version 2, and new connections use `orders_b`. Changing a password on purpose, while everything that uses it keeps working, is **rotation**.

{{figure: both-logins}}

When can `orders_a` go? The worker waits for three things.

1. At least {{overlap_min}} have passed.
2. Every running copy holds version 2.
3. The Orders database shows nobody connected as `orders_a`.

The second one catches a copy that holds `maple-42` but has no connection open right now. Its next login would fail. Each token names its copy, and each time an agent asks, it says which version it holds. So the server can keep a list, and the platform says which copies are still running.

If any of the three doesn't hold, the worker waits and raises an alert. Once all three hold, it sets `orders_a` to a password nobody keeps. Now `maple-42` is dead, in Marco's memory and in every old version of the code. Next time, the two logins swap roles.

Why {{overlap_min}}? A copy can hold version 1 for {{refresh_min}}, and Checkout closes each connection after {{conn_min}}. So a healthy copy has left within {{moved_min}}. The rest is slack for a slow one.

That wait is too long for a leak we know of, which Go deeper covers. And the worker holds a login that may change these two, so that one is guarded most of all.

One change is now several actions, in two systems. The worker can stop after any of them.

## Step 9: Survive a worker that stops halfway {#halfway}

Worker 1 makes up `cedar-77` for `orders_b`, and freezes. So the platform starts Worker 2, which makes up `birch-19` and sets that. Then Worker 1 wakes, and saves `cedar-77` as current.

{{figure: two-passwords}}

The database wants `birch-19`, and every copy of Checkout is told `cedar-77`.

> Think first: A worker stops partway through changing a password, and another takes over. How do we stop them ending with two different passwords?

A lock, which lets one worker in at a time, helps but isn't enough. A frozen worker's lock has to run out, or nobody could ever take over. Then a second worker starts, and the first one wakes up.

So write the new password down before using it, once. First, the worker saves version 2 as pending, encrypted like any other. Our database accepts it only if that secret has no pending version, and it checks and saves in one step.

```sql
-- the rule: at most one pending version for each secret
CREATE UNIQUE INDEX one_pending ON versions (secret) WHERE state = 'pending';

-- first: this is refused if the secret already has a pending version
INSERT INTO versions (secret, version, state, value, data_key)
VALUES ('payments/orders-db', 2, 'pending', :value, :data_key);

-- later, once orders_b is set and tested: all of this, or none of it
BEGIN;
UPDATE versions SET state = 'current'
WHERE secret = 'payments/orders-db' AND version = 2 AND state = 'pending';
-- if that changed no row, ROLLBACK and stop here
UPDATE versions SET state = 'old'
WHERE secret = 'payments/orders-db' AND version = 1;
UPDATE secrets SET current = 2 WHERE name = 'payments/orders-db';
COMMIT;
```

{{figure: one-pending}}

Worker 2 is refused, finds `cedar-77` waiting, and uses it too. When Worker 1 wakes, it sets `orders_b` to `cedar-77` again, and nothing changes. It tries to make version 2 current, finds that it's no longer pending, and stops.

Every action is now **idempotent**: doing it twice has the same result as doing it once. A new worker reads how far the change got, and carries on from there.

If the test login fails, the worker marks version 2 as abandoned and raises an alert. Then the next try can save a password of its own.

One danger is left: a worker that wakes up days later could undo a later change. So the platform kills any run after {{worker_limit_min}}, and the Orders database cuts off any statement that takes more than a few seconds. The next planned change to a secret starts only once this one has ended and that long has passed.

This trusts the platform to really stop a run, even on a machine it can't reach. And a leak can't wait for a change to end. Go deeper closes both gaps.

No worker sits through the {{overlap_min}} before the old login goes off. That's a due time saved in our database, and a new run picks it up.

Everything so far needs our servers to answer. What if they don't?

## Step 10: Keep running services alive when we're down {#outage}

It's 14:00, and our servers stop answering for {{outage_min}}. Every agent asks within {{refresh_min}}, and gets nothing back.

> Think first: Our servers don't answer for half an hour. What should each agent do with the password it's holding?

Dropping it after a few minutes sounds safe. But then our outage stops every service in the company. And it wouldn't keep a thief out: `cedar-77` opens the Orders database whether or not an agent forgets it. Only changing the password stops that.

So "no answer" and "no" are different. When nobody answers, the agent keeps the value it has, and asks again at its next turn. Checkout goes on opening connections, and customers notice nothing.

{{figure: no-answer}}

Only one answer makes an agent drop a value: "you have no grant for this". The last band in {{fig:no-answer}} shows it, for a service whose grant ended at 13:59. Its agent holds on until our servers are back to say no. Every other error counts as no answer. If our server is up but can't reach the KMS or the audit log, it says "try later", never "no grant".

This doesn't break step 6's rule. The agent only keeps what was already handed out, and recorded. Carrying on with less when something is down is **graceful degradation**.

A change that was under way waits too. No old login goes off meanwhile, because the worker needs our server to tell it that every copy has moved.

The cost is that a service whose grant has just ended keeps its password through the outage. And an agent that can't reach us for long needs an alert, since nothing else looks wrong.

The agent keeps values in memory only. So a copy that starts at 14:10 has nothing in it, and it waits.

## Step 11: Let new copies start when a zone fails {#new-copies}

Copies are replaced all day, by deploys and by new machines. In {{outage_min}}, {{starts_in_outage}} would start with nothing in memory, and wait for us.

> Think first: Running copies are safe. But copies start all day with nothing in memory. How do we keep them starting when a machine, or its whole building, fails?

| Option | Verdict |
|---|---|
| Let the agent save secrets on the machine's disk | Works at a cost: passwords then lie on every machine in the company, and a new machine's disk is empty anyway |
| Copy the secrets into each service's deploy files | Breaks: that's the password back in a file, where step 1 found it |
| Run our service in three zones | Our pick |

So our service must not hang on any one machine, or any one building. A zone is a group of data centers that fails on its own. We run secrets servers in three zones, behind a load balancer, which sends each request to a server that works.

More servers alone won't do. If the one database fails, they all have nothing to read. So the database becomes three copies too, one in each zone. One of them, the leader, takes every read and save, and a save counts only once two copies have it.

{{figure: three-zones}}

{{fig:three-zones}} loses the leader's zone. At least one of the two copies left has every save that counted, and that one takes over. That's **failover**. The old leader can't do harm if it comes back confused: a save needs two copies, and it has only itself.

Noticing the loss and taking over takes up to {{failover_s}}. An agent with nothing yet tries again after a short wait that grows, but never past {{retry_cap_s}}. So a new copy of Checkout waits {{start_wait_s}} at worst, inside the minute we agreed.

The KMS and the audit log run across the three zones too. Otherwise either one could still stop every read.

It costs three of everything, and each save waits for a second zone. It doesn't cover losing the whole region. Go deeper does.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Two flows run through it. The first is a copy of Checkout starting.

{{figure: flow-fetch}}

The second is the password changing on a normal day.

{{figure: flow-rotate}}

{{fig:stores}} shows what each part keeps. The last box is the point of the whole design: neither the master key nor a plain password is ever written to our disks.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: who reads, who starts services, what happens when we're down |
| 10 | Steps 1 to 3: one place, encrypted values, a key nobody can copy |
| 10 | Steps 4 to 6: who is asking, grants, the record |
| 12 | Steps 7 to 9: the agent, two logins, a worker that stops |
| 8 | Steps 10 and 11: our own outage, and three zones |

Don't open with arithmetic. The traffic is small, and one sentence says so. Three sums decide something: asking on every request, how long a new copy waits, and a whole region restarting.

Expect a push on one of these. Each is answered under Go deeper.

- A password is on a public site right now. What do you do?
- How do you change an outside company's API key, or a certificate?
- Someone can write to your database, or takes over your server. What can they get?
- What does the secrets manager log in with?
- A whole region restarts at once. What gives way first?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one password, and each problem it met added a part.

1. In the code: keep it in one place, by name.
2. In a stolen backup: encrypt it, with a data key that only the KMS can open.
3. Asked for by anyone: a token from the platform, and a grant for each name.
4. Read by someone who has left: a record saved before each read.
5. Changing under a running service: an agent that asks again, and two logins that take turns.
6. A worker that stops halfway: the new password saved first, and actions that can repeat.
7. Our own outage: agents keep what they have, and new copies are served from three zones.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach. Read them once the core makes sense.

### When a password has leaked {#leaked}

A planned change keeps the old password alive for {{overlap_min}}. If `maple-42` is on a public site right now, that's {{overlap_min}} of open door.

So the worker does the same actions with no wait. Once version 2 is current, it switches `orders_a` off, and closes every connection open on it. A stranger who is already in is thrown out as well.

Copies still holding version 1 are refused at their next login. They can't wait for their agent's next turn. So when a login is refused, Checkout tells its agent, and the agent asks us again at once.

{{figure: leak-login}}

Until that moment, all 60 copies were on `orders_a`. So an order in the middle of a database call fails, unless Checkout tries it again. Other orders pause for a moment. We break our promise on purpose: a leak is worse. An agent does this at most once every few seconds, to avoid a flood.

A planned change may already be under way. Say it's in its {{overlap_min}}, so both logins work and neither is idle. The leak doesn't wait: the worker ends that change, cancels its due time, and acts at once.

| What leaked | What the worker does |
|---|---|
| The old password, on `orders_a` | Switches `orders_a` off now |
| The current one, on `orders_b` | Gives `orders_a` a new password as version 3, makes that current, then switches `orders_b` off |

If version 2 is still pending, the worker finishes that change, with no wait.

An older run must not wake up and undo this. So every new change, planned or not, begins with two actions. It marks itself in our database as the one running. Then it closes every connection the worker's login has open at the Orders database.

A run always connects first, then checks that mark, and only then acts. So an older run finds its connection closed, or finds it has been replaced. Either way it stops, even if nobody killed it.

Then read the audit log for that secret. It says who else received that version, and when. The Orders database's own log says who logged in with it, and from where.

### API keys, certificates and one-hour logins {#other-secrets}

An outside company's API key is changed the same way, if they allow two live keys. Make the second, save it, wait until every copy has it, then cancel the first. If they allow only one, do as for a leak: change it, and let refused copies ask again at once.

A certificate is easier, because the new one is valid before the old one ends. Renew it when a third of its life is left, to leave time to notice a failed renewal.

Better still is a password that nobody keeps. For databases that allow it, the server can make a login on request, for one copy of Checkout, that ends by itself after an hour. A leaked one is soon useless.

It has a price. The Orders database must make and remove logins all day. And when we're down, logins run out, so running copies stop too. Make them last well past the longest outage you plan for.

### Someone who can write to our database, or runs our server {#swapped-rows}

A thief can't read our rows. But say someone can write to the table. They copy the payments row, scrambled as it is, under a name that Search may read. Then Search asks for `search/index-db`, and our own server opens the value for it.

{{figure: swapped-row}}

So the server ties each value to its place. When it encrypts, it also feeds in the secret's name and version. Decrypting works only if they're fed in again. The KMS does the same for the data key.

Now the copied row was made for `payments/orders-db`, and the server feeds in `search/index-db`. It won't open.

This doesn't stop someone who edits the grants themselves. For that, only the secrets server's own login may write that table. And each grant carries a signature the server makes with a key in the KMS, so a row slipped in by hand is ignored. A grant that was removed could be copied back from an old backup, with its good signature. So a signature is valid for only a week, and the server renews it while the grant stands.

Someone who takes over the server gets past all of that. They can open a secret and write no audit record, since the server writes those.

The KMS's own log gives them away. It's kept where our servers can't touch it, and each call names the secret and version, since the data key won't open without them. So we compare the two logs all day. A key opened with no audit record raises an alert. Now and then that's only a server that crashed.

Some things stay unseen: a password or data key already in the server's memory, and a false record that blames Checkout. After a break-in, we change every password that server could have held.

### Changing the master key {#master-change}

A master key is changed on a schedule, or when we fear for it. That doesn't mean encrypting every secret again.

Only the small data keys are encrypted by it. So for each row, the KMS opens the data key with the old master key, and encrypts it with the new one. The value isn't touched.

{{figure: rewrap}}

A background job does this. Both master keys can be used until the last row has moved, so reads carry on.

This doesn't help if a data key has leaked. The fix there is to change the password itself, which gets a new data key.

Deleting a master key can't be undone, and old backups still need it. So the KMS waits for weeks before a delete takes effect.

### What the secrets manager logs in with {#own-login}

Our servers need to reach their own database and the KMS. They can't fetch those passwords from themselves.

So they do what Checkout does. The platform gives them a token, which the database and the KMS both check. No stored password is involved.

{{figure: chain-ends}}

{{fig:chain-ends}} shows both chains. What keeps a password unreadable ends in the KMS's hardware. What proves who is asking ends in the platform. Those two are what we trust without a check.

So when everything starts from nothing, the KMS and the platform come first, then us, then everyone else. The platform can't keep its own secrets with us, or neither could start.

And if we're down, or the company login is, a person may still need a password. For the few most important ones, keep a sealed copy offline that takes two people to open, and change the password afterwards.

### Every copy starts at once {#all-at-once}

A region loses power, and every copy starts again within {{restart_s}}. That's {{restart_reads}}, against {{reads_per_s}} on a normal day.

{{figure: restart-reads}}

Our servers can take it. We run {{servers_per_zone}} in each of {{zones}}, and one takes {{server_reads}}. Even with a zone gone, the {{servers_left}} left take {{servers_left_reads}}.

The database's leader looks up a grant and a row for each read. That's {{restart_lookups}}, and we assume it takes {{leader_lookups}}. The note of which version each copy holds comes with an agent's next ask, up to {{refresh_min}} later. After that, the leader writes it only when it changes.

The KMS gives way first, because each read asks it to open a data key and it takes only {{kms_limit}}. But most of those reads repeat. The copies of Checkout all want the same version of the same secret.

So each server keeps an opened data key in memory for one minute. Now each server opens each secret's key once in the rush, which is {{restart_kms}} at most. The cost is what a thief finds in that server's memory: every key used in the last minute. On a normal day that can be half of them.

An agent that's turned away waits a random time, up to {{retry_cap_s}}, so they don't all come back together. The audit log gets a record for every read here too, so servers save records in batches, and each value waits for its batch.

### Losing the whole region {#second-region}

Three zones don't help if the region goes. So keep a copy of the database and the audit log in a second region. It runs a few seconds behind, because making every save wait for a far region would be slow.

The KMS's master key never leaves its region, so that copy would be unreadable there. When the server saves a data key, it encrypts it twice: once with each region's master key.

After a switch, the last few seconds of saves may be missing. Say version 2 was one of them. The second region then hands out version 1, `maple-42`, and that still works, since the old login lives for at least {{overlap_min}}. The worker doesn't switch an old login off until the second region has the new version too.

A grant removed in those seconds is back, so after a switch each owner checks that day's changes. And reads from those seconds have no record, which breaks step 6's rule. To keep that rule, save each record in both regions before answering. But then every read is slower, and stops when the link between the regions does.

A person decides to switch, not a program. If the first region is only cut off and not dead, two regions would both take saves, and disagree. Meanwhile running copies are fine: their agents keep what they have.

### Undoing a mistake {#mistakes}

**A wrong value.** Every version is kept for a while, so move "current" back to the one before, if that still works. Where we can test a secret, such as a database login, test it before making it current.

**A grant removed by mistake.** This one is worse: at a real "no", agents drop the value. So before a grant goes, the owner sees who used it in the last week, and has to confirm.

**A deleted secret.** Refuse reads at once, but keep the row for a week, since some service may still need it. Backups hold it for longer, and our server could still open them. So deleting a row never makes a password safe. Switching it off where it's used does, and that should come first.
