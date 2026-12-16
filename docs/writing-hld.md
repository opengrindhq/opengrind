# Writing a system design (HLD) question

Read [writing-stories.md](writing-stories.md) first. This page adds what is particular to HLD.

**The example:** `catalog/questions/system-design/hld/hld-top-k/`. Others: `hld-rate-limiter` (compare on one input), `hld-url-shortener` and `hld-news-feed` (grow by requirement). **Your folder:** `catalog/questions/system-design/hld/<id>/`.

## Where is your question now?

| Its folder has | Keep | Write |
|---|---|---|
| Nothing yet |  | Every file, from row 1 of the shared page's table |
| Only `question.yaml` and `statement.md` | The id and the title. The statement too, if it passes the check | Every other file, from row 2 on |
| `chapter.html`, `solution.yaml` and `dossier.yaml` (the old solution) | `question.yaml` and `statement.md`. Read the rest for facts, such as the scale and what interviewers push on | Every other file, from row 2 on, with a new `figures.yaml`. Then delete the three old files |
| `outline.yaml` and `solution.md`, but not all of `lesson.yaml`, `interview.yaml` and `practice.yaml` | The story as it is | The missing ones, from the outline, from row 7 of the shared page's table on |
| All of them | Everything | Nothing. Run `jobs/local/local.sh check <id>` and read it once. Change only what is wrong, and keep every file in step with the change |

## What this kind does

- **Usual ways in:** grow by requirement, or by pressure.
- **The growing map** is the figure `diagram`: the whole system, one stage per step. Its first stage is the simplest thing that works, often one server and one database.
- **Numbers decide here** more than in the other kinds: a rate one machine can't take, a size that doesn't fit, a wait that's too long. Still show only those.
- **The final design** is the last stage of the map, and its main flows, each numbered.

## The map

1. Name its groups after the steps that add them, in the outline's order, plus `final` if the last stage adds a part.
2. Every service and worker says `lane: write` or `lane: read`. [figures.md](figures.md) says which.
3. Give a box a `note` of a few everyday words when its name doesn't say what it does. Two lines of words is the most a box holds.
4. An arrow's label is what happens, in one to three words: "saves the link", "on a miss".
5. A part replaced by a later step is dropped in that step's group, and its words change through `given`.
6. Every promise the design makes is drawn somewhere: a delete, an expiry, an outage. Usually a short sequence of its own.

## The argument: what senior readers caught

- **One node's limit before "hot".** Compare a key's rate with what one node takes.
- **Headroom.** Capacity has room for a lost machine, a restart and the evening peak. Sizing at the average is wrong.
- **A time promise is summed along its whole path,** at a slow percentile, not for one hop at the mean.
- **Replicas copied later lose the last writes on failover.** Say so, and what that costs here.
- **Deleting a cached value races with a reader that loaded the old one.** Use a version or a marker.
- **A write that must not be lost** (a delete, a payment) never rides a path that drops on outage.
- **One clock decides.** Say whose.
- **Repeats are caught by id only if copies reach the same worker.** Partition by that id.
- **A worker that dies, hangs or loops:** who notices, after how long, and what happens to its work. A late write from a worker already replaced is refused, in every store it writes to.
- **A recovery can set off a second failure:** a cold cache, every lease expiring at once, a retry storm.
- **Where work is shared out,** say the order, and what one very large item does to the small ones.
- **A rate or cost includes the idle fleet, the spares and the checks' own runs.**

## The interview

45 minutes is usual: what we're building, the numbers that matter, a first design, then the deep dives. The rubric's six rows are in `catalog-format.md`. A strong mid-level answer reaches the working design; senior finds what breaks it without being told; staff names the costs and what they would watch.

GenAI and AI infrastructure questions are still written as chapters, with HLD's files: see [writing-solutions.md](writing-solutions.md).
