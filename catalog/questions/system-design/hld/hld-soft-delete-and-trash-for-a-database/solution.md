## The question {#question}

A work app keeps every team's projects and tasks in one shared database. People delete things, and some of those deletes are mistakes. So a deleted item goes to a trash, where its owner can restore it for {{window}}. After that, it's gone for good.

Design how items are deleted, hidden, restored and finally removed.

{{figure: question}}

We'll follow one team, Juno, and two people on it, Maya and Ben.

Here's a small puzzle to keep in mind. On Monday, Maya trashes one task, Old logo. On Wednesday, she trashes its whole project, Website, as {{fig:two-deletes}} shows. If she now restores Website, which tasks should come back?

{{figure: two-deletes@wednesday}}

Step 3 answers it.

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| What can people delete? | Tasks, and projects with all their tasks. A task's comments and files go with it. |
| How long does an item stay in the trash? | {{window}}, the same for every team. |
| Who can see it there, and restore it? | The person who deleted it, and the team's admins. Never another team. |
| Must a name be unique? | Project names are, within a team. Someone may reuse a deleted project's name right away. |
| How exact is the end of the window? | Restoring stops when it ends. The row may take a day more to leave the database. |
| How big can one delete be? | Most take a few rows. A few projects hold hundreds of thousands of tasks. |
| Is there search already? | Yes. It runs on a search index, which keeps its own copy of the tasks. |

So the design must do four things:

- Move a task, or a project with its tasks, to the trash.
- Show people their trash, and restore an item exactly as it was.
- Remove it for good once its window ends, with its files.
- Never show a trashed item in a list, a search or an export.

Lists should open as fast as with an empty trash, and a delete should answer at once, however big the project. We're not building undo for edits. A window each team chooses, and legal orders to keep data, come back in Go deeper.

## The numbers that matter {#numbers}

Most of this question is about being right, not about size. Three numbers still decide something.

- There are {{reads_per_trashed}} for each row trashed. So work done once, on the delete, is cheap. The same work on every read isn't.
- About {{trash_rows}} sit in the trash at any time, beside {{live_rows}} that are live. The trash is a small part of the table, so the average list isn't what slows down.
- One project, Import, holds {{import_tasks}}. That's too much for one click, and enough to bury one team's lists.

{{all-numbers}}

## Step 1: Put a task in the trash and bring it back {#one-mark}

Maya deletes Old logo on Monday. With a plain `DELETE`, the row is gone, and she has nothing to restore.

> Think first: Maya deletes a task and may want it back. What's the least we can do instead of removing the row?

Mark the row, and don't remove it. Each task gets a `deleted_at` column, which is empty while the task is live. Trashing Old logo writes the time there, and who did it. This is a **soft delete**: the row is marked as deleted, and stays where it is.

```sql
-- Maya trashes Old logo, task 41
UPDATE tasks SET deleted_at = now(), deleted_by = 'maya' WHERE id = 41;

-- Juno's home page
SELECT id, title FROM tasks
WHERE team_id = 'juno' AND deleted_at IS NULL
ORDER BY created_at DESC LIMIT 50;
```

A normal list asks for rows where `deleted_at` is empty. The trash page asks for the others. A restore empties both columns again.

{{figure: one-row}}

The row never left, so nothing has to be rebuilt. Its comments and links still point to it.

| Option | Verdict |
|---|---|
| Delete the row, and get it back from a backup | Breaks: a backup is a copy of the whole database at one moment, so one row means loading all of it somewhere |
| Move the row to a trash table | Works at a cost: every table needs a twin that changes with it, and a restore must put the row back |
| Mark the row, and leave it where it is | Our pick |

The cost: every query that lists tasks must now remember to skip the marked ones.

## Step 2: Hide trashed tasks when a query forgets {#forgotten-filter}

Someone writes a weekly export and forgets the filter. Old logo turns up in a file that Juno sends to its client.

> Think first: Every query must skip marked rows, and someone will forget. How do we make forgetting harmless?

Take the choice away. In the database, we make a **database view** called `live_tasks`. A view is a saved query that is read like a table, and this one holds only the unmarked rows. Then we take away the app's rights on the table, with `REVOKE`, and give it the view, with `GRANT`.

