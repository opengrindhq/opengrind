'use strict';
// The three questions on-call asks about traces. Each answers from the spans linked to a trace's root.

/**
 * The chain of calls that held the request up, as services joined by '>', such as
 * "gateway>payments>card-check". Empty when the trace's root hasn't arrived.
 *
 * A span can only finish once the calls it waits on have finished, so the request's time is
 * decided by one child at each level. Follow that child down until a span calls nothing.
 */
function criticalPath(tree, trace) {
    let span = tree.root(trace);
    if (span === null) {
        return '';
    }
    const path = [span.service];
    while (true) {
        const calls = tree.childrenOf(span);
        if (calls.length === 0) {
            break;
        }
        let next = calls[0];
        for (const child of calls) {
            if (child.start > next.start) {
                next = child;
            }
        }
        span = next;
        path.push(span.service);
    }
    return path.join('>');
}

/**
 * The service where the request's error began, or '' when no step failed.
 *
 * A failure travels up: a span whose call failed usually fails too. So several spans of a request
 * are marked as errors, and only one of them is where it started.
 */
function errorOrigin(tree, trace) {
    const failed = [];
    for (const step of tree.walk(trace)) {
        if (!step.span.ok && tree.childrenOf(step.span).every((child) => child.ok)) {
            failed.push(step);
        }
    }
    if (failed.length === 0) {
        return '';
    }
    failed.sort((a, b) => (b.depth - a.depth) || (a.span.start - b.span.start));
    return failed[0].span.service;
}

/**
 * The ids of every request that reached a service, slowest there first. Requests that spent the
 * same time come in order of their ids.
 */
function rankedByTime(tree, service) {
    const spent = tree.timeByTrace(service);
    const ranked = [...spent.keys()];
    ranked.sort((a, b) => (spent.get(b) - spent.get(a)) || (a < b ? -1 : a > b ? 1 : 0));
    return ranked;
}

module.exports = { criticalPath, errorOrigin, rankedByTime };
