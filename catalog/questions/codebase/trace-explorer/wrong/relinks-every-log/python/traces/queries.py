"""The three questions on-call asks about traces.

Each takes the SpanTree and answers from the spans linked to a trace's root.
"""


def critical_path(tree, trace):
    """The chain of calls that held the request up, as services joined by '>', such as
    'gateway>payments>card-check'. Empty when the trace's root hasn't arrived.

    A span can only finish once the calls it waits on have finished, so the request's time is
    decided by one child at each level. Follow that child down until a span calls nothing.
    """
    span = tree.root(trace)
    if span is None:
        return ""
    path = [span.service]
    while True:
        calls = tree.children_of(span)
        if not calls:
            break
        span = max(calls, key=lambda child: child.end)
        path.append(span.service)
    return ">".join(path)


def error_origin(tree, trace):
    """The service where the request's error began, or "" when no step failed.

    A failure travels up: a span whose call failed usually fails too. So several spans of a
    request are marked as errors, and only one of them is where it started.
    """
    failed = [step for step in tree.walk(trace)
              if not step.span.ok and all(child.ok for child in tree.children_of(step.span))]
    if not failed:
        return ""
    failed.sort(key=lambda step: (-step.depth, step.span.start))
    return failed[0].span.service


def time_in_service(tree, trace, service):
    """The milliseconds a request spent in a service, over all its spans there, or None when
    the request never reached the service."""
    spent = [step.span.duration for step in tree.walk(trace) if step.span.service == service]
    return sum(spent) if spent else None


def slowest(tree, service, k):
    """The ids of the k requests that spent the most time in a service, slowest first.
    Requests that spent the same time come in order of their ids."""
    ranked = []
    for trace in tree.traces():
        spent = time_in_service(tree, trace, service)
        if spent is not None:
            ranked.append((-spent, trace))
    ranked.sort()
    return [trace for _, trace in ranked[:k]]
