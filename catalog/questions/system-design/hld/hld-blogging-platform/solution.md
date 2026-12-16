## The question {#question}

A writing platform lets writers publish articles with photos, and readers subscribe to the authors they like. Each post has its own web address that search engines can find.

A post must appear the moment its writer presses publish, and a popular one may draw thousands of readers at once. Design how a draft is saved and published, how a post loads fast, how comments and subscriptions are stored, and how an author edits or removes a post.

{{figure: question}}

Here's one problem to keep in mind. Thousands are reading Noor's post, "Sourdough at altitude".

At 9:05 she spots "two cups of salt" and changes it to teaspoons. A minute later Theo, one of her readers, reloads the page, as {{fig:noor-morning}} shows. What must happen for him to see teaspoons, with the page still loading fast? Step 7 answers it.

{{figure: noor-morning@problem}}

## What we're building {#scope}

Ask before you design.

| You ask | They say |
|---|---|
| How many posts, and how many reads? | About {{posts_per_day}}, and {{daily_reads}}. At its busiest, one post shared widely draws {{viral_reads}}. |
| What does "appear immediately" mean? | The moment the writer sees "published", the address works for them, and for everyone within seconds. Edits too. |
| What does subscribing give a reader? | An email when the author publishes, and a page of new posts from the authors they follow. |
| Can an author change a post after publishing? | Yes, edit it or remove it. Readers should see the change within seconds, and the address never changes. |
| How do comments work? | Any signed-in reader can comment, with one level of replies. The author can delete comments on their posts. |
| Paid subscriptions, or custom domains, where a blog lives at an address the author owns? | Not now. |

So we're building four things:

- drafts, saved as writers type, then published
- a lasting address for each post, that search engines can read
- a post and its photos, served fast to thousands at once
- subscriptions and comments

Every change must reach every reader within seconds: a publish, an edit or a removal. And a draft must never be lost, nor quietly overwritten.

We'll follow one post all the way. Noor bakes bread in the mountains and writes about it. Theo reads her from another continent. Ines, our biggest author, comes in when we email subscribers.

Recommendations and search inside the platform are out too. Search comes back in Go deeper.

## Step 1: Save a draft and publish it {#first-post}

Noor writes her post over two evenings, then presses publish, and Theo reads it.

> Think first: What's the least we need to save Noor's draft, publish it, and show it to Theo?

One app server, a machine that runs our code, and one database, which keeps our data in tables of rows. The posts table has one row per post.

A row holds the post's id, author, title, status and times. It also holds two bodies: the draft body Noor is typing, and the published body readers see.

{{figure: posts-table}}

While Noor types, the editor saves the draft body every few seconds. If her laptop dies, she loses those seconds at most. The draft lives with us, not only in her browser, so she can carry on from her phone.

Publishing is one SQL statement, a single command the database runs whole.

```sql
-- Noor presses publish
UPDATE posts
SET body = draft_body,
    status = 'published',
    published_at = now()   -- the database's clock sets the time
WHERE id = :post_id;
```

When Theo opens the post, the server reads the published body and renders it. **Rendering** means filling a page template with the title and body, to make the HTML a browser shows. The template is the page's layout with blanks. HTML is the text a browser draws as a page.

Two bodies matter once the post is live. Noor will keep editing it, and with one body each half-typed sentence would reach readers. With two, readers see only what she chose to publish.

A year of posts' text is {{text_year_bytes}}, held twice, once per body. So the database grows by {{text_db_year_bytes}} a year.

One database holds about {{text_fits_years}} of that, and Go deeper shows how we split it then. Photos are far bigger, and get their own step.

The cost: every read renders the page again. That's fine for a small site, where reads are few. A nearer problem comes first: Noor writes on her laptop and on her phone, and both save the same draft.

## Step 2: Keep two devices from overwriting a draft {#two-tabs}

