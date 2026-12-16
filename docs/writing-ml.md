# Writing an ML design question

Read [writing-stories.md](writing-stories.md) first. This page adds what is particular to ML.

**The example:** `catalog/questions/system-design/ml/ml-payment-fraud-detection/`. **Your folder:** `catalog/questions/system-design/ml/<id>/`. The rubric's six rows are in [catalog-format.md](catalog-format.md), "An ML round"; the interview's phases are in the example's `interview.yaml`.

## Where is your question now?

| Its folder has | Keep | Write |
|---|---|---|
| Nothing yet |  | Every file, from row 1 of the shared page's table |
| Only `question.yaml` and `statement.md` | The id and the title. The statement too, if it passes the check | Every other file, from row 2 on |
| `chapter.html`, `solution.yaml` and `dossier.yaml` (the old solution) | `question.yaml` and `statement.md`. Read the rest for facts, such as the scale and what interviewers push on | Every other file, from row 2 on, with a new `figures.yaml`. Then delete the three old files |
| `outline.yaml` and `solution.md`, but not all of `lesson.yaml`, `interview.yaml` and `practice.yaml` | The story as it is | The missing ones, from the outline, from row 7 of the shared page's table on |
| All of them | Everything | Nothing. Run `jobs/local/local.sh check <id>` and read it once. Change only what is wrong, and keep every file in step with the change |

## What this kind does

- **Usual way in:** a baseline that needs no training, then grow by pressure: what the baseline gets wrong brings the model, and what the model gets wrong brings the rest.
- **The growing map** is the figure `diagram` with two paths: a request being answered, and data becoming the next trained model. The loop between them is the point of the round.
- **Follow one real case** from the request, through the decision, to the label that arrives later and the next model.
- **Few numbers on the page.** An ML question has many sums and few that decide. Aim for about one visible number per 100 words; put the rest behind `{{all-numbers}}`, each with a `how` in plain words.

## What a story covers

Not a list of headings: the ones this question needs, each where the story reaches it.

1. The goal, turned into something a model can learn, and what counts as a yes.
2. Where labels come from, when they arrive, and what is wrong with them.
3. What the model may know at the moment it decides.
4. The simplest baseline, and the case it fails.
5. The model, and why this one.
6. Stages, when scoring everything doesn't fit the deadline. Each stage has a count in and a cost.
7. How it's judged: offline, then in an experiment, with guardrails.
8. Serving inside the time limit, and what happens when a part is down.
9. What drifts, and how we would notice before the labels arrive.
10. The blind spot its own decisions create: it never learns about what it didn't show or didn't allow.

Decide the hard three or four before writing: one about labels or features, one about the model, and one where this problem is hardest.

## Pictures that teach well here

Draw them by hand. The example has most of them.

- One case on its way through the system, with its real values.
- A label timeline: from the decision to the day its label is final.
- One training row, with what was known then and what came later.
- The same few cases ranked two ways, side by side.
- The funnel of stages, with how many go in.
- The loop from a score, to an action, to what we see, to the next model.

The page can't draw a line chart. Draw a curve by hand in a sketch, or use bars. A flow with more than three boxes side by side is too wide.

## What senior readers caught

**Labels and data**

- A label that settles late held back every prediction. Train the fast part once it is final.
- Training on rows the model's own action changed (a block, an offer). Leave them out, or keep a small random share and weight it.
- Labels exist only for what the old system showed. Position isn't the only bias.
- A row rule in the prose and another in the sum ("keep every row where something happened" against "long watches only").
- Features looked up later instead of logged when the model used them.
- A test split by time when one person, shop or product sits on both sides.
- A later model trained on scores from an earlier one that had already seen those rows.

**Judging it**

- Replaying old lists favours the ranker that made them. Say what the replay can and can't show.
- A gap that is noise: give the sample's size, or say it can't decide.
- A quality sample too small to show a slow drop "within weeks", more so once it is split into slices.
- A group left out of a count: cancelled orders, people who never came back, unjudged results.
- People drawn into the test again each week, so one person sits in both arms. Draw once, by a stable hash.
- One gate for everything. A routine refresh needs offline checks, a shadow run and guardrails. A new design needs an experiment.
- "Unbiased" exploration without saying it is randomised and its chances are logged.

**The model and serving**

- Middle values added up as if they were averages. A total is a sum of averages.
- The wrong reason for a choice: "too few examples" at a scale with billions. Check it against the numbers.
- Two chances added where one depends on the other. Multiply them.
- A quantity added to a chance without being scaled first.
- "It breaks" where it's a price: so many cores is a few dozen machines. Say the trade.
- An index or a table that fits in memory until it is rebuilt beside itself.
- A model and the index built from it swapped at different times.
- Peak cores with no headroom.

**The story**

- The main example isn't plausible at the question's own numbers: a new upload with views "within an hour", a customer who turns up three times.
- The case's times or scores differ between a picture and a later step.
- An output with no label, or a label with no output.
- A metric with no word on who computes it, on what data, and what it can't show.

If a system design question covers the same service, the two agree on the scale and on who owns what.
