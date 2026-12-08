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
            if (child.end > next.end) {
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
 * The milliseconds a request spent in a service, over all its spans there, or -1 when the request
 * never reached the service.
 */
function timeInService(tree, trace, service) {
    let spent = 0;
    let reached = false;
    for (const step of tree.walk(trace)) {
        if (step.span.service === service) {
            spent += step.span.duration();
            reached = true;
        }
    }
    return reached ? spent : -1;
}

/**
 * The ids of the k requests that spent the most time in a service, slowest first. Requests that
 * spent the same time come in order of their ids.
 */
function slowest(tree, service, k) {
    const traces = [];
    const times = [];
    for (const trace of tree.traces()) {
        const spent = timeInService(tree, trace, service);
        if (spent >= 0) {
            traces.push(trace);
            times.push(spent);
        }
    }
    const order = traces.map((_, i) => i);
    order.sort((a, b) => (times[b] - times[a]) || (traces[a] < traces[b] ? -1 : traces[a] > traces[b] ? 1 : 0));
    return order.slice(0, Math.max(0, k)).map((i) => traces[i]);
}

module.exports = { criticalPath, errorOrigin, slowest };
