'use strict';
// What on-call uses to ask about requests. Feed it log files with addLog, in the order they
// arrive, then ask:
//
//     const explorer = new TraceExplorer();
//     explorer.addLog(fs.readFileSync('payments-0930.log', 'utf8'));
//     explorer.criticalPath('r1');      // 'gateway>payments>card-check'
//     explorer.errorOrigin('r1');       // 'card-check'
//     explorer.slowest('payments', 10); // ['r7', 'r1', ...]

const { readSpans } = require('./reader.js');
const queries = require('./queries.js');
const { SpanTree } = require('./tree.js');

class TraceExplorer {
    constructor() {
        this.tree = new SpanTree();
        this.logs = 0;
        // service -> every request that reached it, slowest first. A new log can change any
        // request's time, so the whole cache goes when one arrives.
        this.ranked = new Map();
    }

    /** Takes the whole text of one log file. */
    addLog(text) {
        this.tree.add(readSpans(text));
        this.logs++;
        this.ranked.clear();
    }

    criticalPath(trace) {
        return queries.criticalPath(this.tree, trace);
    }

    errorOrigin(trace) {
        return queries.errorOrigin(this.tree, trace);
    }

    /**
     * The ids of the k requests that spent the most time in a service, slowest first. Requests
     * that spent the same time come in order of their ids.
     */
    slowest(service, k) {
        let all = this.ranked.get(service);
        if (all === undefined) {
            all = queries.slowest(this.tree, service, Infinity);
            this.ranked.set(service, all);
        }
        return all.slice(0, Math.max(0, k));
    }

    /** The trace as an indented outline, one span per line, for reading in a terminal. */
    describe(trace) {
        return this.tree.walk(trace).map((step) => '  '.repeat(step.depth) + step.span).join('\n');
    }

    stats() {
        return { logs: this.logs, spans: this.tree.size(), traces: this.tree.traces().length };
    }
}

module.exports = { TraceExplorer };