```sql
CREATE VIEW live_tasks AS
SELECT * FROM tasks WHERE deleted_at IS NULL
WITH CHECK OPTION;   -- refuse a write that would leave the view

REVOKE ALL ON tasks FROM app;
GRANT SELECT, INSERT, UPDATE ON live_tasks TO app;
```

Projects get a view of their own, `live_projects`. The app logs in to the database as `app`, which can use the views, and has no rights on the tables under them.

So a query that forgets the filter can't see Old logo. A query that names the table fails the first time it runs.

{{figure: export-leak}}

The app can't run a plain `DELETE` any more. It can't set a mark either, because the view refuses a write that would hide the row.

One small trash service does those jobs, with a login that can touch the table. Only this service trashes, restores and shows the trash. On every call it checks the team, and that the person may do this.

| Option | Verdict |
|---|---|
| Add the filter in the app's data library | Works at a cost: handwritten SQL, reports and other services go around it |
| Row-level security, a rule the database checks on each row | Works at a cost: as safe as a view, but the table's owner skips it unless told not to |
| A view of live rows, and no rights on the table | Our pick |

The cost is a second login, and a small service. If it's down, nobody can delete or restore, and people see an error when they try. Lists keep working.

So far the trash holds single tasks. Projects have tasks inside them.

## Step 3: Trash a project with its tasks {#whole-project}

On Wednesday, Maya trashes Website. If we mark only the project, its tasks still show in My tasks, a list that cuts across projects. If we mark them all, restoring "every marked task in Website" brings Old logo back too.

> Think first: Maya trashed Old logo on Monday and all of Website on Wednesday. When she restores Website, how do we know which tasks come back?

Give every delete a record of its own. A trash entry says what was deleted, by whom, and when its window ends. Every row that the delete marks carries the entry's number. All of it is one transaction: either every change is saved, or none is.

```sql
BEGIN;
UPDATE projects SET deleted_at = now(), entry_id = 2
WHERE id = 7 AND deleted_at IS NULL;   -- no row changed? ROLLBACK, and stop

INSERT INTO trash_entries (id, team_id, item, deleted_by, ends_at)
VALUES (2, 'juno', 'project 7', 'maya', now() + INTERVAL '30 days');

UPDATE tasks SET deleted_at = now(), entry_id = 2
WHERE project_id = 7 AND deleted_at IS NULL;
COMMIT;
```

A delete that takes the rows inside along with it is called a **cascade**. Who did it now lives on the entry, not on each row.

{{figure: two-deletes@entries}}

Old logo was marked on Monday, so Wednesday's delete skips it, and it keeps its 1. Restoring entry 2 clears only the marks that say 2.

{{figure: two-deletes@whole-project}}

That answers the puzzle. Three tasks come back with the project, and Old logo stays in the trash.

The trash page now lists entries, so a project is one line there.

What if she restores Old logo while Website is still in the trash? It would land in a project nobody can open, so we ask her to restore Website first. The service locks the project's row as it looks. Anyone else who wants to change that row must wait, so nobody can trash the project in between.

If two people trash Website at once, the second waits. Then its first update changes no row, so the service undoes the transaction, and no second entry is written. A click that is sent twice ends the same way.

The cost is that a delete now writes one row for each task. They're saved together, and nobody else can change them until the last one is written. For Website, that's four rows with the project. Some projects are far bigger.

## Step 4: Trash a very large project {#big-project}

On Thursday, Ben trashes Import, a project he loaded from the wrong file. Marking its {{import_tasks}} in one transaction takes about {{one_go}}. The app gives up after {{request_timeout}}, and the whole delete is undone. He tries again, and it fails again.

> Think first: Marking all of Import takes {{one_go}}, and the app gives up after {{request_timeout}}. How can the delete still look instant and complete?

Let the project's own mark be the switch. A task is live only if it has no mark, and its project has none either. The view can check both, so no other query changes.

