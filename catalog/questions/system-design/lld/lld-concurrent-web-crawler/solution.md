## The question {#question}

Mia runs a bakery's website on bakery.test, a made-up host. She wants a list of every page on it, to check that none is broken. We'll build the crawler that makes the list: a program that starts at one page, follows its links, and visits every page it can reach.

A fetcher does the reading: given a page's URL, it returns the links on that page, in order. Several workers fetch at the same time and share what the crawl knows. A worker here is a thread, one line of work in a program, running beside others and sharing its memory.

URLs here leave out the scheme, so they start with two slashes. The crawl starts at the root page, //bakery.test/.

{{figure: site}}

In {{fig:site}}, read each strip as one page and its links. The root links to the menu and the about page, and to two other sites: a blog on another host and a flour seller's site. The menu links back to the root, and the bread page to an order page on port 8080.

Here is one problem to keep in mind. Two workers, W1 and W2, share the crawl. W1 finishes the menu and W2 the about page at the same moment, and both pages link to contact.

{{figure: both-find}}

In {{fig:both-find}}, look at the last strip. Each worker asks whether contact is taken, and each hears no before either adds it. How often is contact fetched? Step 6 answers it.

Your code is checked by tests: short programs that call one class, WebCrawler, one call at a time, and compare each answer with the expected one.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| What does the fetcher give back, and what if a fetch fails? | The page's links, in order. A page it knows nothing about is a failed fetch: no links, but the page still counts as visited and fetched. |
| What counts as a URL? | Two slashes, a host (the machine's name), an optional colon and port, then a path and a query. A bare path or a link with a space is skipped without an error. |
| Which links do we follow? | Those whose host is exactly the start's, whatever the port. A subdomain, a longer name such as blog.bakery.test, is another host. |
| Can one page be written in several ways? | Not at first. Expect that to change. |
| In what order do the URLs come back? | Sorted by character code: each character has a number, and sorting compares those numbers. The start is always in it, unless it isn't a URL. |
| How do threads show up in a call? | Workers are numbered from 1 to the thread count. The tests call one method at a time, so a test is a script of who does what. Be ready to say what real threads need. |
| How big is the site, and is a fetch fast? | A few thousand pages at most. The fake answers at once; a real fetch waits on the network, far longer than any step on the crawl's own lists. |

For example, //bakery.test:8080/menu/bread?day=mon#top has host bakery.test, port 8080, path /menu/bread, query ?day=mon and fragment #top.

These are the calls the tests make, named the Python way; Java spells them in camelCase, such as nextUrl. Each is explained at its step.

| Call | Takes | Returns; when refused |
|---|---|---|
| new WebCrawler | start URL, thread count; below 1 counts as 1 | the crawler |
| add_page | URL, its links | nothing; a second call replaces the links |
| crawl | nothing | every page found, in plain form, sorted; again, the same list, nothing fetched |
| fetch_count | URL | how often the fake fetched it, or 0 |
| normalize | URL | its plain form; the empty string if it isn't a URL |
| next_url | worker | the next page, now that worker's to fetch; or wait: nothing is queued, but another worker is mid-fetch, so ask again later; or done: the crawl is over. The empty string for a number out of range or a worker already fetching |
| finish | worker | how many new pages its fetch found; -1 for a number out of range or a worker fetching nothing |
| pending | nothing | pages waiting plus pages being fetched (step 7) |
| exclude | path prefix | nothing; a prefix with no leading slash is ignored |

Nothing throws, and each page is fetched at most once. We leave out reading pages, relative links, redirects and retries. The tested code starts no thread and never sleeps; step 10 shows real threads as code to read. A cap on pages, a pause between requests, carrying on after a stop and several sites are in Go deeper.

## Step 1: Walk the site from a queue of pages {#queue-walk}

Mia wants every page reachable from her root page. The crawl has only the start URL and a fetcher.

> Think first: All you have is a start URL and a fetcher that returns a page's links. How do you reach every page?

Fetching the start and then its links isn't enough: the bread page, two links from the root, would never be fetched.

So keep a queue: a line where pages join at the back and leave from the front. It starts with the root. A loop takes the front page, fetches its links, and puts each at the back.

Pages one link from the start come first, then pages two links away. That is a **breadth-first search**: a walk that visits every page one link away before any page two links away.

| Option | Verdict |
|---|---|
| A function that calls itself for each link | Breaks on a long chain: it goes deep first, and each link followed adds one level. Python stops a function calling itself past 1,000 levels by default, to keep a runaway call from using up memory, so a chain of a few thousand pages ends in an error |
| A queue, and a loop that takes from its front | Our pick |

The queue lives in Frontier, the crawler's name for pages found but not yet fetched. CrawlJob runs the loop.

The fetcher is an interface: a list of methods a class promises to have. Fetcher has one, fetch. The crawl knows only that, so the tests can hand it a fake site, and a real fetcher fits with no change. Code is shown in Java and Python, with methods named the Java way.

```java
interface Fetcher {
    List<String> fetch(String url);
}
```

```python
"""Python needs no interface: any object with fetch(url) that returns a list of links will do."""
```

The tests give FakeFetcher, the made-up site. It returns each page's links and counts its fetches.

{{code: FakeFetcher}}

It runs each URL through UrlRules.normalize, which steps 3 and 4 explain. WebCrawler, the class the tests call, passes every call on.

These values come from the reference changed to queue every link with no check.

{{figure: walk-queue}}

In {{fig:walk-queue}}, follow the last column. The blog, the flour site and contact are failed fetches, with no links. Look at row 8: the root again, because the menu linked back to it.

Each step shows the class map, the class diagram so far; a lit box is new at that step.

{{figure: map@queue-walk}}

The cost: only the queue is kept, so nothing stops a page from joining it twice. After ten fetches ten more wait, and the walk never ends.

## Step 2: Claim each page when it is first found {#claim}

The root came round again as the eighth fetch, and every lap queues it once more.

> Think first: The menu links back to the root. When should a page count as seen, so it is fetched only once?

Keep a set of every page found: a collection that holds each value once and answers "is it in?" at once.

To claim a page is to check the set and, if the page is new, add it to the set and the queue, in one method, Frontier.claim. It says whether the page was new. A page is claimed when it is first found, never when it is taken. The start is claimed when the crawl is made.

| Option | Verdict |
|---|---|
| Mark a page seen when it is taken off the queue | Breaks: the menu and the about page both queue contact before it is taken, so it is fetched twice |
| Queue every link, and skip a page on taking it if it was fetched | Works at a cost: each page is fetched once, but the queue holds a copy for every link to it |
| Claim a page when it is first found, into the set and the queue at once | Our pick |

The first strip comes from the reference changed to mark a page when it is taken.

{{figure: claim-when}}

In {{fig:claim-when}}, look at the about page's cell in each strip. Marked when taken, contact is still queued when the about page finds it, so it joins again. Claimed when found, the about page finds contact in the set.

When the queue is empty, every claimed page has been fetched, so the set is the answer, and the code names it visited. crawl returns it sorted, because later the order of the fetches will vary. A second crawl fetches nothing.

For example, with the set but no other check, each fetch claims these pages:

| When a worker finishes fetching | Pages it claims |
|---|---|
| the root | 4: the menu, the about page, the blog, the flour site |
| the menu | 2: bread and contact; the root is claimed |
| the about page | 0: both its links are claimed |
| the bread page | 3: /menu, the link with a space, the order page |

Ten pages, the root and the nine in the table, each fetched once, and the crawl ends.

{{figure: map@claim}}

The cost: the set holds every page found, a few thousand at most. But four of the ten are not Mia's pages.

## Step 3: Follow only links to the start's host {#same-host}

The ten pages include //flour.test/ and //blog.bakery.test/, and /menu and a link with a space, which aren't URLs.

> Think first: The root links to the blog and to the flour site, and the bread page to port 8080. Which are crawled, and who decides?

To compare hosts, the crawl must read a link's host, so it first checks the link's shape. A port says which door on that machine to knock at.

UrlRules keeps no state and reads URLs. normalize gives the empty string for anything that isn't a URL, and for now gives a good URL back as written. host gives the host without its port.

{{code: UrlRules.host}}

Scope holds the start's host and says whether a URL belongs: its host must be the same, letter for letter. The loop asks both for every link before it claims.

| Option | Verdict |
|---|---|
| Keep links whose host ends with bakery.test | Breaks: the blog is a subdomain, another host by the rules, and it would be crawled |
| Compare the host with its port | Breaks: the order page on port 8080 is on Mia's host, and it would be skipped |
| Compare the host alone, in one class | Our pick |

{{figure: host-check}}

In {{fig:host-check}}, look at the last column. /menu and the link with a space are not URLs. The blog and the flour site are other hosts, fetched 0 times. //bakery.test:8080/order has host bakery.test, so it is crawled.

The crawl now gives six pages, each fetched once:

```text
//bakery.test/
//bakery.test/about
//bakery.test/contact
//bakery.test/menu
//bakery.test/menu/bread
//bakery.test:8080/order
```

The order page comes last, since ':' (58) comes after '/' (47). A start that isn't a URL, such as bakery.test/ with no slashes, claims nothing, and crawl returns an empty list.

{{figure: map@same-host}}

The cost: two short looks at every link.

Every URL so far came in one plain form.

## Step 4: Turn every spelling of a page into one plain form {#plain-form}

The root now also links a news page, which links //bakery.test/menu/, //bakery.test/menu#rye, //BAKERY.test/about and //bakery.test/menu?day=mon. Used as written, the menu is fetched three times. BAKERY.test is read as another host and skipped, so a page linked only that way would be lost. (These come from the reference changed to use links as written.)

> Think first: The news page writes the menu with a slash at the end and with a # part. How many pages is that, and what makes them one?

Make every URL plain before anything else looks at it.

1. The ASCII letters of the host go to lower case. The tests use ASCII hosts.
2. The fragment, a place inside the page that the server never sees, is dropped.
3. An empty path becomes one slash, and slashes at the end of a longer path go.
4. A ? with nothing after it goes.

The path's case, the query and the port stay as written. That is **URL normalization**: turning every spelling of a URL into one plain form.

Every URL goes through normalize: the start, each link, and the URLs given to add_page and fetch_count. So the fake site and the claimed set use the same key.

{{code: UrlRules.normalize}}

| Option | Verdict |
|---|---|
| Lower-case the whole URL | Breaks: //bakery.test/Menu would become /menu, but the rules keep the path's case, since the server may hold two pages |
| Drop the query too | Breaks: Monday's menu, ?day=mon, is another page, and it would never be fetched |
| One method that makes a URL plain, and every URL goes through it | Our pick |

{{figure: spellings}}

In {{fig:spellings}}, look at the two lit cells: two of the four links join the menu page. BAKERY.test becomes bakery.test, and Monday's menu stays as written.

For example, more spellings and what normalize gives:

| Written | Plain form |
|---|---|
| //bakery.test// | //bakery.test/ |
| //bakery.test? | //bakery.test/ |
| //bakery.test/menu/?#x | //bakery.test/menu |
| //BAKERY.TEST:8080/Order/ | //bakery.test:8080/Order |
| //bakery.test:/x | the empty string |

The crawl now gives eight pages, each fetched once: the six, the news page and Monday's menu. A news page added as //Bakery.Test/news/ works the same, and fetch_count of //BAKERY.test/news/ is 1.

Taking add_page's URL as written breaks: the page added as //Bakery.Test/news/ sits under a key no plain link matches. Its fetch fails, and Monday's menu is never found; the reference changed this one way gives seven pages.

{{figure: map@plain-form}}

The cost: one pass over each URL. Two URLs a server treats as one, such as a query in another order, still count as two; the rules are the ones given.

So far one worker does all the fetching.

## Step 5: Hand pages to numbered workers {#workers}

Several workers must fetch at the same time. But the tests call one method at a time, so nothing can run halfway through one worker's fetch.

> Think first: The tests make one call at a time. How can a test put W2's work in the middle of W1's?

Split a fetch into two calls. A worker is a number on the call, from 1 to the thread count. next_url gives that worker the front page, and Frontier writes down that the worker is fetching it.

finish completes the fetch. It asks the fetcher, makes each link plain, asks Scope, claims, frees the worker, and says how many pages it queued. Between the two calls a test can put other workers' calls.

Nothing in the reference starts a thread: the number is how a test writes threads down. A **thread pool** is a fixed set of workers that take jobs from one shared queue, and this models one.

| Option | Verdict |
|---|---|
| Start a new thread for every link found | Breaks: the thread count is given, and a few thousand pages would start a few thousand threads |
| A fixed set of numbered workers sharing one queue | Our pick |

{{code: CrawlJob.nextUrl}}

{{code: CrawlJob.finish}}

Fetching inside next_url breaks this: nothing could come between taking a page and claiming its links.

{{figure: worker-script}}

In {{fig:worker-script}}, follow the two right-hand columns, the page each worker is fetching. next_url 2 is told wait at first; step 7 says why. Look at the lit row: next_url 1 while W1 is still fetching gives the empty string, as next_url 3, out of range, does.

finish 2 gives 1: contact is queued, and the menu, which W1 is fetching, is already claimed. A second finish 2 gives -1. Then finish 1 gives 1, the bread page.

One worker, two or four, or a count of 0 or -3 (below 1 counts as 1, as the scope table says): crawl gives the same six pages.

{{figure: map@workers}}

The cost: Frontier keeps one more table, from each worker's number to its page, at most one entry a worker. The code names it in_flight; we say a page is being fetched.

Here W2's finish claimed contact and W1's found it claimed. On real threads both can run at once.

## Step 6: Check and add a page in one step {#one-claim}

This is the problem from the start. W1's menu and W2's about page both link to contact. Say the set is thread-safe: its single calls, such as add, cannot be broken by another thread running at the same moment. With two calls, "is it in?" then "add it", both finishes ask first, both hear no, and contact is queued twice.

> Think first: Two finishes find contact at the same moment. What makes the second one see that it is taken?

> Know first: A lock is a guard that only one thread can hold at a time. A thread that asks for a lock another thread holds waits until it is let go. So code run while holding a lock never overlaps other code holding the same lock.

No test can make two finishes overlap. These values come from splitting claim into a check and an add, each under the lock, and running the two finishes into each other by hand.

{{figure: two-checks}}

In {{fig:two-checks}}, look at the last line: the queue holds contact twice, and the crawl fetches it 2 times.

"Fetch once" rests on a pair of steps: check the set, then add. It is right for one thread and wrong when another thread gets between them. That is **check-then-act**: a check, and an act that is right only if the check still holds. A thread-safe set makes each call safe, never the pair.

So claim is one method that checks, adds and queues while holding a lock.

{{code: Frontier.claim}}

All of Frontier's state sits behind that one lock, and every Frontier method holds it from start to end, reads included. So take is one step too, and two workers never get the same page.

| Option | Verdict |
|---|---|
| A thread-safe set and a thread-safe queue, called one after the other | Breaks: both finishes pass the check before either adds, and contact is fetched twice |
| One lock for the set and another for the queue | Works at a cost: a claim needs both, and every method must take them in the same order, or two threads each hold one and wait for ever |
| One lock over all of Frontier's state, and claim as one method | Our pick |

{{figure: one-step}}

In {{fig:one-step}}, look at W2's answer: claimed already. With W1's finish first, it gives 2 and W2's gives 0. With W2's first, each gives 1. Either way contact is queued once and fetched once.

The reference keeps the lock real: Python's lock class, threading.Lock, and in Java a synchronized block on one object, which one thread at a time may run. Nothing in it starts a thread, so the lock never waits in the tests. "Each page is fetched once" still holds on real threads.

{{figure: map@one-claim}}

The cost: claims from every worker take turns, each a moment next to a fetch.

A worker that finds the queue empty has nothing to take. Is the crawl over?

## Step 7: Say wait while any page is being fetched {#wait-or-done}

W1 takes the root, then W2 asks for work and finds the queue empty. If that means done, W2 stops, though the root's fetch is about to queue two pages.

> Think first: W1 is fetching the root and the queue is empty. W2 asks for work. What should it be told?

{{figure: ending}}

In {{fig:ending}}, look at the first three strips: no page queued, one being fetched, pending 1.

An empty queue only says that no page is waiting. The crawl is over when no page is queued and none is being fetched, because a fetch can find new pages. Knowing that no work is left anywhere, queued or in progress, is **termination detection**.

take reads both under the same lock. It gives a page, or wait while any worker is fetching, or done.

{{code: Frontier.take}}

pending counts the pages queued plus the pages being fetched, and the crawl is over at 0.

{{code: Frontier.pending}}

{{code: Frontier.current}}

{{code: Frontier.release}}

{{code: Frontier.busy}}

| Option | Verdict |
|---|---|
| Done when the queue is empty | Breaks: W2 is told done while the root is still being fetched |
| Done when the queue is empty and no page is being fetched, read together | Our pick |

The rest of step 5's script, with pending after each call. It starts with nobody fetching, and contact and the bread page queued:

| Call | Returns | pending |
|---|---|---|
| next_url 1, next_url 2 | contact, the bread page | 2 |
| finish 1 | 0: contact is a failed fetch | 1 |
| next_url 1 | wait: W2 is fetching the bread page | 1 |
| finish 2 | 1: the order page | 1 |
| next_url 1, next_url 2 | the order page, wait | 1 |
| finish 1 | 0 | 0 |
| next_url 1, next_url 2 | done, done | 0 |

crawl calls CrawlJob.run, which plays every worker in turn from one thread: it finishes the busy ones, then hands each a page, until pending is 0. Called halfway through a script, with W1 on the menu and W2 on the about page, it finishes their fetches first and gives the same six.

{{code: CrawlJob.run}}

{{code: Frontier.visitedSorted}}

Frontier is finished. It keeps the lock, the claimed set, the queue, and who fetches what.

{{figure: map@wait-or-done}}

The cost: a worker told wait must ask again later; step 10 makes a real worker sleep.

Mia now asks the crawl to keep out of her staff pages.

## Step 8: Keep the crawl out of some paths {#exclusions}

The about page now links //bakery.test/admin/keys, //bakery.test/admin-notes and //bakery.test/menu?from=/admin. Mia says to keep out of every path that starts with /admin, letter for letter.

> Think first: Mia says keep out of /admin. Which of the three new links are crawled, and which class changes?

Whether a link belongs is already one class's question, Scope's. So Scope gains a list of path prefixes, the first letters a path may start with, and nothing else moves. exclude adds a prefix that starts with a slash, once; any other is ignored.

{{code: Scope.exclude}}

allows reads the plain URL's path, without its query, and refuses one that starts with any prefix.

{{code: Scope.allows}}

{{code: UrlRules.path}}

CrawlJob and WebCrawler gain one call each that passes the prefix on.

{{code: CrawlJob.exclude}}

It applies to links found from then on. A page already claimed stays, and the start is claimed when the crawl is made, so it is always crawled.

| Option | Verdict |
|---|---|
| Match /admin anywhere in the URL | Breaks: //bakery.test/menu?from=/admin has /admin only in its query; its path is /menu, and it would be kept out |
| Also take claimed pages under the prefix out of the set and the queue | Works at a cost: a rule about which pages belong would reach into the shared state, and a page being fetched can't be taken back |
| A list of path prefixes in Scope, checked as each link is found | Our pick |

{{figure: fence}}

In {{fig:fence}}, look at the paths. /admin-notes starts with /admin, so it is kept out too. Monday's ?from=/admin menu has the path /menu, so it is crawled.

With /admin kept out the crawl gives seven pages, and the two admin pages are fetched 0 times. For example, other prefixes on the same site, the first site plus the three new links, nine pages in all:

| exclude | Pages |
|---|---|
| none | 9 |
| admin, with no slash | 9: ignored |
| /Admin | 9: case matters, so nothing is kept out |
| /admin twice | 7: one entry |
| / | 1: only the root |

On the first site, /menu kept out after W1 finishes the root leaves the menu, claimed already, but the bread and order pages are fetched 0 times.

{{figure: twist-exclusions}}

In {{fig:twist-exclusions}}, look at the two lit classes: Scope gains the list, and UrlRules gains path. Frontier, the plain form and the workers stay as they were.

Checking the prefix in Frontier.claim would put one rule in two classes. Scope is finished: it keeps the host and the prefixes, named excluded.

{{figure: map@exclusions}}

The cost: one look at each prefix for each link, and the list is short.

On real threads, where should finish hold the lock, and for how long?

## Step 9: Hold the lock only while touching shared state {#lock-scope}

On real threads the workers must fetch at the same time, and a fetch waits on the network, far longer than any step on the queue.

> Think first: Which lines of finish need the lock, and in what order must the claims and the freeing come?

No test can show this step, since finish is one call.

The lines a thread runs while holding a lock are the **critical section**, and they should be short. Only Frontier takes the lock, and each of its methods holds it for a few steps on a set, a queue and a table.

Look back at CrawlJob.finish in step 5. It calls Frontier three times, and each call takes and releases the lock on its own: to read its page, for each claim, and last to free the worker. It holds nothing while it fetches or makes links plain; Scope reads only its short list of prefixes (step 10 says what that needs).

{{figure: lock-held}}

In {{fig:lock-held}}, compare the two strips: W2 waits in the first, and fetches beside W1 in the second.

| Option | Verdict |
|---|---|
| One outer lock around every call, finish included (Python would need an RLock, a lock its holder may take again) | Works at a cost: W2 can't even take the about page while W1 fetches the menu, so the workers take turns, as slow as one |
| Free the worker, then claim its links | Breaks: pending can be 0 and W2 is told done, though two pages are about to be queued |
| Lock only inside Frontier's methods; claim, then free | Our pick |

One order inside finish matters: claims first, freeing last. These values come from running finish's pieces apart, with the freeing first.

{{figure: free-too-soon}}

In {{fig:free-too-soon}}, look at W2's answer: done. W1 was freed after fetching the root, so pending = queued + being fetched = 0 + 0. Then W1's claims queue the menu and the about page, and pending is 2. In the reference's order, W2 asking at that moment is told wait.

On real threads other workers run between finish's holds of the lock, which is safe because the claims come before the freeing.

{{figure: map@lock-scope}}

The cost: a page with many links takes the lock once per link, briefly each time. Taking it once for all of a page's links would be fewer holds.

W2 is told wait. What does a real thread do until there is work?

## Step 10: Let a waiting worker sleep until there is work {#real-threads}

On real threads, W2 is told wait while W1 fetches the root. Asking again at once keeps a processor busy for nothing.

> Think first: W2 is told wait on a real thread. What should it do until there is work, and who wakes it?

Each real worker runs a loop: take a page, fetch it, claim its links, free itself, until it is told done. With nothing to take, take puts the worker to sleep on a **condition variable**: a place where threads sleep until another thread signals that something changed.

Waiting lets go of the lock and sleeps, in one step. If W2 slept while holding the lock, nobody could claim a page to wake it. A woken thread takes the lock back and checks again, in a loop. A claim signals one sleeper. Freeing the last busy worker with nothing queued signals all, so every worker wakes to see done.

| Option | Verdict |
|---|---|
| Call next_url again at once until it gives a page | Works at a cost: a waiting worker keeps a processor busy doing nothing |
| Sleep a fixed time, then ask again | Works at a cost: too short and it is the same busy loop; too long and pages wait while workers sleep |
| Sleep on a condition of the lock, and signal on each claim and on the end | Our pick |

In Java every object can serve as a condition variable, so the lock itself does: wait sleeps on it, notify wakes one sleeper and notifyAll every one. Python makes a Condition on its lock, with wait, notify and notify_all.

Here are take, release and the worker's loop. claim gains one line: after it queues a page, it signals. A fetch that throws counts as a failed fetch. A finally block runs however the code before it ends, so the worker is always freed.

```java
String take(int worker) throws InterruptedException {
    synchronized (lock) {
        while (queue.isEmpty() && !inFlight.isEmpty()) lock.wait();   // lets the lock go while asleep
        if (queue.isEmpty()) return DONE;
        String url = queue.pollFirst();
        inFlight.put(worker, url);
        return url;
    }
}

void release(int worker) {
    synchronized (lock) {
        inFlight.remove(worker);
        if (queue.isEmpty() && inFlight.isEmpty()) lock.notifyAll();   // the end
    }
}

void work(int worker) throws InterruptedException {
    while (true) {
        String url = frontier.take(worker);
        if (url.equals(Frontier.DONE)) return;
        try {
            for (String link : fetcher.fetch(url)) {
                String page = UrlRules.normalize(link);
                if (!page.isEmpty() && scope.allows(page)) frontier.claim(page);
            }
        } catch (Exception e) {
            // a failed fetch: no links
        } finally {
            frontier.release(worker);
        }
    }
}
```

```python
self.lock = threading.Lock()  # in __init__
self.changed = threading.Condition(self.lock)


def take(self, worker):
    with self.lock:
        while not self.queue and self.in_flight:
            self.changed.wait()
        if not self.queue:
            return DONE
        url = self.queue.popleft()
        self.in_flight[worker] = url
        return url


def release(self, worker):
    with self.lock:
        self.in_flight.pop(worker, None)
        if not self.queue and not self.in_flight:
            self.changed.notify_all()  # the end


def work(self, worker):
    while True:
        url = self.frontier.take(worker)
        if url == DONE:
            return
        try:
            for link in self.fetcher.fetch(url):
                page = UrlRules.normalize(link)
                if page != "" and self.scope.allows(page):
                    self.frontier.claim(page)
        except Exception:
            pass  # a failed fetch: no links
        finally:
            self.frontier.release(worker)
```

{{figure: sleep-wake}}

In {{fig:sleep-wake}}, look at W2 after it wakes: it looks again before it takes the menu. In 300 runs of a scratch copy of this version, on two, four and eight real threads, the same six pages came back every time, each fetched once.

The look must be a loop, not one wait inside an if: if another worker takes the menu first, W2 wakes to an empty queue. Waking sleepers only at the end is correct but serial: W2 sleeps while pages sit in the queue.

The reference has none of this: run plays the workers in turn, and wait is a word it returns. Four of its answers hold only because the tests call one method at a time:

1. The fake's two tables (counts and links) have no lock; real threads could corrupt them. Scope's list needs to be safe to read while exclude adds to it.
2. An exclusion is exact "from then on" only then: a finish that checked a link before exclude may claim it after.
3. "A second finish gives -1" needs one thread per worker number.
4. finish has no try around the fetch; Go deeper says what a fetch that throws does.

{{figure: map@real-threads}}

The cost: claims and the last freeing wake sleepers, which then take turns for the lock.

## The final design {#final}

{{figure: map}}

WebCrawler passes calls on. CrawlJob runs the workers: it hands out pages, fetches with no lock held, makes links plain, asks Scope and claims. Frontier holds the claimed set, the queue and who is fetching what, behind one lock. UrlRules makes a URL plain and reads its parts, Scope says whether a page belongs, and FakeFetcher is the made-up site behind Fetcher.

Here is one normal finish, W2's bread page, while W1 fetches contact.

{{figure: bread-finish}}

In {{fig:bread-finish}}, look at message 4: the fetch runs with no lock held, between short holds.

## In the interview {#interview}

One way to use 45 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: what a URL is, the host rule, workers as numbers |
| 8 | Steps 1 to 3: the queue, claiming, the host check |
| 5 | Step 4: one plain form |
| 12 | Steps 5 to 7: numbered workers, one claim under one lock, wait or done |
| 5 | Step 8: paths kept out |
| 10 | Steps 9 and 10: where the lock is held, and sleeping workers |

Say early that a worker is a number on the call, and that wait is a word returned. Write claim, take and finish in full. If time runs short, speak the plain form's rules, but keep steps 6 and 7.

What each level should show:

{{levels}}

## Recap {#recap}

Each moment of Mia's crawl broke the design once.

1. The bread page: a queue, walked breadth first.
2. The root again: claim when first found.
3. The flour site: one host, in Scope.
4. The menu three ways: one plain form.
5. Two workers: next_url and finish.
6. Contact found twice: claim under one lock.
7. The root still fetching: wait, not done.
8. The staff pages: prefixes in Scope.
9. The slow fetch: no lock held, claims before freeing.
10. Told wait: sleep until signalled.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name the classes that change and the ones that don't, before any detail.

### A cap on the number of pages {#page-limit}

{{figure: twist-page-limit}}

Look at Frontier: the cap goes in claim, under the same lock, so two workers can't both take the last place. The cap is about the shared count, not about what belongs, so it stays out of Scope.

Which pages make it in depends on timing. In the reference changed to refuse claims past 4, one worker gets the root, the about page, the menu and the bread page. Two whose finishes land the other way get contact in place of bread. So a test checks the count, never the list.

### A pause between requests {#politeness}

{{figure: twist-politeness}}

Look at the new clock. The pause belongs to the host, so a clock per host, a small object with its own lock, keeps the next time that host may be asked. A worker books a time under that clock's own lock, then waits outside every lock. With one host and a pause of one second, for example, the crawl makes one fetch a second however many workers it has.

### Carry on after a stop {#resume}

{{figure: twist-resume}}

Look at the saved queue. The claimed set and the queue are the whole state, so save them together, under the lock, so they agree. Pages being fetched go back to the front of the queue, since their links were never claimed. Today everything is in memory, so a stop with no save loses the whole crawl.

### Several sites at once {#many-hosts}

{{figure: twist-many-hosts}}

Look at Scope and Frontier. Scope holds a set of hosts, and the job claims several starts. The claimed set can be shared, since a plain URL names its host. With a queue per host, workers take from each host's queue in turn, so one slow site holds back only its own pages, not every worker.

### A real fetch that throws or hangs {#fetch-errors}

The tested finish has no try. On real threads, a fetch that throws leaves its worker marked as fetching, so pending never reaches 0 and every other worker waits for ever.

{{figure: fetch-throws}}

Look at W2: it sleeps until W1 is freed, then wakes to done. Step 10's loop does this: it catches the error, treats it as no links, and frees the worker in a finally. Give the fetch a time limit too, such as 10 seconds a page. Mia then sees the page listed with nothing under it, as for any failed fetch.

### In a machine coding round {#coding-round}

You have two hours, and code that has to run, with a file for each class. Python keeps WebCrawler in `solution.py`.

{{timeplan}}

Build the walk with one worker first. The reviewer asks when a page is claimed, why the fetch holds no lock, and what wait means.

### In an implementation round {#stage-by-stage}

One host is steps 1 to 3, spellings step 4, workers steps 5 to 7, and paths kept out step 8. Steps 9 and 10 have no stage of their own: they come after the paths stage, and may be skipped. The tests that catch people: a cycle, a failed fetch, another port, a link with a space, a busy worker, finishing twice, wait that is not done, and an exclusion made halfway.