Noor adds a paragraph on her laptop. Her phone, still open on the older draft, saves a minute later. The phone's copy has no paragraph, so the paragraph is gone. {{fig:two-saves}} shows the two saves.

> Think first: Noor's laptop and phone both save the same draft. How do we stop the phone's old copy wiping the laptop's new paragraph?

{{figure: two-saves}}

| Option | Verdict |
|---|---|
| The last save wins | Breaks: the phone's old copy wipes the paragraph, and nobody is told |
| Lock the draft while one device has it open | Works at a cost: a phone left open on a table locks Noor out of her laptop until the lock runs out |
| Save only if the version still matches | Our pick |

Give each row a version number. When the editor loads the draft, it remembers the version. A save sends that version back, and the database changes the row only if it still has it.

```sql
-- the editor opened version 7
UPDATE posts
SET draft_body = :text, version = version + 1
WHERE id = :post_id AND version = 7;
-- one row changed: saved as version 8
-- no row changed: someone saved first
```

The laptop saves first, and the row moves to version 8. The phone's save still names 7, so no row matches, and nothing changes. The editor tells Noor the draft changed elsewhere, and shows her both copies to choose from.

This is **optimistic locking**: a save goes through only if the row is still the version it started from. Nothing is locked while Noor types.

The check and the write must be one statement. If the server read the row, compared, then wrote, the laptop could save in between. Both saves would pass, and one would be lost.

Publish and update send the version too. So Noor always publishes the draft she's looking at, never one a stale tab missed.

Noor pays for this now and then, when she must choose between two copies. But a clash is shown, never lost. With the draft safe, the post needs an address readers can use.

## Step 3: Give each post an address search engines read {#post-address}

So far, a post is known only by its id, a number that tells people and search engines nothing. Each post needs an address that people can read, and that search engines can find and list.

> Think first: What address should Noor's post have, so people can read it and search engines find it?

The address is the author's name and a **slug**: the title in small letters, with hyphens. Noor's post lives at blog.example/noor/sourdough-at-altitude. Her own page, blog.example/noor, lists her posts.

{{figure: address@slug}}

Two posts can share a title. So a slugs table holds every slug a post has had, with a unique index on author and slug. An index is a sorted list the database keeps beside a table, for fast lookups. A unique one also refuses a second row with the same values.

{{figure: address@clash}}

If Noor publishes a second "Sourdough at altitude", its insert is refused. We add -2 to the slug and try again.

Checking that the slug is free, then inserting, isn't safe: two publishes at once could both find it free. The unique index makes the check and the insert one step, so only one wins.

| Option | Verdict |
|---|---|
| The post's id as its address | Works at a cost: it tells people and search engines nothing |
| Build the page in the browser with scripts | Works at a cost: a search engine may see an empty page, or list it late |
| Author and slug, sent as full HTML | Our pick |

A search engine reads pages with a crawler, a program that fetches pages and follows their links. Our server sends the whole page as HTML. The title and a short summary go in its head, the part of the page a browser doesn't draw.

So the crawler reads the post without running any scripts. A sitemap, a file that lists every address on the site, tells crawlers what exists.

The slug is fixed at first publish. If Noor changes the title later, the address stays. A slug that followed the title would break every shared link and search result.

If she changes the slug herself, the old row stays in the slugs table. Its address answers with a 301 that points to the new one. A 301 is a status code, the number a server sends with each answer, and it means "moved for good". Search engines then move the listing over.

The price is that a slug is chosen once, and changing it means keeping the old one as a redirect for good. Text and address are settled, so we turn to the post's photos.

## Step 4: Keep the photos out of the database {#images}

Each post carries a few photos, and their bytes dwarf the text.

> Think first: A year of photos is {{image_year_bytes}}. Where do they live, and how do they get there?

One database is comfortable with about {{db_comfort_bytes}}. A year of photos is {{image_year_bytes}}, about a hundred times that, as {{fig:image-bytes}} shows. And every read would pull those bytes through the database.

