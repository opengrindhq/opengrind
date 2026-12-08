'use strict';
// Every span seen so far, linked to its parent.
//
// Services write their own log files and ship them on their own schedule, so the files arrive in no
// particular order. A child span often shows up before its parent: in an earlier file, or earlier
// in the same one, since a span is written when it ends. Such a child waits under its parent's id
// and is attached when the parent arrives. A span whose parent never arrives is not part of its
// trace: the answers only follow links down from a trace's root.
//
// Each span is linked once, when it arrives, and reaches its root once, so a log costs the spans it
// holds plus the waiting spans it brings in, never the spans that came before.

const NONE = [];

class SpanTree {
    constructor() {
        this.count = 0;
        this.roots = new Map();    // trace -> its root span
        // The spans each span called, in arrival order. A child is listed here as soon as it
        // arrives, so it is waiting until its parent is linked to the root.
        this.children = new Map();
        this.linked = new Set();   // keys of the spans linked to their trace's root
        // service -> trace -> milliseconds spent there, over the linked spans
        this.spent = new Map();
    }

    /** Takes the spans of one log file. */
    add(more) {
        for (const span of more) {
            this.count++;
            if (span.isRoot()) {
                if (!this.roots.has(span.trace)) {
                    this.roots.set(span.trace, span);
                    this._link(span);
                }
                continue;
            }
            const parent = span.parentKey();
            const list = this.children.get(parent);
            if (list === undefined) {
                this.children.set(parent, [span]);
            } else {
                list.push(span);
            }
            if (this.linked.has(parent)) {
                this._link(span);
            }
        }
    }

    /** Links a span to its root, with every span waiting below it. */
    _link(first) {
        const stack = [first];
        while (stack.length > 0) {
            const span = stack.pop();
            const key = span.key();
            if (this.linked.has(key)) {
                continue;
            }
            this.linked.add(key);
            let perTrace = this.spent.get(span.service);
            if (perTrace === undefined) {
                perTrace = new Map();
                this.spent.set(span.service, perTrace);
            }
            perTrace.set(span.trace, (perTrace.get(span.trace) || 0) + span.duration());
            for (const child of this.children.get(key) || NONE) {
                stack.push(child);
            }
        }
    }

    root(trace) {
        return this.roots.get(trace) || null;
    }

    childrenOf(span) {
        return this.children.get(span.key()) || NONE;
    }

    /** The ids of the traces whose root has arrived. */
    traces() {
        return [...this.roots.keys()];
    }

    /** Trace -> milliseconds, for the traces that reached the service. */
    timeByTrace(service) {
        return this.spent.get(service) || new Map();
    }

    /** A step ({span, depth}) for every span of the trace, each parent before its children. */
    walk(trace) {
        const steps = [];
        const root = this.roots.get(trace);
        if (root === undefined) {
            return steps;
        }
        const stack = [{ span: root, depth: 0 }];
        while (stack.length > 0) {
            const step = stack.pop();
            steps.push(step);
            const calls = this.childrenOf(step.span);
            for (let i = calls.length - 1; i >= 0; i--) {
                stack.push({ span: calls[i], depth: step.depth + 1 });
            }
        }
        return steps;
    }

    size() {
        return this.count;
    }
}

module.exports = { SpanTree };