```sql
CREATE OR REPLACE VIEW live_tasks AS
SELECT * FROM tasks t
WHERE t.deleted_at IS NULL
  AND NOT EXISTS (SELECT 1 FROM projects p
                  WHERE p.id = t.project_id AND p.deleted_at IS NOT NULL)
WITH CHECK OPTION;
```

The app edits tasks through this view too. Many databases refuse writes through a view that joins two tables, so we use `NOT EXISTS` and not a join.

Ben's click marks one row, the project, and writes the entry. Every task in Import disappears in that instant. Then a **background job** marks the tasks: work that runs behind the app, after Ben has his answer. We call it the trash worker.

{{figure: switch}}

A restore runs the other way round. The worker clears the tasks first, and the project last. So Import comes back whole, and nobody ever sees it half full.

| Option | Verdict |
|---|---|
| Let the click wait longer | Breaks: nobody can change a task in Import until the end, and a bigger project comes along |
| Mark the tasks in batches, and the project last | Breaks: for a while, half of Import's tasks show and half don't |
| Mark the project at once, and its tasks after | Our pick |

The worker needs no separate queue. Each entry gets a `state` column that says what is under way: trashing, trashed or restoring. The worker looks every second for entries that aren't finished.

It changes {{batch_rows}} at a time, and each batch is a short transaction of its own. A batch first locks the entry, then checks its state, then does its rows.

Three things can go wrong:

- The worker dies. Its open batch is undone, the finished ones stay, and another worker carries on.
- The worker hangs. The database ends any batch that runs past {{request_timeout}}, which frees the lock.
- Ben restores halfway through. The state becomes restoring. The next batch sees that, so the marking stops and the clearing starts.

A delete that fits in one batch, like Website, is still done in the click. Its entry is written as trashed from the start.

It costs a little on each read, which now looks up the task's project by its id. And a big restore takes a while. The trash page says "Restoring", and the project appears at the end.

But the project's mark hides every task by itself. So why does the worker mark each one?

## Step 5: Keep lists fast with a full trash {#long-list}

Juno's home page shows its newest {{page_size}}. Import's tasks are the newest, and they're all in the trash. So the database steps over every one of them to reach the live ones.

At {{import_tasks}}, that takes about {{walk_time}}, on every page load. That assumes a busy database, reading the index from disk. In memory it's faster, but still wasted work.

> Think first: The newest {{import_tasks}} at Juno are all in the trash. How does the home page find the newest live ones without reading past them?

> Know first: an index is a sorted list that the database keeps beside the table. To find Juno's newest tasks, it goes to Juno's part of the list and reads from the top.

Our index is sorted by team, then newest first, and trashed tasks are in it too. So build it over live rows only. An index that holds only the rows that pass a condition is a **partial index**.

```sql
CREATE INDEX live_newest ON tasks (team_id, created_at DESC)
WHERE deleted_at IS NULL;
```

{{figure: newest-first}}

When the worker marks a task, the task leaves this index. Once Import is done, the newest live tasks are the first entries, and a full trash changes nothing.

That's why each task needs a mark of its own. An index can only test its own row, so it can't see the project's mark.

Every query gets this for free, because the view always carries the same condition.

| Option | Verdict |
|---|---|
| Put the mark in the index, ahead of the date | Works at a cost: just as fast for lists, but the index carries the whole trash too |
| Index the live rows only | Our pick |

On average, the trash is only about {{trash_share}} of the table, so a typical list steps over a few rows. The trouble is one team, just after one big delete.

The cost lands on the delete, which now updates indexes as well. That's the right side, with {{reads_per_trashed}} for each row trashed. And for a while, Juno's lists are slower: until the worker is through Import, and the database has cleared the old index entries. They're never wrong, because the project's mark hides those tasks.

A big restore slows them too. Its tasks go back into the index first, and the project only shows at the end.

Lists now skip the trash. But a name in the trash still gets in the way.

## Step 6: Let a new project take the old name {#same-name}

On Thursday, Maya starts a new project called Website. The app says the name is taken. But the only Website is in the trash.

> Think first: Maya can't create a project called Website, because one in the trash still has the name. What do we change?

Names are kept apart by a **unique index**: an index that refuses a second equal entry. Ours covers every project, trashed ones too. Give it the same condition as the list's index.