{{figure: image-bytes}}

| Option | Verdict |
|---|---|
| Store photos in the posts table | Breaks: {{image_year_bytes}} a year, and every read pulls them through the database |
| Files on the app server's disk | Breaks: a second app server doesn't have them, and a dead disk loses them |
| Object storage, uploaded straight from the browser | Our pick |

Keep photos in **object storage**, such as S3: a store of files by name, cheap per byte, with no size limit we'll reach.

The photo shouldn't pass through our server, since a big upload would tie one up for its whole length.

Instead, Noor's browser asks our server for a signed upload address. That's a link stamped with our server's signature, which storage checks. It lets the browser put one file in one place, for a few minutes. The browser then uploads the photo straight to storage.

{{figure: image-upload}}

A resize worker takes it from there. A worker is a program that does work in the background, apart from the requests people wait on. It hashes the photo's bytes: it turns them into a short code that changes if any byte changes. Then it makes a few smaller sizes, for phones.

It saves them under a name made of the post's id and that hash, and records the name. The editor puts that name in the post's body. So a name always means the same picture, and a new picture gets a new name. That will matter once copies of photos live far from us.

One thing piles up: a photo uploaded but never used stays in storage. A cleanup program runs once a day and removes photos left unused for a week. Photos are off our servers now, yet every read still renders the same page again.

## Step 5: Render each post once, not on every read {#render-once}

On Tuesday morning, Noor's post is shared widely.

> Think first: Every reader of Noor's post gets the same page. Must we build it for each of them?

At its busiest, the post gets {{viral_reads}}. One app server renders {{server_renders}}, and we run servers at half that, to leave room for bursts. So this one post needs {{render_servers}}, all building the same page.

{{figure: render-load}}

In {{fig:render-load}}, the busy post's bar towers over one server's. More servers would carry it, but each would build the same page, again and again.

A cache could help: a fast store that keeps answers ready, so they aren't worked out again.

| Option | Verdict |
|---|---|
| Add app servers | Works at a cost: {{render_servers}} for one post's busiest hour, each doing the same work |
| Keep rendered pages in a memory cache, such as Redis | Works at a cost: it saves the rendering, but every read still crosses our servers, and a cache restart starts over |
| Render at publish, and save the page as a file | Our pick |

The page is the same for every reader. So build it once, when Noor publishes. The server renders the page and saves the HTML as a file in object storage, under the post's address. It renders Noor's own page again too, with the new post at the top.

{{figure: page-file}}

This is **pre-rendering**: building a page once, when it changes, and saving the HTML for every read. A read now fetches a file: no app server, no database.

The publish request writes the files before it answers Noor. So the moment she sees "published", the address works, as "appear immediately" asked.

Theo's name in the corner needs no call either. His browser kept it when he signed in, and a script fills it in. A script is a small program the page runs in the browser.

So a page view asks our servers nothing about its reader. Comments change by the second, so they'll come apart from the page, in their own step.

The cost: a change to the page template means rendering every post again, in the background, as Go deeper shows. And every read still crosses the world to the one region our storage is in. A region is one place, a group of data centres, where our machines run.

## Step 6: Serve readers from near where they are {#cdn}

Theo reads from another continent.

> Think first: Theo, and many of Noor's readers, are far from our storage. How do we cut their wait?

A round trip is a message to our region and its answer back. Loading a page takes {{page_trips}}: one sets up the connection, one agrees on encryption, one fetches the page, and one the photos. From another continent, that's {{far_load}}. From a nearby city, it would be {{near_load}}.

{{figure: far-near}}

Bigger storage, or more of it, won't help. The wait is distance, not load. More machines in the same place are just as far away.

So put a **CDN** in front of the page files and the photos. A CDN, a content delivery network, is caches in many cities that keep copies near readers. Each of those caches is an edge, and Theo's browser reaches the nearest one.

