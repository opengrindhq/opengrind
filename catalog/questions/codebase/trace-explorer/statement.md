This service reads request traces from log files. Each line of a log is a span: one timed step of one request, in one service. A request that passes through several services leaves several spans, and each span names the span that called it. A line holds seven fields split by spaces, trace, span, parent, service, start, end and status, such as `r1 s3 s1 payments 09:30:00.030 09:30:00.075 ok`; a request's first span has `-` as its parent.

The service answers three questions about the requests it has read:

- which chain of calls held a request up,
- where a request's error began,
- which requests were slowest for a service.

On-call says two of these answers are wrong. They also say that asking for the slowest requests times out on a full day of logs.

You've joined the team that owns it. The tests call `TraceExplorer` in `{{path:explorer}}`:

- `{{sig:add_log}}` takes the whole text of one log file.
- `{{sig:critical_path}}` returns the services on that chain, such as `gateway>payments>card-check`.
- `{{sig:error_origin}}` returns a service, or the empty string when nothing failed.
- `{{sig:slowest}}` returns trace ids, slowest first. A request's time in a service is the sum of its spans there. Requests that took the same time come in order of their ids, compared as text, so `r10` comes before `r9`.

When two calls of a span are equally good choices for the chain, the chain follows the one that came first in the logs. An error began in a span that failed while none of the calls it made failed. If several spans qualify, the answer is the deepest one, the one furthest from the first call; if several are equally deep, it is the one that started earlier.