```sql
CREATE UNIQUE INDEX live_names ON projects (team_id, name)
WHERE deleted_at IS NULL;
```

{{figure: names}}

Trashing Website takes its name out of the index, so a new Website goes in. Two live projects still can't share a name. The trash may hold several old Websites.

| Option | Verdict |
|---|---|
| Rename the project as it goes to the trash | Works at a cost: the trash page and the restore must both undo the new name |
| Make the name and `deleted_at` unique together | Breaks: `deleted_at` is empty on every live project, and in most databases two empty values don't count as equal, so two live Websites get in |
| A unique index over live rows only | Our pick |

Checking for the name in the app instead breaks too. Two people can check at the same moment, both find the name free, and both create a Website.

The cost is that a project in the trash no longer owns its name.

## Step 7: Restore a project whose name was taken {#restore-clash}

On Friday, Maya restores the old Website. The new one has the name, and the unique index refuses.

> Think first: The old Website is in the trash, and a new one is live. Maya clicks Restore on the old one. What should happen?

Let the index decide, then ask the person. The service tries the restore. If the name is free, it's done. If not, Maya picks another.

{{figure: name-taken}}

We never look first and then restore, because the name could go in between. The index checks and writes in one step.

| Option | Verdict |
|---|---|
| Refuse until the new Website is renamed | Works at a cost: the new one may belong to someone else, and the window keeps running |
| Put the old one back, and trash the new one | Breaks: a restore would take away live work |
| Offer the old one a new name | Our pick |

A big project needs one more rule. Its own mark comes off last, long after the click, and only then does the index check the name. So we also look at the name when Ben clicks, and he hears of a clash at once. We save the name he picks on the entry.

That look is only a courtesy. The index still decides at the end.

If someone took the name meanwhile, the worker restores the project as Import (restored). It adds a number if that's taken too, and tells Ben.

The cost is a project that may come back under a new name. Links still work, because they use its id.

Things now go into the trash and come back. Nothing leaves it for good.

## Step 8: Remove items when their time is up {#purge}

After {{window}}, an item must go for real. Old logo's time ends on 1 July. And as many rows must leave the trash each day as enter it.

> Think first: Each day about {{trashed_per_day}} reach the end of their window. How do we remove them without getting in the way of everyone else?

Only now do we really remove a row. That's a **hard delete**. A purge worker looks for entries past the end of their window, and deletes their rows {{batch_rows}} at a time, all day long.

Rows inside go first: the comments, then the tasks, then the project, and the entry last. While the entry is there, a worker that starts again knows there's work left. The database refuses to remove a project that still has a task in it. So the worker finds a project's tasks by their project, not only by the entry's number.

Due entries take turns, one batch each. Each entry keeps the time of its last batch, or of its window's end if it has had none. The worker picks the oldest of those times.

{{fig:purge-turns}} shows a big project that comes due with two single tasks. They wait for one batch, not for the whole project.

{{figure: purge-turns}}

| Option | Verdict |
|---|---|
| One big `DELETE` each night | Works at a cost: one long transaction, and a failure near the end undoes all of it |
| Keep the trash in a partition for each day, and drop the oldest | Works at a cost: the drop is nearly free, but each delete and restore must move its rows |
| Small batches, all day | Our pick |

The trash page hides an entry the moment its window ends, even if its rows leave a little later. That's the cost: a row can outlive its window by a few minutes, or longer after an outage. We promise {{purge_within}}, and raise an alarm when the oldest entry still waiting gets close to that.

Now someone can click Restore just as the purge worker arrives.

## Step 9: Settle a restore in the last second {#last-second}

Import's window ends on 4 July at 14:00. Ben clicks Restore a second before. The purge worker starts a second after, while his restore is still running. One clears marks, the other deletes rows, and Import comes back with holes in it.

{{figure: holes@both-run}}

> Think first: Ben restores Import in the last second, just as the purge worker starts on it. How do we make sure he gets all of it or none?

One of them must win the whole entry before either touches a row. The entry already has a state. So each side first claims the entry: it writes its own state there, with a single update.