If the edge has the page, it answers at once. If not, that's a miss. It fetches the file from our storage, keeps it, and answers. When many readers miss at once, they all wait for that one fetch.

{{figure: edges}}

| Option | Verdict |
|---|---|
| Copies of our storage and servers in several regions | Works at a cost: we run, fill and pay for each region ourselves, and still aren't in every city |
| A CDN in front of the app servers, with no files | Works at a cost: each edge's miss renders the page again, and a miss fails while the app servers or the database are down |
| A CDN in front of the page files and photos | Our pick |

A photo never changes under its name, so edges keep photos for good. Pages they keep for {{edge_max_age}}.

So in Noor's busiest hour, readers make {{viral_hour_reads}}. Our storage sees about {{storage_fetches}}, one per edge. To storage, her busy post is almost no load. A quiet post misses more often, as Go deeper shows.

{{figure: noor-morning@cached}}

The cost shows in {{fig:noor-morning}}. An edge serves its copy for up to {{edge_max_age}} without asking us. If Noor changes the post, readers keep seeing the old one. That's the problem from the start.

## Step 7: Show an edit everywhere within seconds {#purge-on-edit}

At 9:05, Noor changes "two cups of salt" to "two teaspoons". The edges hold the page with cups, for up to {{edge_max_age}}. Theo reloads at 9:06.

> Think first: Noor fixes the salt at 9:05. What must happen so Theo sees teaspoons at 9:06, with the page still coming from a nearby edge?

Noor's fix autosaves to the draft body, like any edit. When she presses update, the server copies it to the published body, renders the page, and writes the new file. The post keeps its first published time.

Then it asks the CDN to **purge** the address: to drop its copy at every edge. Our CDN's purge reaches every edge within {{purge_s}}. The next read at each edge misses, and fetches the new file.

The order matters. {{fig:purge-order}} shows the same edit done the other way round, with a purge first.

{{figure: purge-order@drop-then-write}}

The purge goes out at 9:05:00. A second later, a reader asks some edge, so the edge fetches the file again. But the new file isn't written until 9:05:02. So the edge keeps the cups page, for up to {{edge_max_age}}.

{{figure: purge-order@write-then-drop}}

Write first, and every fetch after the purge finds teaspoons.

One gap is left. An edge may ask for the old file just before the write. If that answer reaches the edge after the purge, the edge keeps cups. So the server purges again {{repurge_s}} later.

There's one more copy: Theo's browser. Browsers keep pages too, and we can't purge them. So the page tells browsers to check with the edge on every load. That's a quick question, "has this changed?", that mostly gets "not changed" back.

{{figure: cache-rules@pages}}

| Option | Verdict |
|---|---|
| Keep pages at the edges for one minute only | Breaks: an edit can take a minute to show, and we promised seconds |
| Keep pages at the edges for a few seconds only | Works at a cost: a quiet post's copy runs out between reads, so most of its readers wait on our far storage |
| Put a version number in the page's address | Breaks: the address must never change, since shared links and search results point to it |
| Keep pages long, and purge on every change | Our pick |

So Theo's reload at 9:06 asks his edge. The edge dropped its copy within {{purge_s}} of the fix. It fetches the new file, and Theo sees teaspoons.

{{figure: noor-morning@purged}}

The cost: a purge request can fail, so the server retries it until the CDN confirms. Theo's browser asks the edge on every load, a short wait each time. And if every retry fails, {{edge_max_age}} is the worst case.

One hole is left: the server could save Noor's fix, then die before it writes the file.

## Step 8: Never lose a page or a purge {#page-jobs}

Here's that crash. The server saves the fix, and dies before it writes the new file.

The row says teaspoons. The file still says cups, and so does every edge that fetches it. Nothing will ever try again.

> Think first: The server dies between saving Noor's fix and writing the new page. How do we make sure the page and the purge still happen?

{{figure: crash-gap@crash}}

