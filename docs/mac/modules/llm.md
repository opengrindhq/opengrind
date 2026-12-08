# OpenGrindLLM: chat model clients

Five `ChatModel` implementations: the Claude Messages API, Gemini's `generateContent`, OpenAI's Responses API, an OpenAI-compatible client (local servers and the hosted OpenRouter and Groq), and a scripted fake for tests. Each role picks its provider and model on its own. This page keeps what the code can't say: where each rule came from, how the API documentation's ambiguities were resolved, what a recorded interview taught, the roads not taken, and what is still unverified.

The rules come from the Claude API documentation bundled with Claude Code 2.1.309 (the `claude-api` skill: `prompt-caching.md`, `models.md`, `model-migration.md`, `error-codes.md`, `api-version-migration.md`, `curl/examples.md`). The client is tested against a mock server and was checked with real requests to the API.

## What the recorded interview taught

The lessons come from one recorded interview: 29 talker calls on `claude-haiku-5-5`, 67 thinker calls on `claude-sonnet-5-5` and one Opus report.

- **Turn-scoped system messages worked natively on Haiku 5.5.** No request was logged as failing, and the token counts only fit the native form: uncached input stayed at ~0.9–1.2K per call (the state message, rendered after the breakpoint) while cache reads grew by ~100 tokens a turn (6,461 → 9,047), the size of one exchange. Folded state blocks would have stayed in the history and grown the cached part by ~1K a turn. So ambiguities 1 and 2 below resolved in favour of the native form for this account. This is an inference: nothing logs which mode the client ended in (`ChatModelFactory.talkerSystemMessageMode` exists but nothing reads it).
- **Priming and the prompt cache work.** The very first talker call read 6,461 tokens from cache and wrote 12, so the pre-warm during preparation had written what real traffic reads (thinking and effort matched). Every later call read 6.5–9K and wrote under 140.
- **Haiku's first byte was 0.92 s median** (0.72–1.41 s), against a 0.3 s network round trip. It is the largest stage of the turn (architecture.md § Latency budget).
- **A report is a long call:** 18.5K input, 4,996 output tokens (thinking included), 49 s at effort high. The limit stays at 64K: thinking counts toward it, the API guide asks for at least 64K at xhigh or max, and unused headroom costs nothing.

## Claude Messages API

### What is never sent, and what is checked before sending

Never sent: `temperature`, `top_p`, `top_k` (on API version `2026-10-21` any of them is a 400 on every model, so `ChatRequest` has no such fields), and assistant prefill (Haiku 5.5 rejects it with a 400; a request ending in an assistant turn fails locally).

Checked locally, each failing with `ChatModelError.unsupportedFeature` instead of spending a round trip on a certain 400: prefill; thinking off above effort `high` on Haiku and Sonnet 5.5; and system-message placement (must follow a user message, be last or be followed by an assistant message, never first). The placement check matters beyond the saved round trip: a misplaced system message gets a 400 that mentions "system", which would be read as "this model doesn't support system messages" and flip the client into its fallback for the rest of the session. So a prompt-builder bug can't silently degrade a session.

At most four `cache_control` markers are sent (the API limit). The talker uses two (system prompt, latest user turn), and so does the thinker (system prompt, the last block of its log), so the trimming rule (system prompt first, then the most recent) is a guard against engine bugs, not a normal path.

### Stream

- **An event left unterminated when the body ends is dispatched**, not dropped as the WHATWG rules say, so a server that forgets the final blank line doesn't lose `message_stop`.
- A body that ends with neither `message_stop` nor a stop reason is a transport error, retryable if no text was delivered.
- `.firstByte` latency is measured from the start of the call, key lookup and retries included: it is the wait the candidate actually experiences, not the server's.
- On `stop_reason: "refusal"` the docs say to discard partial output, so callers never speak or replay it.
- `message_delta` usage fields replace the `message_start` ones (they are cumulative). The documented example shows only `output_tokens`; treating every present field as cumulative is right whichever subset the server sends.

### Errors and retries

`ChatModelError` is a `LocalizedError`, so whoever shows it gets a sentence that says what to do rather than a type name.

