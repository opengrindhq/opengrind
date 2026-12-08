'use strict';
// Every span seen so far, linked to its parent.
//
// Services write their own log files and ship them on their own schedule, so the files arrive in no
// particular order. A child span often shows up before its parent: in an earlier file, or earlier
// in the same one, since a span is written when it ends. A span whose parent never arrives is not
// part of its trace: the answers only follow links down from a trace's root.

const NONE = [];

class SpanTree {
    constructor() {
        this.spans = [];           // every span, in the order it arrived
        this.byKey = new Map();
        this.roots = new Map();    // trace -> its root span
        this.children = new Map(); // the spans each span called, in arrival order
        this.waiting = new Map();  // parent key -> spans whose parent hasn't arrived
    }

    /** Takes the spans of one log file. */
    add(more) {
        for (const span of more) {
            this.spans.push(span);
        }
        this._link();
    }

    _link() {
        this.byKey = new Map();
        this.roots = new Map();
        this.children = new Map();
        this.waiting = new Map();
        for (const span of this.spans) {
            this.byKey.set(span.key(), span);
            if (span.isRoot() && !this.roots.has(span.trace)) {
                this.roots.set(span.trace, span);
            }
        }
        for (const span of this.spans) {
            if (span.isRoot()) {
                continue;
            }
            const parent = span.parentKey();
            const into = this.byKey.has(parent) ? this.children : this.waiting;
            const list = into.get(parent);
            if (list === undefined) {
                into.set(parent, [span]);
            } else {
                list.push(span);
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
        return this.spans.length;
    }
}

module.exports = { SpanTree };