Retries inside the request won't do, since they die with the server.

So save the work with the change. A transaction is a group of writes the database makes all together, or not at all. In the same transaction as the row, the server saves a page job: this post, render it, write it, purge it. So the row never changes without its job.

The server then runs the job at once. A job worker checks every {{sweep_s}} for jobs left undone, and runs them again.

{{figure: crash-gap@job}}

The second purge is saved work too. Once the CDN confirms the first, one update marks the page job done and saves a purge job, due {{repurge_s}} later. A crash between the two purges loses neither.

Running a job twice does no harm. A job renders whatever the row holds now, writes it and purges it, so a second run gives the same page.

The same job renders Noor's own page too. Two jobs can run at once, and Go deeper shows how the newer page always wins. The sitemap is rebuilt apart, every few minutes, from the posts table.

A table of work saved in the same transaction as the change it comes from is a **transactional outbox**.

| Option | Verdict |
|---|---|
| Retry inside the request until it works | Breaks: the retries die with the server |
| Write the file and purge first, then save the row | Breaks: a crash before the save shows readers a fix the database never kept |
| Save a job with the change, and let a worker finish it | Our pick |

We now run one more worker, and keep a table of jobs to clear. After a crash, the fix shows up to {{sweep_s}} late, not never. Pages are safe. Theo subscribed to Noor, though, and wants to hear when she publishes.

## Step 9: Tell subscribers without holding up publish {#subscribers}

Ines is our biggest author, with {{big_author_subs}}. Each of them should get an email when she publishes.

> Think first: Ines has {{big_author_subs}}. How does each of them hear about her new post, without her waiting?

One sender, the program that hands emails to our mail service, sends about {{email_rate}}. So emailing all of Ines's subscribers takes {{send_minutes}}. Her publish can't wait that long.

{{figure: fan-out@in-request}}

So don't send inside publish. Publishing saves one more job in the same transaction, beside the page job: email the author's subscribers.

The job worker hands it to a **message queue**: a list of work that workers take in turn, such as RabbitMQ. First, one email worker splits Ines's subscribers into batches, one message each. Then {{send_workers}} take batches at once, within our mail service's limit. The last email goes out after about {{send_parallel_minutes}}.

{{figure: fan-out@queued}}

Putting the work on the queue straight from the request would lose it if the server crashed in between. The job saved with the post can't be lost.

| Option | Verdict |
|---|---|
| Send the emails inside the publish request | Breaks: Ines waits {{send_minutes}}, and a crash halfway leaves no record of who was sent |
| Copy each post into every subscriber's list | Works at a cost: a write per subscriber, for a page a reader opens now and then |
| Save one job with the post; workers send in batches | Our pick |

Who follows whom lives in a subscriptions table, with a row per reader and author. It has an index each way, so we can list Ines's subscribers, and Theo's authors.

{{figure: subscriptions-tables}}

Theo's page of new posts is built when he opens it, from the latest posts of the authors he follows. A reader follows few authors, so that's a handful of reads.

The cost: emails arrive over {{send_parallel_minutes}}, not at once. A worker that crashes mid-batch sends that batch again. A sent record, a row saying this reader got this post's email, skips most of the repeats. Still, a crash between sending one email and recording it sends that one twice.

Readers want to answer back, too. Theo has a comment.

## Step 10: Add comments without touching the page {#comments}

Theo comments "Worked at my cabin". Noor's page is a saved file, kept at every edge.

> Think first: Thousands are reading Noor's post, and comments keep coming. Where do the comments live, and how do readers get them?

If comments lived in the page file, each one would render the page again and purge it everywhere. On Tuesday morning that's {{viral_comments}}, so edges would barely keep the page.

Comments live in their own table instead. A row holds the post, the time and the text, and for a reply, the comment it answers. The table is sorted by post, then time, so a post's newest comments sit together.