```sql
-- Ben's restore
UPDATE trash_entries SET state = 'restoring'
WHERE id = 3 AND state IN ('trashing', 'trashed') AND ends_at > now();

-- the purge worker
UPDATE trash_entries SET state = 'purging'
WHERE id = 3 AND state = 'trashed' AND ends_at <= now();
```

This is a **compare-and-set**: one update that changes a value only if it's still what you expect. The database runs two updates of one row one after the other. The first changes the state. The second finds it changed, updates nothing, and stops.

{{figure: holes@last-second}}

So Ben's restore wins here, and the purge worker moves on. Reading the state first and then acting wouldn't do. Both could read "trashed" before either one writes.

Both updates use the database's clock, because the clocks of two servers can differ by seconds. A server with a wrong clock can't let Ben in late, or start the purge early. The clock says who may start. The state keeps the other side out until it's done.

{{figure: entry-states}}

Once an entry is purging, there's no way back. A purge worker can die there, though. So the worker looks for entries already purging, as well as those newly due, and carries on. Each batch still locks its entry first, so two workers never do the same batch.

If a restore is refused over a name, and the window ends while Maya picks another, it's too late. We say so, rather than hold the purge for her.

The cost is a rule with no exceptions. Every way out of the trash claims the entry first. A job that skips the claim brings the holes back.

The database is now right at every moment. But some of what we know about Old logo isn't in the database.

## Step 10: Keep trashed items out of search {#search}

Go back to Monday. Maya trashed Old logo, then searched for "logo", and there it was. Search runs on its own copy of the tasks, and the view can't guard a copy.

> Think first: Search keeps its own copy of the tasks, a little behind. How do we make sure it never shows a trashed one?

Two parts do it. First, search returns only ids, and the app loads those rows through `live_tasks`. A trashed task has no row there, so it never shows, however old the copy is.

{{figure: search-ids}}

Second, the copy has to catch up. The database already writes every change to a log, a list of changes in order. A copier reads that log and updates the search index. A marked task leaves it, and a restored one goes back in.

Reading the database's log to keep a copy up to date is **change data capture**. If the copier stops, it picks up later from the same place in the log. So a change can come late, but it isn't skipped.

For that, the database must keep the log until the copier has read it. We raise an alarm when the copier falls behind. After {{log_wait}} the database drops what it kept, before its disk fills, and we rebuild the search index from the live rows.

| Option | Verdict |
|---|---|
| The trash service updates search after each delete | Breaks: if it stops between the two writes, search is wrong until someone notices |
| Trust the copier alone | Breaks: it runs a moment behind, and Old logo shows in that moment |
| Load results through the view, and let the copier catch up | Our pick |

This has two costs. A search page can come up short, so the app asks for more ids, up to a limit. Just after Import goes, a page can even be empty until the copier catches up. And a restored task is missing from search for a few seconds, or longer if the copier is down.

One copy is left, and it's the biggest. Old logo had a picture attached.

## Step 11: Delete the files too {#files}

On 1 July, Old logo's row goes. Its picture, logo.png, is in file storage, outside the database. Nothing points to it any more, and it stays forever.

> Think first: The purge has to remove Old logo's row and its picture in file storage, and can crash at any point. Which goes first?

The file's name is in a row of its own, in an `attachments` table, under the task. That row is our only note of where the file is, so it goes after the file. For each batch, the purge worker reads the file names, deletes the files, and only then deletes the rows.

{{figure: file-first}}

If it stops in between, the rows are still there. The entry still says purging, so the next worker starts that batch again. If a file is gone already, deleting it counts as done. That makes the step **idempotent**: safe to do again, with the same result.

Deleting a file before its row is safe only because of step 9: nobody can restore an entry once it's purging.

| Option | Verdict |
|---|---|
| Delete the rows, then the files | Breaks: a crash in between leaves files that no row names |
| Look through storage for files no row names | Works at a cost: it reads the whole list of files, so it suits a monthly check |
| Delete the files, then the rows | Our pick |

The backups still hold the row, and we keep each one for {{backup_days}}. So while purging is on time, Old logo is out of our last copy within {{gone_after}} of the day Maya trashed it. That's the number to promise people.

{{figure: old-logo-life}}