Retried, on the same model only, before any text: failures sorted as temporary (`ModelFailureKind`, § Failures below), among them 429, 500, 529, 502–504 (proxies), 408 (OpenRouter's and Gemini's timeout), 498 (Groq's flex tier at capacity), mid-stream `overloaded_error` / `rate_limit_error` / `api_error`, network failures and truncated streams. A 429 that is really out of credit (OpenAI's `insufficient_quota` codes, Anthropic's spend cap, a Gemini daily quota) is never retried. If `retry-after` asks for more than the policy allows, or more than its total wait cap has left, the client gives up at once. No backup model is ever tried.

**The retry cap.** The talker retries twice and waits at most 3 s in all (`RetryPolicy.talkerWaitCap`): about one beat of a conversation's silence, enough for a 429's typical one-second `retry-after` and an overload's first backoff, and short enough that a failing model pauses the room within ~4 s of the candidate going quiet. Rejected: one retry with a 1 s cap, because it gave up on a 429 asking for 2 s. The thinker, report and dossier keep three retries with at most 30 s of waiting: nobody waits on them in silence.

**Why the talker never retries after text:** by then the deltas may be in the TTS queue or already spoken, and a silent retry would speak the opening twice. The engine sees the error and decides. That reason is the talker's alone. Rejected: the same rule for every call, because a multi-minute Opus report hit by an overload once its JSON had started would fail outright, though nobody had seen a word of it. The thinker, the report and the CLI's simulated candidate read only the finished answer, so for them a retry after text is invisible and they use `.background`. The dossier stays on `.standard` because its progress display reads the deltas and would count a restarted answer twice. A retry after text bills the failed attempt's output tokens without counting them in the cost summary.

### Mid-conversation system messages and the fallback

The engine puts the live state in a turn-scoped system message. The client starts native and steps down on its own when the API says no: `native` → `foldTurnScoped` (durable system messages stay, turn-scoped ones are folded) → `foldAll`. "Folded" means appended to the user turn as an `<interviewer_state>` block, with earlier copies left where they were so the history stays append-only and the cache keeps matching. That is the documented no-beta form of a per-turn reminder ("leave earlier copies in place — the model acts on the newest one").

- **Why two levels:** the turn-scoped form is a separate beta (the Opus 5.5 section calls it "a limited beta") while plain `role: "system"` is GA on all three models. An account without the beta should still get operator authority for durable messages such as recorded clarifications, which is the point of the system role (text in a user turn "can be forged by anything that writes to user-visible input").
- **Escalation is matched narrowly**, on HTTP 400 only and only if the request contained what the error names: "role" and "system" together (documented: ``role 'system' is not supported on this model``) → `foldAll`; `clear_at` or the beta name (documented generic: ``Unexpected value(s) … for the `anthropic-beta` header.``) → `foldTurnScoped`. Unrelated 400s ("roles must alternate") never trigger it. If the real wording differs, the fallback doesn't fire and the error surfaces, which is the safer failure.
- **The mode is per client instance**, kept for its life: talker and thinker learn independently, and a new session tries native again in case the account gained the beta.
- **The talker prompt explains the folded block** in every mode (only the newest block is current, and it is never the candidate's words). It can't be added only when folding: priming builds the prompt without knowing the mode, and a client that falls back mid-session would change the cached system prompt. Each block also opens with "Live state for this turn only (the candidate can't see it)".
- **Fold keeps every earlier copy** rather than only the latest. Dropping old copies would change earlier bytes on every turn and miss the cache from there on, which is exactly what turn-scoped messages exist to avoid. The cost is that old blocks keep being sent, at 0.1× as cache reads.
- **The thinker's state is a durable system message**: each thinker request is its log, as one user message with the breakpoint on its last block, then the state, last. Durable rather than turn-scoped because no next user message ever comes, and it needs no beta, so `foldTurnScoped` leaves it native. Under `foldAll` it is wrapped in `<interviewer_state>` after the log's blocks, the breakpoint staying on the log; thinker.md doesn't explain the tag, which only a model without system messages would see. `AnthropicWireTests.thinkerLogIsCachedAndItsStateFollowsUncached` pins the three shapes.

### Cache priming

`prompt-caching.md` § Pre-warming documents `max_tokens: 0`: the API runs prefill, writes the cache at the breakpoints and returns no content, with no output billed. Its rejected combinations shape the request: `stream: true` and `output_config.format` are both 400s with `max_tokens: 0`, so `stream` is omitted and the format dropped. `thinking` and `effort` are kept, because both are rendered into the prompt and a pre-warm with different settings writes an entry real traffic never reads. A 400 that mentions `max_tokens` retries once with `max_tokens: 1`, the older workaround; a guard, not a known behaviour.

The 5-minute TTL counts from the last request that read the entry, so a long silent coding stretch lets it lapse. The session primes during preparation and its `TalkerCacheKeeper` re-primes with the talker's last request after four idle minutes (modules/session.md § Keeping the talker's cache warm). Rejected: the 1-hour TTL, at twice the write price for every write to cover an occasional gap.

### Connection warm-up

`GET /v1/models?limit=1` with the key, before the interview: it opens TLS and HTTP/2 in the shared session's pool so the first talker request skips the handshake, costs no tokens, and doubles as a key check. Measured from the development Mac, the edge connect is ~7 ms and the round trip to the API servers 0.275–0.343 s; the handshake is what warm-up saves. Rejected: an unauthenticated `HEAD /` (opens the connection but proves nothing about the key), and a one-token message (costs money and needs a model choice).

### Transport

One ephemeral `URLSession` for every client, so talker, thinker and warm-up share one HTTP/2 connection. `waitsForConnectivity` is off (fail fast: an interview can't wait for Wi-Fi to come back); the resource timeout is 900 s because an Opus dossier can stream for minutes; the 60 s per-request idle timeout bounds a stall, not a long answer, since the API sends `ping` events while a model thinks. Tests show the mock server sees a cancelled stream stop within 500 ms of `Task.cancel()` (in practice ~20 ms).

## Per-model capability table

Keyed by exact model ID: these IDs have no dated variants, and prefix matching would be wrong (`claude-opus-5-5` starts with `claude-opus-5`, a collision the docs call out).

| Model | Thinking "off" becomes | Effort allowed with thinking off | Default effort (API) | Source |
|---|---|---|---|---|
| `claude-haiku-5-5` | `{"type":"disabled"}` | low, medium, high (xhigh/max → 400) | medium | model-migration.md § Migrating to Claude Haiku 5.5 ("Turning thinking off is still accepted, with limits"); error-codes.md, Haiku 5.5 bullet |
| `claude-sonnet-5-5` | `{"type":"between_tools"}` | low, medium, high | high | model-migration.md § Migrating to Claude Sonnet 5.5, breaking change 1 (`disabled` is a 400 pointing at `between_tools`) |
| `claude-opus-5-5` | omitted: thinking can't be turned off | n/a | medium | model-migration.md § Migrating to Claude Opus 5.5, breaking change 1 (`disabled` and budgets are 400s at every effort) |
| anything else | passed through | not checked | — | the API decides |

Consequences worth knowing when choosing settings:
- On Opus 5.5, "thinking off" silently means adaptive thinking at the requested effort, and thinking counts toward `max_tokens`. An Opus talker with the engine's 250-token cap could think its way to the cap and say nothing, which the engine reads as `[WAIT]`. The session gives a thinking talker 16K tokens (64K at xhigh and max), and Settings' talker caption says how the chosen model actually runs.
- On Sonnet 5.5, `between_tools` takes no other `thinking` fields and forbids per-message effort changes; the migration guide prefers adaptive thinking at `low` over it. The thinker uses adaptive, so this matters only if someone points the talker at Sonnet.
- On Haiku 5.5 with thinking on (adaptive or the provider default), thinking blocks count toward `max_tokens` and can use up a 250-token cap before any text.
- All three: no sampling parameters, no prefill, forced `tool_choice` rejected on Opus and Sonnet 5.5, a 512-token minimum cacheable prefix, `stop_reason: "refusal"` possible.

## Documentation ambiguities and how they were resolved

1. **Does Haiku 5.5 support mid-conversation system messages?** `prompt-caching.md` lists the supported models without Haiku 5.5; `model-migration.md` says Haiku 5.5 has "mid-conversation system messages (no beta header), turn-scoped reminders". Resolved by sending the native form with the 400 fallback behind it. The recorded interview ran natively (above).
2. **Is the `clear_at` beta available to every account?** The Fable 5.1 section says "same models and platforms"; the Opus 5.5 section says "a limited beta". Resolved by the two-level fallback. Available on the test account, by the same inference.
3. **Exact wording of the 400s.** Only the two quoted above are documented, hence the narrow match. Still unseen, since nothing has failed.
4. **String or block content for a system message.** Every example uses a string; the per-message effort form uses `"content": []`, so blocks are accepted. The client sends the string form, and blocks only when a `cache_control` is needed.
5. **Runs of system messages.** "Must follow a user message" doesn't say whether a second may follow the first. The local check treats a run after a user turn as one slot. Unchecked.
6. **`max_tokens: 0` with structured output** is rejected, so priming drops the format. Whether the format is part of the cached prefix isn't documented; it only matters for priming the thinker, which isn't latency-critical.
7. **`signature_delta`.** The curl example shows only text events; the preserved-thinking guide names "a hand-rolled stream parser that loses the `signature_delta`" as a cause of 400s. Signatures are appended across deltas, and thinking blocks with empty text are kept (the signature carries the reasoning).
8. **`cache_control` on thinking blocks** isn't allowed, and "a modified thinking block is its own 400". A breakpoint walks back to the nearest block that can carry one.
9. **The mid-stream error format** isn't shown; the client reads an `error` event with the same shape as an error body.
10. **Retryable statuses.** The brief said 429/529; the error table also marks 500 retryable, and 502–504 come from proxies. All are retried before output, each bounded by the policy.

The thinker sends no thinking blocks back (no reply is replayed), which the preserved-thinking keep list allows. Items 7 and 8 matter only for the CLI's simulated candidate, the one role that still replays replies verbatim.

## Roads not taken

- **No SDK.** There is no official Swift SDK, and a community one would need turn-scoped system messages, `between_tools` and `max_tokens: 0` before it was usable, with the fallback logic still on top. The Messages API over HTTP is small enough to own (~1,700 lines for both clients and the fake, doc comments included).
- **A `final class` with a `Mutex`, not an actor.** The only mutable state is the system-message mode. `stream` returns synchronously anyway, and an actor would run the SSE parsing of concurrent talker and thinker streams on one executor.
- **`URLSessionDataDelegate`, not `URLSession.bytes(for:)`.** `AsyncBytes` yields one byte per `next()` and its cancellation is implicit; the delegate gives chunks as they arrive and an explicit `task.cancel()` in the stream's termination handler, which barge-in depends on.
- **Byte-level SSE parsing.** Lines are split on bytes and decoded only when complete; `\r` and `\n` never occur inside a multi-byte UTF-8 sequence, so a chunk boundary inside "é" can't corrupt text. Parser plus accumulator: 17 µs per event in release (2,006 events, 248 KB, M5 Pro), ~1 ms for a talker reply against a ~300 ms network hop. Not worth optimising.
- **Sorted keys on the wire.** The API doesn't care, but identical requests become identical bytes, so the payload-diff method of finding a cache invalidator (prompt-caching.md § Finding the invalidator) works on our logs.
- **Retry policy per client, not per request.** The contract has no per-request budget; talker and background roles get separate client instances that still share the connection.

## Gemini (`generateContent`)

Written from the Gemini API reference (`generate-content`) and its text-generation, structured-output, thinking, caching and pricing pages, and tested only against a mock server: **no request has reached the real API yet.**

- **Why `generateContent` and not the Interactions API.** Google's guides now lead with `/v1beta/interactions` (snake_case, `steps`, `system_instruction` as a string), but `generateContent` is still documented, isn't marked deprecated, and is the shape the brief named. The client is small enough to move if it is retired.
- **System messages are always folded** (`foldAll`): there is no mid-conversation system role. Earlier copies stay in the history so it stays append-only. The cost of that: the per-turn state accumulates in the prompt, as it did on the local server (~850 tokens a talker turn against ~100 on Claude), so a 45-minute talker prompt can pass 50K tokens. Implicit caching should make most of that 0.1× cache reads; unmeasured.
- **Caching is implicit only.** No breakpoints exist; a repeated prefix is discounted automatically once it is at least 4,096 tokens on 4 Argon, 3.8/3.6 Flash and 3.1 Pro (Flash-Lite isn't listed). The talker's ~7K frozen prefix clears that; nothing is primed, and `TalkerCacheKeeper` does nothing for a Gemini talker. Rejected: explicit `cachedContents` (an extra call, storage billed per hour, and not offered on 4 Argon at all). **4 Argon quirk:** in multi-turn use the whole previous request is cached only if the new one adds at least 2,050 tokens; smaller additions re-read the last 2,050 at the full input price. A talker turn adds far less, which is one more reason Argon is never the recommended talker.
- **Thinking.** Gemini 3 and 4 take `thinkingLevel`; none of them can switch thinking off. 4 Argon and 3.8 Flash answer `minimal` with an error, so "thinking off" is their lowest level, `low`; Flash-Lite and 3.6 Flash go down to `minimal`, which "does not guarantee thinking is off". 2.5 takes `thinkingBudget` (0 turns it off on Flash and Flash-Lite only); efforts aren't mapped to budgets there, the model's dynamic default is used. Thinking counts toward `maxOutputTokens` and is billed as output (`thoughtsTokenCount`), so every Gemini talker gets the raised 16K cap (`OpenGrindSettings.engineSettings`). An id not in the table gets low/medium/high if it looks like Gemini 3 or 4, nothing otherwise (`thinkingConfig` on a non-thinking model is an error).
- **Sampling is never sent**: "Gemini 4 and Gemini 3.6+ models ignore custom values for temperature, top_p and top_k" with a deprecation header, and the page warns they will become 400s.
- **Structured output** is `responseMimeType: application/json` with `responseJsonSchema` (JSON Schema, type arrays with null, `anyOf`, `additionalProperties`). The REST examples on the structured-output page use a newer `responseFormat.text.schema` instead; the client sends the SDK field and, on a 400 that mentions the schema, moves the schema into the system instruction for the rest of the instance's life (prompted JSON, as the local client does), keeping the MIME type.
- **Usage**: `promptTokenCount` includes `cachedContentTokenCount`; it is mapped to Claude's meaning (input excludes cache reads) and thoughts are added to output, so cost lines read alike across providers.
- **Finish reasons**: `STOP` (also a matched stop sequence) is end of turn, `MAX_TOKENS` the limit, and every blocking reason (`SAFETY`, `RECITATION`, `PROHIBITED_CONTENT`, `SPII`, `BLOCKLIST`, a `promptFeedback.blockReason`) a refusal, so its partial text is discarded like Claude's. The stream has no end event of its own: a body that ends without a finish reason is a truncated stream.
- **Errors**: `{"error": {code, message, status}}`, sometimes wrapped in a one-element list; `status` (`RESOURCE_EXHAUSTED`) becomes the error type. A `RetryInfo` detail's `retryDelay` counts as `retry-after`, so a free-tier quota error that asks for 40 s isn't waited for by the talker.
- **Output limit**: 65,536 per streaming request on 4 Argon (the docs); the same is assumed for the Flash models from OpenRouter's listing. Requests are capped to it.

## OpenAI (Responses API)

Written from the API reference's `create` and streaming-events pages (fetched as Markdown), the reasoning, structured-outputs and prompt-caching guides, and the pricing page; mock server only, **unverified against the real API.**

- **`store: false`.** Every request carries its own context, so nothing needs to be kept on OpenAI's side (the default keeps responses for 30 days).
- **System prompt as the opening developer message, not `instructions`**: only an input block can carry a cache breakpoint, and the end of the initial developer messages is always a cache lookup boundary. Durable system messages (the thinker's state) are developer messages where they stand; turn-scoped ones are folded into their user turn (`foldTurnScoped`), earlier copies kept, for the same append-only reason as Gemini.
- **Caching.** On GPT-5.6 and later a cached prefix can only be matched at a breakpoint or a message ending of the new request. The talker is fine with the implicit breakpoint (each turn ends a user message), but the thinker's log grows by a block per run *inside one user message*, so a request with a breakpoint only on its last block could never match the previous run's prefix. Every block of a user message that carries a breakpoint gets an explicit `prompt_cache_breakpoint` (newest first, at most 50, the lookup window). Only the latest three are written, at 1.25× input (30-minute lifetime); hits are 0.1× (0.05× on 6.1 Sol and Terra). `prompt_cache_key` is `opengrind-<role>`. Not used: the 12-hour lifetime (2.5× writes) and `prompt_cache_options.prewarm`, which could prime the talker like Claude's `max_tokens: 0`; the first talker turn pays a cold prefill instead.
- **Reasoning**: `reasoning.effort`, from the model's own list. Only Terra and Luna take `none`; Astra answers `none` with a 400 and Sol doesn't take it, so their "off" is `low`, and their talker gets the raised cap (reasoning counts toward `max_output_tokens`, whose minimum is 16).
- **Structured output** is a strict `json_schema` text format; the app's schemas were already built to Claude's strict rules (every property required, `additionalProperties: false`, optional as `anyOf [T, null]`), which are OpenAI's too.
- **No stop sequences**: the Responses API has none. Nothing in the engine sends them today.
- **Stream**: `response.output_text.delta` carries text; the terminal event is `response.completed` or `response.incomplete` (`max_output_tokens` → max tokens, `content_filter` → refusal); `response.failed` and `error` are failures, mapped to an HTTP status by code (`rate_limit_exceeded` 429, `server_error` 500). A refusal arrives as `response.refusal.delta` or a `refusal` content part and is never spoken. No `[DONE]` is documented; one is ignored if it comes.
- **Usage**: `input_tokens` includes `cached_tokens` and `cache_write_tokens`; mapped to Claude's meaning. Reasoning tokens are already in `output_tokens`.
- **Fallbacks, once each per instance**, matched on the field a 400 names (its `param` is appended to the message when the message doesn't say it): explicit breakpoints dropped (models before 5.6 don't take them), `reasoning` dropped (a model without it), the schema moved into the developer message.

## Hosted OpenAI-compatible providers (OpenRouter, Groq)

The local client at a fixed address with a key, no sampling, and the schema only in `response_format` (hosted servers honour it; the local fallback to prompted JSON still catches one that refuses).

- **Reasoning**: Groq takes a top-level `reasoning_effort` (GPT-OSS low/medium/high, never off; Qwen3.8 27B also `none`; Llama nothing); OpenRouter normalises `reasoning: {effort}` across vendors and documents `none` to turn it off, which a model with mandatory reasoning rejects. A 4xx naming "reasoning" stops it being sent by that instance.
- **Output limits** from Groq's and OpenRouter's listings are enforced by capping `max_tokens`: Groq's Qwen3.8 27B stops at 16,384, so a request asking for more would otherwise be a 400.
- **OpenRouter** adds a hop on the speaking path, and the client sends no `cache_control`, so Claude models through it are never cached (fine for a one-call report; expensive for a thinker). Gemini and OpenAI models cache implicitly there too. Its listed price for Gemini 3.8 Flash is 10% above Google's; the price table has OpenRouter's own figures where they differ.
- **Groq's prompt-cache discount** isn't on its models page, so cache hits are priced as input (an overestimate if there is one). Llama 3.3 70B shows "contact sales" and has no price.

## Through the plan's server

A plan role uses the Claude, OpenAI-compatible or Gemini client unchanged, at `{planBase}/v1/ai/<format>`, with the session where the key goes and in that client's own key header, and two extra headers on every call (`OpenGrind-Client`, `OpenGrind-Role`) that `Configuration.extraHeaders` carries; a header a client sets itself is never overridden. The plan's own refusals are `{error: {code, message}}` with no type, so each client falls back to `error.code` as the error type: that is how `used_up`, `daily_limit` and `wrong_model` reach the failure text. A provider's own error passes through in its own shape and is read in its own shape.

- **No warm-up on the plan, but the cache is still primed.** The plan has no model-list route to open a connection with, so a plan talker skips the warm-up; its Claude route has a prompt cache, so preparation primes it. The two are separate gates in the session (`prepareConnection`): Rejected: one gate for both, because a plan talker would silently get no priming.
- **`wrong_model` is handled by a wrapper, not the clients** (`PlanRoutedModel`): it asks the plan for its table again, rebuilds that role's client for the new model and repeats the call once, before any output. The model sent is always the plan's current choice for the role, and the request's effort and (for the speaking role) token budget are recomputed from it, since the engine fixed them at the start for the old model. A failure while asking again (a 401, no plan) is what the person is told, not the wrong-model answer that led to it. The clients read the session through a shared holder on every request, so a sign-in after a 401 reaches a Retry on a client built earlier.
- **DeepSeek has no provider.** `deepseek/deepseek-v4.1-flash-1017` is an OpenRouter catalogue entry. OpenRouter's model list says it takes `none`, `low`, `high` and `max` and isn't mandatory, so a fast role turns thinking off with `reasoning: {"effort": "none"}`; a medium effort is sent as `low`, the highest level at or below it. Its price is OpenRouter's listed one, which is its cheapest seller's.

## Model catalogue and recommendations

`ModelCatalog` (OpenGrindSession) holds the words and limits; prices come from `Pricing` and reasoning settings from the clients' own tables, so the Models pane can't promise what the wire won't send. Facts were gathered on 30 Oct 2026 from the providers' model and pricing pages; the dates in the price table (Argon doubles on 1 Dec 2026, 3.8/3.6 Flash on 1 Jan 2027) are applied by the date of each call.

- **Only Haiku 5.5's talker latency is measured** (0.92 s median first byte). Every other talker recommendation is a guess from the provider's description and says "unmeasured" in its reason; `opengrind bench llm --role talker` with `--talker-provider` measures one.
- **Why these picks.** Talker: the fastest tier that can run with reasoning off or minimal (Flash-Lite, Terra with `none`, GPT-OSS 20B). Thinker: the most capable mid-price model (3.8 Flash, 6.1 Sol, GPT-OSS 120B), because it makes most of the calls (67 of 97 calls in the recorded interview), so its cost grows with them. Report: the strongest model, since it is one long call where depth matters and caching doesn't. OpenAI's report is Sol rather than Astra, at a fifth of the price for one call.
- **Presets**: "Best: Claude" is the defaults; "Budget: Gemini" needs one AI Studio key; "Mixed" keeps the measured Haiku talker and moves the thinker, the main cost, to 3.8 Flash.
- **A role remembers its model per provider** (`ModelSettings.previous`), so trying Gemini and switching back restores what was there; the version 1 → 2 migration puts the Claude model of a formerly local role there too.

## Pictures (the whiteboard)

`ChatModel.acceptsImages(model:)` decides who is sent a picture; the engine and the report never send one where it says no (a picture to a text-only model is a 400).

- **Yes only for cloud models the profile tables know**: Claude (`AnthropicModelProfile.known`), Gemini (`GeminiModelProfile.known`, `models/` prefix or not), OpenAI (`OpenAIModelProfile.known` and their dated snapshots). The catalogue's cloud models are all in those tables (`BoardSessionTests` checks). An unknown id says no even on a provider whose models all see: a typed id may be a text-only or embedding model, and the cost of a wrong yes is a failed turn while a wrong no is only a note. Rejected: matching families by prefix for Claude and Gemini (one table to keep, not two).
- **No for every OpenAI-compatible server**, local or hosted: the model behind it may be anything, and the server doesn't say. OpenRouter's Claude and Gemini ids could see, but would be a second table to keep in step with OpenRouter's naming; OpenRouter is for one-call roles anyway.
- **Wire forms**: Claude an `image` block with a base64 `source`, carrying `cache_control` like any block. Gemini an `inline_data` part (`mime_type`, `data`), snake_case as the image-understanding page writes it although the rest of the body is camelCase; the API's JSON accepts either, unverified on this endpoint. OpenAI Responses an `input_image` with a `data:` URL and `detail: high`: lower detail shrinks the picture, and handwriting is what the board-reading test showed goes first. Chat completions turn a user message with a picture into content parts (`text` and `image_url` with a `data:` URL), and only that message: every other message stays a plain string for templates that can't render arrays. Nothing sends it today (`acceptsImages` is false there); it exists so a vision server can be switched on by one line.
- **No cache breakpoint on an OpenAI `input_image`.** The prompt-caching guide documents `prompt_cache_breakpoint` on text input; the thinker's log puts every picture right after a text block that carries one, so nothing is lost.
- **Unverified (no key may be used):** every one of these against the real APIs, and what each provider bills for a picture. Claude's documented rule is about width × height / 750 tokens (session.md § Report cost estimate); Gemini and OpenAI count tiles of their own, not estimated here.

## OpenAI-compatible client

- **Content is a plain string** (several local chat templates can't render the array form) except in a turn that carries a picture (§ Pictures), and **system messages are always folded**: local servers have no mid-conversation system role, and their templates usually allow a system message only first.
- **`configuration.model` wins over the request's**, because the engine's requests carry a Claude model ID when a local server is swapped in.
- **Usage is mapped to Claude's meaning**: OpenAI's `prompt_tokens` includes cached tokens, Claude's `input_tokens` doesn't. Mapping keeps cost and cache logs comparable across providers.
- **Sampling is per client, not per request.** Without it a local server decodes as its command line says, and `mlx_lm.server` defaults to greedy: a 4B talker in a simulated interview answered four turns in a row with its nudge line verbatim. The settings send Qwen's recommendation for its Instruct models (0.7 / 0.8 / 20). `top_k` isn't in the OpenAI protocol; it goes at the top level, where servers built for local models read it. Rejected: sampling in `ChatRequest` (a Core contract change every Claude path would have to strip again), and only documenting server flags (an app user pointing at a server started with defaults would get the loop).
- **`<think>` stripping** holds back any tail that could be the start of a tag, so a tag split across chunks is never half-emitted. An unclosed `<think>` swallows the rest of the reply: half a thought spoken aloud is worse than nothing. Whitespace after `</think>` is dropped (it would reach TTS as a pause). Only the exact lowercase tags; none of the target models use variants.

### Structured output

- **The schema goes in the prompt by default.** `mlx_lm.server` 0.32 accepts `response_format` and ignores it without an error (found in simulated interviews), so a client that only sends the field never learns, and the thinker and report prompts, which don't list their fields, leave the model guessing. The cost is the schema's text in every structured request (4,850 characters for the notebook, 2,011 for the report, 405 for the candidate's move), absorbed by the server's prefix cache after the first call. Rejected: probing whether a server honours the schema (a model call per session, and it can't tell "ignored" from "complied by chance"); doing it per role in the session (every other user of the client would keep the bug).
- **A server that rejects `response_format`** (a 4xx other than 401/403/404/408/429, or any error naming it) gets the request again without it, and the instance keeps doing that. The heuristic is broad because servers word this every possible way; an unrelated 4xx on a schema request just flips the instance to prompted JSON, which still works.

## ScriptedChatModel

Calls are recorded and dequeued synchronously inside `stream()`, so the order of calls is the script's order even when streams are consumed concurrently. Text streams in word-sized deltas that keep their whitespace, so a sentence segmenter downstream sees realistic boundaries.

## How it was tested

Against a `URLProtocol` mock server, one per test with its own host and transport so parallel tests share nothing. SSE bodies are cut at awkward sizes and with CRLF; because URLSession may coalesce chunks before the delegate sees them, the parser also has tests that split a stream at every byte offset with LF, CRLF and CR endings. A timing test proves deltas reach the caller while the response is still streaming. Mutation checks: replacing `task.cancel()` in the termination handler with a no-op fails the three cancellation tests; the schema-in-prompt condition reduced to the fallback, `top_k` not rendered, and a retry after text refused for every policy each fail their tests.

The Gemini and OpenAI clients were written from the documentation and have only these tests: request bodies compared whole, streams cut at awkward sizes with thought parts and keep-alives mixed in, usage mapping, every finish reason and error shape, each fallback firing once, the output caps. The bodies in their fixtures are the documented examples, not captured traffic.

## Failures

Every client's error ends up as a `ChatModelError`; `ModelFailureKind.classify(_:family:)` sorts it, with the provider family from the client's `providerName`, because one status means different things at different providers. The bodies below are from each provider's error docs; `ProviderFailureTests` replays them through the real clients.

- **Claude** (`{"type":"error","error":{"type","message"}}`): an empty account answers **400** `invalid_request_error` "Your credit balance is too low…" (widely reported; not in the error table), a spend limit you set is a 400 "You have reached your specified API usage limits", and the tier's monthly spend cap is a **429 `rate_limit_error`** like any rate limit, told apart only by `error.details.error_code: enforced_spend_limit_reached` and the missing `retry-after`. The client appends that code to the message so the sorting sees it. 402 `billing_error` exists too. 403 `permission_error` is a model the key can't use; 504 `timeout_error` and 529 are temporary.
- **OpenAI** (`{"error":{"message","type","param","code"}}`): `code` is the precise name and `type` only a category ("tokens", "requests", "invalid_request_error"), so the compatible clients keep `code` when it is a string. Out of credit: `insufficient_quota`, `credit_balance_exhausted`, `organization_spend_limit_exceeded`, `project_spend_limit_exceeded`, `organization_usage_limit_exceeded`, all 429s. Temporary: `rate_limit_exceeded`, `slow_down`, 503 `server_is_overloaded`. `model_not_found` (404), `invalid_api_key` (401), `context_length_exceeded` (400).
- **Gemini** (`{"error":{"code","message","status","details"}}`): a 429 `RESOURCE_EXHAUSTED` reads "You exceeded your current quota, please check your plan and billing details" for a per-minute limit and a used-up daily quota alike; only the `QuotaFailure` detail's quota id ("…PerDay…" vs "…PerMinute…") tells them apart, so the client appends the ids to the message. An invalid key is a **400** `INVALID_ARGUMENT` "API key not valid" (`API_KEY_INVALID`), not a 401; a leaked key is a 403; `FAILED_PRECONDITION` is billing; 402 is prepaid credit; 404 `NOT_FOUND` "…is not found for API version v1beta, or is not supported for generateContent".
- **OpenRouter** (`{"error":{"code":<status>,"message","metadata"}}`): `code` is a number, so the type comes from `metadata.error_type` when present. 402 is no credits; 403 is a missing permission or a **moderation flag** (`metadata.reasons`), sorted as blocked by its words; 408, 429, 502, 503 are temporary. After the 200, a failure arrives as a chunk with a top-level `error` and `finish_reason: "error"`; its `code` is taken as the status.
- **Groq** (OpenAI's shape): `model_not_found` 404 ("does not exist or you do not have access to it"), 413 too large, 498 flex tier at capacity (temporary).
- **Ollama** (`{"error":"message"}`): 404 "model 'x' not found, try pulling it first" is a model to pull; a refused connection is the server not running. **LM Studio**: "No models loaded…" (`model_not_found`) is a server with nothing loaded, not a missing model. `mlx_lm.server`'s 404 "generation thread died" is a crashed server.

## Unverified

- **Real failing bodies.** Every failure above was decoded from bodies shaped like the documented ones; none came from a real failing request, so the wordings that pick credit, context and moderation out of a 400 or 403 may miss what servers actually send (a miss reads as "unknown" and still pauses with Retry and Switch model). The Claude "credit balance is too low" text and LM Studio's "No models loaded" are from reports, not the providers' error tables.
- The model lists used before starting (Claude `GET /v1/models?limit=1000`, OpenAI and Groq `GET /models`, Gemini `models.list?pageSize=1000`, OpenRouter's public list, Ollama `/api/tags`, LM Studio `/v1/models`): one page each, never paginated, and matched with dated snapshots ("claude-sonnet-4-5-20250929" for "claude-sonnet-4-5"), Gemini's `models/` prefix and Ollama's `:latest`. A list that names a usable model differently would wrongly block.

Every Gemini, OpenAI, OpenRouter and Groq path above is tested against a mock server only; none has made a real request. In particular:

- Gemini: that `responseJsonSchema` is accepted next to `responseMimeType` on `generateContent` (the REST page shows `responseFormat`), the 400 wordings the fallbacks match, implicit cache hits on the folded talker history, and Flash's 65,536 output limit.
- OpenAI: explicit `prompt_cache_breakpoint`s on every log block, and that the thinker's second run reads the first run's prefix; the 400 wording for unsupported parameters; a developer message after the last user turn.
- OpenRouter's `GET /api/v1/key` as a key check (documented on its limits page), and `reasoning.effort: none` on Claude models through it.
- Talker latency of every model but Haiku 5.5.
- The plan's three routes (`formats/plan.yaml`): no plan server exists yet, so the headers, the error shape, the `wrong_model` repeat and the paths are checked against a mock only. That OpenRouter takes `reasoning.effort: none` for the DeepSeek entry is from its documentation and model list, not a call.

1. The exact 400 texts for an unsupported system role or beta (nothing has failed yet).
2. HTTP/2 reuse after `warmUp()`: log `URLSessionTaskMetrics`' `networkProtocolName` (expect `h2`) and `isReusedConnection` on the first talker request. Not logged today.
3. A run of two system messages after one user turn (ambiguity 5).
4. `stream_options` and per-request sampling on the installed `mlx_lm.server`: the simulations set sampling on the server's command line, so the request fields haven't been seen to take effect. Start a server with defaults, send one prompt twice, check the replies differ.
5. The thinker's log cache: from its second call on, each call's cache read should equal the previous call's read plus write, with a write of one log block and about 1K uncached (core.md § What the thinker is sent). A read stuck at the system prompt's ~10.9K means the log's blocks aren't matching.

## Limitations and next steps

- No tool use. `input_json_delta` is assembled so a future tool loop could replay it, but nothing sends tools.
- Only the 5-minute cache TTL.
- `stop_details` (the refusal category) isn't surfaced; the contract has no field for it.
- Log the talker's final `SystemMessageMode` once per session, so the next question like "did it fall back?" is answered by the log, not by arithmetic on token counts.