The page's script fetches the newest comments from a comments API. An API is a set of addresses our servers answer for programs, not people. This one runs on our app servers, and its answers come back through the CDN.

{{figure: comment-load}}

The CDN keeps each comments answer for {{comment_ttl}}, its **time to live**: how long a cache keeps an answer before it asks again.

So the database sees about {{comment_db_reads}}, one per edge every few seconds, not {{viral_reads}}.

{{figure: comment-reads}}

| Option | Verdict |
|---|---|
| Put the comments in the page file | Works at a cost: a render and a purge for every comment, {{viral_comments}} on a busy post |
| Read comments from the database on every load | Works at a cost: {{viral_reads}} for one post; copies of the database could take that, but the edge does it for almost nothing |
| A comments API, kept a few seconds at the edge | Our pick |

Theo's own comment shows at once. His browser saves it in local storage, a small store each site gets inside the browser. The page shows it from there, even after a reload, until the API returns it. Everyone else sees it within {{comment_ttl}}.

{{figure: cache-rules@comments}}

A busy post can have thousands of comments. So the API hands them out a page at a time, newest first. Each page starts after the last comment shown, so a new comment never shifts the pages a reader is on.

In exchange, other readers see a new comment up to {{comment_ttl}} late. A deleted comment lingers just as long, until each edge's answer runs out. That's short, so we don't purge for it.

Months later, Noor removes the post.

## Step 11: Remove a post everywhere {#remove-post}

Noor removes "Sourdough at altitude". Its page sits at every edge, and its photos are kept at the edges for good. Old emails still link to it.

> Think first: Noor removes her post. What must happen to the row, the page and the photos?

Deleting the row and the file isn't enough. Every edge still serves the page and the photos. And the slug would be free, so a new post could take it, and old links would land there.

Instead, mark the row removed, and save a page job, in one transaction. This is a **soft delete**: marking a row removed instead of deleting it, so it can be undone. We keep the row for {{removed_days}}, so Noor can change her mind.

{{figure: remove-steps}}

1. The job replaces the page file with a short "gone" file.
2. That file must answer with status code 410, which tells search engines to drop the address. A stored file can't pick its own code. So the file's settings in storage name 410, and a small rule at the CDN answers with it. An old slug's 301 works the same way.
3. It moves the photos out of public reach.
4. It purges the post's address, Noor's own page, and each photo's address. The page alone isn't enough, since edges keep photos for good.
5. After {{removed_days}}, a daily cleanup deletes the body and the photos. The slugs row stays for good, so no new post takes the address.

These purges ride a page job, like an edit's, so none is lost. Normally every edge shows the removal within {{purge_s}}, and a crash adds up to {{sweep_s}}. A photo already in a reader's browser stays there, since we can't purge browsers.

Other parts check the row too. The comments API refuses comments on a removed post. An email worker checks that the post is still live before each send, so a removal stops a batch still going out.

To undo, Noor marks the post live again, and its page job puts the photos and the page back.

| Option | Verdict |
|---|---|
| Delete the row and the page file | Breaks: edges still serve the page and photos, and a new post could take the slug |
| Mark it removed, write a gone page, purge everything it touched | Our pick |

Removed rows take a little room until they're cleared. And emails already sent can't be unsent. Their links now reach the gone page.

## The final design {#final}

Here's the whole system.

{{figure: map}}

Three flows run through it. First, Noor publishes.

{{figure: flow-publish}}

1. Noor presses publish. The app server copies her draft to the published body, only if the version still matches, with the database's time.
2. In the same transaction it saves two jobs, one for the page and one for the emails.
3. It runs the page job at once, renders the page and Noor's own page, and writes the files.
4. It purges both addresses. Once the CDN confirms, one update marks the job done and saves a second purge for later. Then it answers Noor.
5. The job worker hands the email job to the queue, and email workers send to her subscribers in batches.

Then Theo reads it, on a normal day.

{{figure: flow-read}}