Two more things can hold on to Old logo. File storage can keep old versions of a deleted file. And the copy of the database's log that we keep beside the backups still has its row. Neither may be kept longer than a backup, or that promise is false.

The cost: if file storage is down, purging waits, and the trash grows until it's back. Nobody sees it in the app, because those entries have already left the trash page. But the promise slips, and the alarm from step 8 tells us.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. Two follow an ordinary project, Summer sale. The last is Old logo's final day.

{{figure: flow-trash}}

{{figure: flow-restore}}

{{figure: flow-purge}}

The trash adds one table, and two columns to each table that people list.

{{figure: stores}}

## In the interview {#interview}

Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: what can be deleted, how long it stays, names, the biggest project |
| 6 | Steps 1 and 2: the mark, and the view that guards it |
| 12 | Steps 3 and 4: an entry for each delete, and the big project |
| 10 | Steps 5 to 7: live indexes, reused names, and a restore that clashes |
| 7 | Steps 8 and 9: the purge, and the last second |
| 5 | Steps 10 and 11: search and files |

Draw Old logo and Website early, because most people get that restore wrong. Then expect a push on one of these. Each is answered under Go deeper.

- Why not a separate trash table?
- Which rows need a mark at all?
- What if someone adds a task while its project is being trashed?
- What does a copy of the database show just after a delete?
- What comes back when you restore a backup?

What each level should show:

{{levels}}

## Recap {#recap}

Here's each place an item got stuck, and what freed it.

1. A delete that can be undone: mark the row.
2. A query that forgets: a view of live rows, and no rights on the table.
3. An older delete inside a project: an entry for each delete.
4. A project too big for one click: its own mark first, its tasks after.
5. Lists buried under the trash, and names held by it: indexes over live rows.
6. A name that was taken: let the index refuse, then offer another.
7. The end of the window: small batches, all day.
8. A restore against the purge: one claim on the entry.
9. Search: ids from the copy, rows from the view.
10. Files: the file first, the row last.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These go past what most interviews reach.

### A trash table instead of a mark {#other-table}

The other common design moves the row to `trash_tasks`. A restore moves it back.

{{figure: move-or-mark}}

It has real strengths. The main table holds only live rows, so no query can forget a filter, and no index needs a condition.

It pays for them on every delete and restore. Comments that point to the task must move with it, or point at nothing. Import's tasks are written again in full, each way. And a column added to `tasks` must be added to `trash_tasks` the same day, or a restore loses it.

Pick moving when few tables link to the row. Pick marking when items have a lot hanging from them, as projects and tasks do.

### Which rows need a mark? {#who-is-marked}

A row needs a mark if anything lists it on its own, as projects and tasks are. Comments are only ever read through their task, so when the task is hidden, they are too.

A page of recent comments would change that. It would have to check each comment's task through `live_tasks`.

Other links to a trashed task need a decision each:

- A live task depends on a trashed one. Keep the link, and show "a deleted task". If it's restored, the link works again.
- A project shows its task count. Count through the view, or change a stored count in the same transaction as the marks.
- A download link was given out before the delete. Links work for a few minutes only, and each new one checks the task through the view.

### A task added while its project is trashed {#late-task}

Ben adds a task, Footer, at the moment Maya trashes Website. Usually one of them is first. If Maya is, the view's check finds a marked project, and refuses Footer.

But the check can't see a change that isn't saved yet. So now and then both go through.

{{figure: slips-in}}

Footer now has no mark and no entry number. Nobody sees it, because the view also checks the project. If Maya restores Website, Footer shows up, as Ben wanted.

If nobody restores it, the purge must still remove Footer. That's why step 8 finds a project's tasks by project. A foreign key from tasks to projects is the safety net. The database refuses to delete a project that still has a task, so the worker looks again.

### Databases without partial indexes {#no-condition}

Some databases, such as MySQL, have no index with a condition. We can do without.

For names, add a column that holds the project's name while it's live, and is empty in the trash. Put a unique index on the team and that column. Empty values don't count as equal there, so the trash can hold any number of old Websites. The database can work the column out from `deleted_at` by itself.

