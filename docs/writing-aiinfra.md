# Writing an AI infrastructure question

Read [writing-stories.md](writing-stories.md) first. This page adds what is particular to AI infrastructure: the machines, memory and scheduling that serve and train models.

**The example:** `catalog/questions/system-design/aiinfra/aiinfra-llm-inference-service/`. **Your folder:** `catalog/questions/system-design/aiinfra/<id>/`. An AI infrastructure story keeps HLD's files and HLD's rubric (`catalog-format.md`, "System design questions").

## Where is your question now?

| Its folder has | Keep | Write |
|---|---|---|
| Only `question.yaml` and `statement.md` | The id and the title. The statement too, if it passes the check | Every other file, from row 2 of the shared page's table on |
| `chapter.html`, `solution.yaml` and `dossier.yaml` (the old solution) | `question.yaml` and `statement.md`. Read the rest for facts, such as the scale and what interviewers push on | Every other file, from row 2 on, with a new `figures.yaml`. Then delete the three old files |
| `outline.yaml` and `solution.md`, but not all of `lesson.yaml`, `interview.yaml` and `practice.yaml` | The story as it is | The missing ones, from the outline, from row 7 of the shared page's table on |
| All of them | Everything | Nothing. Run `jobs/local/local.sh check <id>` and read it once. Change only what is wrong, and keep every file in step with the change |

## What this kind does

- **Usual ways in:** grow by pressure from one request (or one job) on one accelerator, letting each number break the design; or, for a long training job, break every step: a lost machine, a slow one, a full disk, a bad checkpoint.
- **Numbers decide here more than anywhere.** Memory per accelerator, bytes read per token, the attention cache per request, link speeds, the time to load a model. Show the ones a decision turns on; the rest go behind `{{all-numbers}}`, each with a `how` in plain words. Plan them against the cap from the start: this kind runs out first.
- **Follow one real request** next to one load that hurts it: one person's short question while another team sends a surge of long prompts.
- **The growing map** is the figure `diagram`. It gets dense: keep each stage's new parts few, and draw the inside of one machine as its own picture rather than in the map.

## What a story covers

The ones this question needs, each where the story reaches it:

1. What one accelerator holds and how fast it works, for this model: the first sum, and the reason everything after it exists.
2. Splitting the work when one isn't enough, and what the split costs in traffic between them.
3. The phases of the work (reading a prompt, writing tokens; or forward, backward, saving) and which one each limit belongs to.
4. Sharing the hardware: batching, what fits in memory, and admitting only what fits.
5. Fairness between tenants, counted in what is really scarce (tokens, memory, accelerator time), not requests.
6. Scaling: how fast a new machine is ready, and what covers the gap.
7. Failure: a lost machine mid-request or mid-job, and what is lost with it.
8. **Isolation:** how you would prove one tenant never sees another's data, in caches as well as in memory. Every AI infrastructure story that serves more than one team has this step.
9. Cost per unit of work, at the question's own load, including idle and spare machines.

## Pictures that teach well here

- The inside of one accelerator's memory: the model's weights, the caches, what's free, stage by stage as requests arrive.
- A timeline of one batch: which requests are reading, which are writing, where a new one joins.
- Two tenants' requests on a shared machine, before and after a fairness rule.
- A curve, such as speed against batch size. The engine has no line chart yet: draw bars, or a curve by hand in a sketch.
- A failure in time: what was running, what was lost, what resumes and from where.

## What senior readers caught

- Sizing at the average. A long prompt or a full cache is the case that decides.
- Memory sums that leave out the cache, the activations or the copy made while loading a new version.
- Speed quoted from the accelerator's peak instead of what this work reaches. Most serving is limited by reading memory, not by arithmetic.
- A split across machines with no word on the traffic it adds, or on the link it rides.
- A shared cache with no word on who may read an entry. Isolation is shown, not assumed.
- Fairness counted in requests, so one tenant's long prompts take everyone's turn.
- A cold start measured without loading the weights.
- A checkpoint every so often, with no word on the work lost between two of them, or on the time to write one.