1. Theo's browser asks the nearest edge for Noor's address.
2. The edge answers from its copy, or fetches the file from storage once and keeps it.
3. The photos come from the edge too, under names that never change.
4. The page's script asks for the comments, which the edge keeps for {{comment_ttl}}.
5. On a reload, the browser checks with the edge, which mostly says "not changed".

Last, Noor's fix.

{{figure: flow-edit}}

1. Noor's fix autosaves to the draft, only if its version is the one she started from.
2. She presses update. The app server copies the draft to the published body, and saves a page job, in one transaction.
3. It renders the new page and writes the file.
4. It purges the address. Once that's confirmed, it marks the job done and saves a second purge, due {{repurge_s}} later.
5. Within {{purge_s}} every edge has dropped the cups page, and Theo's reload fetches teaspoons.

Here's what each part keeps.

{{figure: stores}}

## In the interview {#interview}

The interviewer will push on copies near readers, and how a change reaches every copy. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the reads, what "immediately" means, subscribers, edits |
| 8 | Steps 1 to 3: the posts table, versions, the address |
| 12 | Steps 4 to 6: photos, saved pages, edges near readers |
| 12 | Steps 7 and 8: edits that reach every edge, and jobs that survive a crash |
| 8 | Steps 9 to 11: subscribers, comments, removal |

Don't open with arithmetic. Do each sum when it decides something: the photos against one database, the busy post against one server, the far reader's wait.

Expect a push on one of these. Each is answered under Go deeper.

- How many machines does this take?
- What does a reader see when storage, or the database, is down?
- You change the page template. How do the old posts get it?
- Two edits land a second apart. Can the older page win?
- How do you send each email once?
- Can a post or a comment run a script in a reader's browser?

What each level should show:

{{levels}}

## Recap {#recap}

We followed one post from its first draft to its removal, and each need added a part.

1. A posts table with a draft body and a published body, and a version that keeps one save from wiping another.
2. An address of author and slug, kept for good, and sent as full HTML.
3. Photos in object storage, uploaded straight from the browser, named by their bytes.
4. Pages rendered once and saved as files, served from edges near readers.
5. Every change writes first, then purges, with a page job saved alongside so a crash can't lose it.
6. Emails sent by workers from a queue, never inside publish.
7. Comments from their own table, kept a few seconds at the edge.
8. Removal marks the row, writes a gone page, and purges everything the post touched.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

### Sizing it {#sizing}

Writes are small. {{posts_per_day}} is about one post every two seconds. Each open editor adds one write every few seconds. One database takes that easily.

Page reads average {{avg_reads}} over a day, and few reach the database. Busy posts are answered at edges. Rarely read ones often miss, at the cost of one cheap file read and one far trip. The database sees saves, comment reads and new-posts pages.

When those grow, add a **read replica**: a copy of the database, kept a moment behind, that answers reads. New-posts pages and comment lists can read from it. Saves and publishes still go to the main copy.

The text grows by {{text_db_year_bytes}} a year, both bodies counted. Leaving the draft body empty while it matches the published one would nearly halve that. Without it, after about {{text_fits_years}}, split the posts by author, so an author's posts and slugs stay together. Comments split by post.

Storage grows by {{image_year_bytes}} a year, which object storage takes without planning. App servers only handle saves, publishes and comment misses, so a few are enough. Email workers scale with the biggest author, as step 9 sized them.

### When a part fails {#failures}

{{figure: failures}}

If object storage is down, edges keep serving the copies they hold. We also set them to serve an expired copy when storage answers with an error. A page no edge holds fails to load, and Noor can't publish until storage is back.

If the database fails over to a replica, the replica may lack the last few writes, since copies trail the main one. For autosaves and comments, we accept that the last seconds may be lost. Noor's editor still holds what she typed, and sends it again with its version.

Publish, update and remove can't take that risk. A lost removal would bring the post back, with its job gone too. So the database answers those only after a replica has the commit.