For lists, put the mark in the index ahead of the date: team, then live or not, then newest. Then Juno's live tasks are side by side, and the page reads only those. It costs some space, as the index carries the trash too.

Some stores can expire a record by themselves after a set time. But that can't take its files or its children along, or wait for a restore that's under way. So the purge worker stays.

### Read copies, caches and a failover {#replicas}

A busy database often has **read replicas**: copies that answer reads, a little behind the main one. Just after Maya trashes Old logo, a copy still lists it, to her and to her whole team. We promised never.

{{figure: behind-copy}}

Sending only Maya's reads to the main database would fix her screen, and nobody else's. Instead, the delete waits until every copy has applied the change, and not only received it. Deletes are rare, so a slow one is affordable.

A copy can also be slow, or cut off while some app server still reads from it. So each copy watches its own delay. Once it's {{copy_wait}} behind, or has heard nothing for that long, it refuses reads until it has caught up. If a copy still hasn't confirmed just after that, it has stopped itself, and the delete can answer.

A cache has the same problem. So never cache the list of what's live. Take ids and versions from the view, and cache only each task's contents, under its id and version. Then nothing asks for an old cached copy.

A failover can bring items back. If the main database dies and its standby missed the last second, deletes from that second are undone. Worse, a purge may have deleted files whose rows are now back.

So a standby must confirm each write before we answer. Keep two, and let either one confirm. If the main database dies, the one that is further ahead takes over, and nothing we confirmed is lost. Writes take a little longer, and if both standbys are down, they wait.

### Delete forever, other windows and holds {#forever}

All three change when an entry's window ends, or whether its purge may start.

**Delete forever** sets the entry's end to now. The entry leaves the trash page, and the purge worker takes it from there. Emptying the trash does that to every entry. If Import is still being marked, the purge waits for that to finish.

A project deleted forever may hold a task with an older entry of its own, as Website holds Old logo. The task can't live without its project, so it goes too, with its entry. The page warns Maya that it will.

**Another window for a team** is a setting, read when the entry is written. So a change applies only to new deletes.

A shorter window has a catch. Website could now end before Old logo, which went in earlier with more time. So a project's entry never ends before the entries of the tasks inside it.

A **legal hold** is an order to keep a team's data, whatever its deletes say. The purge worker's claim also checks for a hold, under a lock on the team's row, so the two can't cross. What was already purging when the hold came can't be saved. People still see their items leave the trash on time.

### Purged rows that come back with a backup {#backup-restore}

Suppose the database is lost, and we load a backup from ten days ago. Every row purged since then is back, and its entry with it. Everything trashed since then is live again. And everything restored since then is back in the trash.

That last one is the danger. In the backup, a project that someone restored last week is still in the trash, and its window may have ended. A purge worker would remove it, and its files, while people are working in it.

So the purge workers stay stopped. First we replay the log that we keep beside the backups. That brings back nearly every change since, restores and deletes included. Then the workers can start.

If the log is lost too, we can't tell a restored item from a purged one. So every entry that isn't purging yet gets a full new window, and people can restore their items again. This has a price. Items we had purged show in the trash again, without their files, and leave later than we promised.

Delete forever needs one more thing, because nothing in the backup says that someone asked. So each such request is also written to a small list kept elsewhere, before the page says it's done. We apply that list before the workers start, and before anyone gets in.

### Adding the trash to a running app {#adding-it}

The app is live, and runs a plain `DELETE` today. Add the trash in an order that is safe at every point.

1. Add the empty columns and the entries table. Nothing uses them yet.
2. Build the new indexes without locking the tables. Keep the old ones for now.
3. Create the views, and move every read and edit to them, search results too. No row is marked, so nothing looks different.
4. Log every query that still touches the tables, for a week or more, and move those too.
5. Take away the app's rights on the tables, except what a delete needs.
6. Drop the unique index over every project. Start the trash service and its workers, and send deletes to it. Then take away the last of the app's rights.

The reads move before the first row is marked. Otherwise, a list that hasn't moved would show trashed tasks.

Then watch two things: the oldest entry still waiting for the purge, and any entry stuck in trashing, restoring or purging. A stuck one means a worker is failing.
