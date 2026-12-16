# Writing a GenAI design question

Read [writing-stories.md](writing-stories.md) first. This page adds what is particular to GenAI: a product built around a model call.

**The example:** `catalog/questions/system-design/genai/genai-retrieval-augmented-generation/`. **Your folder:** `catalog/questions/system-design/genai/<id>/`. A GenAI story keeps HLD's files and HLD's rubric (`catalog-format.md`, "System design questions").

## Where is your question now?

| Its folder has | Keep | Write |
|---|---|---|
| Only `question.yaml` and `statement.md` | The id and the title. The statement too, if it passes the check | Every other file, from row 2 of the shared page's table on |
| `chapter.html`, `solution.yaml` and `dossier.yaml` (the old solution) | `question.yaml` and `statement.md`. Read the rest for facts, such as the scale and what interviewers push on | Every other file, from row 2 on, with a new `figures.yaml`. Then delete the three old files |
| `outline.yaml` and `solution.md`, but not all of `lesson.yaml`, `interview.yaml` and `practice.yaml` | The story as it is | The missing ones, from the outline, from row 7 of the shared page's table on |
| All of them | Everything | Nothing. Run `jobs/local/local.sh check <id>` and read it once. Change only what is wrong, and keep every file in step with the change |

## What this kind does

- **Usual way in:** one model call that does the task, then grow by what breaks it. Follow one user's request through every design, so each new part answers a failure the reader has just seen.
- **Most breaks are examples, not loads.** A wrong, stale or made-up answer moves the story more often than a number does. Use a number only where one decides: the context window against what you'd like to put in it, the time a step takes, the cost of a call at the question's volume.
- **The growing map** is the figure `diagram`, one stage per step, the model call in the middle of it from the first stage.
- **The final design** is the last stage of the map, with the request's path numbered.

## What a story covers

The ones this question needs, each where the story reaches it:

1. What the model alone gets wrong for this task, shown on the running example.
2. Grounding: what the model is given, where it comes from, how it is found, and how each claim points back to it.
3. What the model may see: the user's rights, filtered before the model, never after.
4. Tools, if the product acts: what each may do, what needs a person's yes, and what happens on a bad call.
5. Checking the output: against its sources, against a policy, and saying "I don't know" when nothing supports an answer.
6. **Evaluation:** a fixed set of requests with known answers, what each change is measured on, and the guardrails a release must not break. Every GenAI story has this step: interviewers always ask how you know it got better.
7. Safety: instructions hidden in what the model reads, leaks across users, abuse. Put the likeliest harm in the core and the rest in "Go deeper".
8. Speed and cost: the calls per request, the tokens per call, what is cached or done by a smaller model.
9. Freshness: how a change in the source reaches the answers, and how long that takes.

## Pictures that teach well here

- The request on its way through, with the real text at each stage: the question, the passages found, the prompt, the answer with its sources.
- The same request answered two ways, side by side: before and after a step.
- A passage as it is cut and stored, with what it keeps (its title path, its date, who may read it).
- A short list of results with their scores, before and after re-ranking. A sketch can't draw a ranked list with scores yet: use a `grid` (clean look) for it.
- The evaluation set: a few rows of request, expected answer, and what each version got.

## What senior readers caught

- An answer that sounds right isn't measured as right. Name who judges, on what set, and how big it is.
- A model that grades another model's answers has its own errors. Check the grader on rows a person has judged.
- Access filtered after the search leaks through counts, snippets and timing. Filter inside the search.
- A "safe" prompt is not a defense. Instructions in a source are data: keep the model's power small, and check what it does.
- The context window is a budget, not a bin. Say what is left out when it's full, and in what order.
- A cache keyed on the words of a request returns one user's answer to another. Key it on what the answer depends on.
- A cost per request that leaves out retries, the checker's calls and the long tail of long prompts.
- A source edited at 16:00 is not in the answers at 16:00. Say how long the gap is, and what a user sees inside it.