If the queue is down, the email jobs wait in the jobs table. The job worker hands them over once the queue is back, so emails arrive late, not never.

If the CDN is down, pages are down too. Our address leads to the CDN, and the 301 and 410 rules live there. Pages stay down until it recovers, or until we point the address at our own servers running those rules, which takes minutes.

### Changing the page template {#template-change}

A new page layout means every saved page is out of date. There are {{posts_total}} to render again.

Do it in the background, at a capped pace of {{rerender_rate}}, so publishes and edits still go first. The most-read posts go first, then the rest. At that pace, the whole archive takes {{rerender_hours}}.

{{figure: rerender}}

Each new file still needs its old copies dropped. Some CDNs purge by tag: every page carries a tag, such as the template's name, and one purge drops them all. Without tags, skip the purges. Each edge's copy runs out within {{edge_max_age}} of the new file, and the new look arrives then.

### Two edits a second apart {#two-edits}

Noor saves an edit, then another a second later. Two page jobs run at once. If the second render finishes first, the first can then write its older page on top.

{{figure: two-edits}}

The row's version won't settle it, since every draft save moves that. So the row keeps a page version too. Publish, update, remove and undo each raise it, in their own transaction. Every file carries the page version it was rendered from, and the template's version.

A page job reads the stored file's versions first. If they're already as new as its own, it skips the write.

Otherwise it writes, but only if the file hasn't changed since that read. If it has, the job starts over and reads again. Either way, it purges.

That's a **conditional write**: a write the store makes only if a check on what's there still holds. Most object stores offer one. The older render is refused, and the newer page stays. Noor's own page is written the same way, so two posts published at once can't knock each other off her list.

### Sending each email once {#email-once}

The jobs table is an outbox: work saved with the change it comes from. The job worker relays each email job to the queue, then marks it handed over. If it crashes in between, it hands the job over again. So the queue can hold a job twice.

That's why every step after it is **idempotent**: safe to do twice, because the second time changes nothing. The worker that splits a job makes batches with fixed ranges of subscribers, so a repeat makes the same batches. A worker checks a sent record per post and reader before each email, and writes it after.

One gap remains. A worker that sends an email and crashes before writing its record sends that email again. That's rare, and a second email is a small harm.

Ines's batches could fill the queue and hold up every other author's mail. So the biggest authors get a queue of their own, or workers take batches from each author in turn. Sent records would grow forever, so each one expires once its job is finished and past its retries.

Bounces, emails that couldn't be delivered, come back from the mail service, and so do unsubscribes. Both mark the subscription, so we stop sending.

### Scheduled posts and previews {#previews}

A scheduled post is a draft with a publish time. A job checks every minute for posts whose time has come, and publishes them like a press of the button.

A preview link lets Noor share a draft before it's live. It carries a secret, drawn from a secure random source, and our servers render it on each request. The edges never keep it.

A not-found answer, for an address that doesn't exist yet, is kept at the edge for only a few seconds. Otherwise a post published right after someone tried its address would look missing.

### Search inside the platform {#search}

A search index is a separate store, built for finding posts by their words. Page jobs send each published, edited or removed post to it, so it trails by seconds, like the edges.

The sitemap lists every address and when it last changed, split into files of the size search engines accept. They visit when they choose, so a change reaches their results in hours or days.

### Spam and abuse {#abuse}

Limit how fast one account can comment, and how fast new accounts can sign up from one place. A new account's first few comments wait for review before anyone sees them.

Posts and comments are written by users, so either could hide a script that runs in readers' browsers. We clean each post body down to a list of allowed tags when it's saved. Every comment is escaped, so its text shows as text and never runs.

Every save, publish, delete and upload address checks that the signed-in user owns the post. Without that, anyone could edit Noor's post by sending its id.

A post that breaks the rules is taken down by the same removal as Noor's: the row marked, a gone page, and every address purged.
