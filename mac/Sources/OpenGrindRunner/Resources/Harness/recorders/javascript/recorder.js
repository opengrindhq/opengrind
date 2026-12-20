// The step recorder for JavaScript: runs the learner's code on one input through the app's own harness and
// writes what each line did, as a trace (formats/trace.schema.json). It writes what recorder.py writes for Python, from the
// same kind of record and in the same answer, so read recorder.py's docstring first; this file says only what differs.
//
//     node --stack-size=... --max-old-space-size=... recorder.js RECORD OUT        (in a workspace the runner prepared)
//
// The workspace holds what a test run has: solution.js, harness.js and the harness's spec.json with the one test. RECORD is
// recorder.py's record (source, signature, args, solution, test, stops, limits); OUT gets its answer. The process exits 0
// whatever the answer, and non-zero only for a fault of the recorder itself.
//
// How: Node's own inspector, so a learner needs nothing beyond the Node the runner finds. The recorder's main thread runs
// harness.js as the runner does (the same decoding, in-place rule and encoding, so the trace's answer is the judged one). A
// worker thread of the same process (stepper.js) holds an inspector session on the main thread
// (inspector.Session.connectToMainThread): no port, no second process, nothing the sandbox's network rule stops. It puts a
// breakpoint on each statement of the learner's recorded functions whose condition, worked out by V8 in the frame, hands the
// frame's variables to `__opengrind_rec` below and answers false: the code never stops, and no message crosses threads for a
// line (a stop and a round trip each were ten times slower). The calls on the stack are read from the stack itself at each
// place. Everything else (what a line wrote, the heap, the loops' passes, the limits) is worked out here, in the same realm as
// the values, as recorder.py does. Only a return whose value can't be worked out again stops, for the worker to hand the
// value over.
//
// What differs from recorder.py:
// - A line is the first line of the statement a place is in, so a loop's header is one line whatever V8 stops at in it. A loop
//   written on one line has its passes all the same, told by its body's place.
// - A function counts as a call when it has a name of its own (declared, or given to a variable, a property or a method) and
//   a block for its body; a callback is what recorder.py's lambda is (analysis.js).
// - A variable is one the function declares (block scoped ones once their block runs, and kept after it); `this` is a
//   variable of a method. A variable that holds undefined and was never written is not written.
// - Values: an array is a list, a Map and a plain object are maps (a plain object holding functions is an object), a Set is a
//   set, a class's object is an object; the harness's priority queues are the lists their heaps are, as Python's heapq lists.
// - The places a line read and the writes of a value a place already held are left out, as the format allows.
// - V8 has no place at a return inside a for...of loop or a try with a finally: its value is read just before it, when that
//   can be done with no effect, else the run is refused as unsupported. And V8 mutes an error thrown where a condition
//   answered false, so a call gone from the stack is told from one an error left by whether its last place read such a return.
// - An error that ends the run stands on the last line that ran, with its text as the harness writes it (Class: message).
'use strict';

const fs = require('fs');
const path = require('path');
const { Worker } = require('worker_threads');
const { analyse } = require('./analysis.js');

const [recordPath, outPath] = process.argv.slice(2);
const LIMITS = { frames: 2000, seconds: 8.0, items: 256, depth: 200, objects: 256, work: 3000000 };
const UNWALKED = new Set(['mountain', 'master', 'formula', 'iterator', 'matrix', 'pages', 'reader', 'sea', 'gridmaster', 'robot', 'nested',
    'badversion', 'guessgame', 'rand7', 'read4', 'readbuf']);
const KEY_ORDER = ['line', 'enter', 'loop', 'of', 'new', 'set', 'del', 'read', 'exit', 'error'];
const NAME = /^[A-Za-z_][A-Za-z0-9_]*$/;
const exit = process.exit.bind(process);
const begun = process.hrtime.bigint();

class Refusal extends Error {
    constructor(code, why) {
        super(`${code}: ${why}`);
        this.code = code;
        this.why = why;
    }
}

function answer(value) {
    fs.writeFileSync(outPath, JSON.stringify(value));
}

function refuse(code, why) {
    answer({ refused: { code, why: String(why).slice(0, 300) } });
    exit(0);
}

function fault(why) {
    fs.writeSync(2, `the recorder failed: ${why}\n`);
    exit(70);
}

// ---------------------------------------------------------------- values as words (recorder.py words)

const wellFormed = typeof String.prototype.toWellFormed === 'function' ? (s) => s.toWellFormed() : (s) => s;

function fixed(text) {
    // 1e-7 as 0.0000001, and 1e+21 as its digits, as Python's Decimal writes them.
    const m = /^(-?)(\d)(?:\.(\d+))?e([+-]\d+)$/.exec(text);
    if (!m) return text;
    const digits = m[2] + (m[3] || '');
    const point = 1 + Number(m[4]);
    if (point <= 0) return `${m[1]}0.${'0'.repeat(-point)}${digits}`;
    if (point >= digits.length) return m[1] + digits + '0'.repeat(point - digits.length);
    return `${m[1]}${digits.slice(0, point)}.${digits.slice(point)}`;
}

function numberWords(v) {
    if (v === Infinity) return '∞';
    if (v === -Infinity) return '-∞';
    if (Number.isNaN(v)) return 'NaN';
    return fixed(String(Object.is(v, -0) ? 0 : v));
}

function words(v, depth = 0) {
    if (v === null || v === undefined) return 'null';
    if (typeof v === 'boolean') return v ? 'true' : 'false';
    if (typeof v === 'number') return numberWords(v);
    if (typeof v === 'bigint') return v.toString();
    if (typeof v === 'string') return JSON.stringify(wellFormed(v));
    if (typeof v !== 'object') return typeof v;
    if (depth > 5) return '…';
    const k = kind(v);
    if (k === 'list' || k === 'set') return `[${Array.from(listed(v)).slice(0, 64).map((x) => words(x, depth + 1)).join(', ')}]`;
    if (k === 'map') return `{${entries(v).slice(0, 64).map(([a, b]) => `${words(a, depth + 1)}: ${words(b, depth + 1)}`).join(', ')}}`;
    const own = Object.getOwnPropertyDescriptor(v, 'val');
    if (own && 'value' in own) return words(own.value, depth + 1);
    return typeName(v);
}

// ---------------------------------------------------------------- what kind a value is

const isQueue = (v) => Array.isArray(v._nodes) && typeof v._compare === 'function' && typeof v.enqueue === 'function';

function kind(v) {
    if (v === null || typeof v !== 'object') return null;
    if (Array.isArray(v) || (ArrayBuffer.isView(v) && !(v instanceof DataView))) return 'list';
    if (v instanceof Set) return 'set';
    if (v instanceof Map) return 'map';
    if (Object.prototype.toString.call(v) !== '[object Object]') return null;
    const proto = Object.getPrototypeOf(v);
    // A plain object is a map, unless it holds functions: then it is an object with methods (a namespace of helpers).
    if (proto === Object.prototype || proto === null) return Object.values(v).some((x) => typeof x === 'function') ? 'object' : 'map';
    if (isQueue(v)) return 'list';
    return 'object';
}

/** A list's or a set's items, a queue's heap. */
const listed = (v) => (isQueue(v) ? v._nodes : v);

function entries(v) {
    if (v instanceof Map) return Array.from(v);
    const out = [];
    for (const k of Object.keys(v)) {
        const d = Object.getOwnPropertyDescriptor(v, k);
        if (d && 'value' in d) out.push([k, d.value]);
    }
    return out;
}

function typeName(v) {
    const proto = Object.getPrototypeOf(v);
    const ctor = proto && Object.getOwnPropertyDescriptor(proto, 'constructor');
    const name = ctor && typeof ctor.value === 'function' ? ctor.value.name : '';
    return (name || 'Object').slice(0, 40);
}

/** Two written values alike (recorder.py same): a value here is a number, a text, true, false, null or a pointer {$}. */
function same(a, b) {
    if (a === b) return true;
    if (a === null || b === null || typeof a !== 'object' || typeof b !== 'object') return false;
    return a.$ === b.$;
}

const keyText = (key) => JSON.stringify(key);

// ---------------------------------------------------------------- the recorder (recorder.py Recorder)

class Call {
    constructor(fn) {
        this.fn = fn;
        this.vals = new Map();    // name -> the value as it is now
        this.started = false;
        this.enter = null;
        this.seen = new Map();    // name -> its value as last written
        this.lastLine = null;
        this.lineFrame = null;
        this.passes = new Map();
        this.fresh = new Map();
        this.passFrame = new Map();   // a loop on one line -> the frame its last pass started on
        this.leaving = null;          // the quiet return its last place read: {value} or {unknown}
        // Where the stack last saw this call: the line, the place, and the loop header part it was at.
        this.line = null;
        this.at = -1;
        this.kind = 0;
        this.loop = -1;
    }
}

class Recorder {
    constructor(functions, limits, stops) {
        this.functions = functions;
        this.limits = { ...LIMITS, ...(limits || {}) };
        this.stops = stops;
        this.ids = new Map();
        this.nextId = 1;
        this.heap = new Map();
        this.frames = [];
        this.stack = [];
        this.pending = null;
        this.started = null;
        this.work = 0;
        this.entered = [];
        this.returnValue = undefined;
    }

    // -- values
    oid(obj) {
        let id = this.ids.get(obj);
        if (id === undefined) {
            id = `o${this.nextId++}`;
            this.ids.set(obj, id);
        }
        return id;
    }

    /** A variable the trace holds: a function, a class, an iterator and the like are none, and are left out. */
    isVariable(v) {
        if (v === null || v === undefined) return true;
        const t = typeof v;
        if (t === 'boolean' || t === 'number' || t === 'string' || t === 'bigint') return true;
        return t === 'object' && kind(v) !== null;
    }

    value(v, found) {
        if (v === null || v === undefined) return null;
        switch (typeof v) {
        case 'boolean': return v;
        case 'string': return wellFormed(v);
        case 'number':
            if (Number.isNaN(v)) throw new Refusal('unsupported', 'NaN');
            if (v === Infinity) return { $: 'inf' };
            if (v === -Infinity) return { $: '-inf' };
            return Object.is(v, -0) ? 0 : v;
        case 'bigint':
            if (v > BigInt(Number.MAX_SAFE_INTEGER) || v < -BigInt(Number.MAX_SAFE_INTEGER)) throw new Refusal('unsupported', 'an integer past 2^53');
            return Number(v);
        case 'object':
            if (kind(v) !== null) {
                const o = this.oid(v);
                if (!found.has(o)) found.set(o, v);
                return { $: o };
            }
            throw new Refusal('unsupported', `a value of type ${typeName(v)}`);
        default:
            throw new Refusal('unsupported', `a value of type ${typeof v}`);
        }
    }

    content(o, v, found) {
        const k = kind(v);
        const most = this.limits.items;
        const items = k === 'list' || k === 'set' ? Array.from(listed(v)) : k === 'map' ? entries(v) : null;
        this.work += 1 + (items ? items.length : 0);
        if (this.work > this.limits.work) throw new Refusal('too-slow', 'the run is too much to write down');
        if (k === 'list') {
            if (items.length > most) throw new Refusal('too-big', `a list of more than ${most} items`);
            return { kind: 'list', items: items.map((x) => this.value(x, found)) };
        }
        if (k === 'set') {
            if (items.length > most) throw new Refusal('too-big', `a set of more than ${most} members`);
            return { kind: 'set', items: items.map((x) => this.value(x, found)) };
        }
        if (k === 'map') {
            if (items.length > most) throw new Refusal('too-big', `a map of more than ${most} entries`);
            return { kind: 'map', entries: items.map(([a, b]) => [this.value(a, found), this.value(b, found)]) };
        }
        const fields = {};
        let count = 0;
        for (const name of Object.keys(v)) {
            if (name.startsWith('_') || !NAME.test(name)) continue;
            const d = Object.getOwnPropertyDescriptor(v, name);
            if (!d || !('value' in d) || typeof d.value === 'function' || typeof d.value === 'symbol') continue;
            fields[name] = this.value(d.value, found);
            count++;
        }
        if (count > 32) throw new Refusal('too-big', 'an object with more than 32 fields');
        return { kind: 'object', type: typeName(v), fields };
    }

    snapshot(roots = []) {
        const found = new Map();
        const names = [];
        for (const call of this.stack) {
            if (!call.started) continue;
            const now = new Map();
            for (const [n, v] of call.vals) if (this.isVariable(v)) now.set(n, this.value(v, found));
            names.push([call, now]);
        }
        for (const r of roots) this.value(r, found);
        const heap = new Map();
        const todo = [...found];
        for (let i = 0; i < todo.length; i++) {
            const [o, v] = todo[i];
            if (heap.has(o)) continue;
            const more = new Map();
            heap.set(o, this.content(o, v, more));
            if (heap.size > this.limits.objects) throw new Refusal('too-big', `more than ${this.limits.objects} objects at once`);
            for (const pair of more) if (!heap.has(pair[0])) todo.push(pair);
        }
        return [names, heap];
    }

    // -- the frame being collected
    check() {
        if (Number(process.hrtime.bigint() - this.started) / 1e9 > this.limits.seconds) {
            throw new Refusal('too-slow', `longer than ${this.limits.seconds} s`);
        }
    }

    addFrame(frame) {
        if (this.frames.length >= this.limits.frames) throw new Refusal('too-long', `more than ${this.limits.frames} lines`);
        this.frames.push(frame);
    }

    finish(roots = [], exitValue = null, hasExit = false) {
        const p = this.pending;
        this.pending = null;
        const [names, heap] = this.snapshot(roots);
        if (p === null) {
            this.baseline(names, heap);
            return;
        }
        const fr = p.frame;
        const fresh = {};
        let anyNew = false;
        for (const [o, c] of heap) {
            if (!this.heap.has(o)) {
                fresh[o] = c;
                anyNew = true;
            }
        }
        if (anyNew) fr.new = { ...(fr.new || {}), ...fresh };
        const sets = {};
        const dels = [];
        for (const [call, now] of names) {
            for (const [n, v] of now) if (!call.seen.has(n) || !same(call.seen.get(n), v)) sets[n] = v;
            for (const n of call.seen.keys()) if (!now.has(n)) dels.push(n);
        }
        for (const [o, c] of heap) if (this.heap.has(o) && !(o in fresh)) this.diff(o, this.heap.get(o), c, sets, dels);
        if (Object.keys(sets).length) fr.set = { ...(fr.set || {}), ...sets };
        if (dels.length) fr.del = [...(fr.del || []), ...dels];
        if (hasExit) fr.exit = exitValue;
        this.baseline(names, heap);
        if (p.real || ['new', 'set', 'del', 'exit', 'loop', 'error'].some((k) => k in fr)) this.addFrame(fr);
    }

    baseline(names, heap) {
        for (const [call, now] of names) call.seen = new Map(now);
        for (const [o, c] of heap) this.heap.set(o, c);
    }

    place(o, key) {
        return `${o}[${keyText(key)}]`;
    }

    diff(o, old, now, sets, dels) {
        const k = now.kind;
        if (k === 'list') {
            const a = old.items;
            const b = now.items;
            if (b.length < a.length) dels.push(`${o}[${b.length}]`);
            b.forEach((x, i) => {
                if (i >= a.length || !same(a[i], x)) sets[`${o}[${i}]`] = x;
            });
        } else if (k === 'set') {
            for (const m of now.items) if (!old.items.some((x) => same(m, x))) sets[this.place(o, m)] = true;
            for (const m of old.items) if (!now.items.some((x) => same(m, x))) dels.push(this.place(o, m));
        } else if (k === 'map') {
            const before = new Map(old.entries.map(([key, v]) => [keyText(key), v]));
            const seen = new Set();
            for (const [key, v] of now.entries) {
                const text = keyText(key);
                seen.add(text);
                if (!before.has(text) || !same(before.get(text), v)) sets[this.place(o, key)] = v;
            }
            for (const [key] of old.entries) if (!seen.has(keyText(key))) dels.push(this.place(o, key));
        } else {
            for (const [f, v] of Object.entries(now.fields)) if (!(f in old.fields) || !same(old.fields[f], v)) sets[`${o}.${f}`] = v;
            for (const f of Object.keys(old.fields)) if (!(f in now.fields)) dels.push(`${o}.${f}`);
        }
    }

    // -- the events
    /**
     * One stop the stepper reports: `pop` calls left by an error, the calls `enter`ed (function ids, outermost first), and then
     * a line that starts in the top call or (`ret`) the top call returning `returnValue`. `vals` are the variables the stopped
     * frame sees and `self` its `this` for a method.
     */
    on(event, vals, self) {
        if (this.started === null) this.started = process.hrtime.bigint();
        for (let i = 0; i < event.pop; i++) {
            const call = this.stack[this.stack.length - 1];
            // An error left this call. Without stops that is no run to show, as recorder.py says, even if a caller caught it.
            if (!this.stops) throw new Refusal("error", `${fnName(call.fn)} stopped with an error`);
            if (this.pending !== null && this.pending.call === call) this.finish();
            this.pending = null;
            this.stack.pop();
        }
        const top = this.functions[event.top];
        if (event.enter.length) this.share(top, vals, this.stack.length - 1);
        for (const id of event.enter) {
            const fn = this.functions[id];
            if (fn.generator) throw new Refusal('unsupported', `${fn.name} is a generator or async`);
            if (this.stack.length >= this.limits.depth) throw new Refusal('too-deep', `more than ${this.limits.depth} calls on the stack`);
            this.check();
            this.finish();
            this.stack.push(new Call(fn));
            const label = fnName(fn);
            if (!this.entered.includes(label)) this.entered.push(label);
        }
        const call = this.stack[this.stack.length - 1];
        if (!call || call.fn.id !== event.top) throw new Error('the stepper and the recorder disagree about the stack');
        this.take(call, vals, self, !event.enter.length);
        if (event.ret) this.onReturn(call, this.returnValue);
        else if (event.line !== null) this.onLine(call, event.line);
    }

    /**
     * The variables a stop read, as the call's values now: its own, its `this`, and (shares) the ones it shares, which go to the
     * nearest call below at or under `below` of the function that owns them. A variable holding undefined that was never
     * written is not one yet.
     */
    take(call, vals, self, shares) {
        const fn = call.fn;
        if (shares) this.share(fn, vals, this.stack.length - 2);
        for (const name of fn.own) {
            if (!Object.prototype.hasOwnProperty.call(vals, name)) continue;
            const v = vals[name];
            if (v === undefined && !call.vals.has(name)) continue;
            call.vals.set(name, v);
        }
        if ((fn.kind === 'method' || fn.kind === 'constructor') && self !== null && typeof self === 'object') call.vals.set('this', self);
    }

    share(fn, vals, below) {
        for (const s of fn.shares) {
            if (!Object.prototype.hasOwnProperty.call(vals, s.name)) continue;
            for (let i = below; i >= 0; i--) {
                if (this.stack[i].fn.id === s.owner) {
                    this.stack[i].vals.set(s.name, vals[s.name]);
                    break;
                }
            }
        }
    }

    onLine(call, line) {
        this.check();
        const first = !call.started;
        const prev = call.lineFrame;
        call.fn.loops.forEach((loop, i) => {
            if (loop.first < 0) return;
            if (line === loop.head) call.fresh.set(i, !(call.lastLine !== null && loop.first <= call.lastLine && call.lastLine <= loop.last));
            if (prev !== null && prev.line === loop.head && line !== loop.head && loop.first <= line && line <= loop.last) {
                const n = call.fresh.get(i) === false ? (call.passes.has(i) ? call.passes.get(i) : -1) + 1 : 0;
                call.fresh.set(i, false);
                call.passes.set(i, n);
                prev.loop = n;
                if (i) prev.of = i;
            }
        });
        this.finish();
        const frame = { line };
        call.lastLine = line;
        call.lineFrame = frame;
        if (first) {
            call.started = true;
            call.enter = this.enterOf(call);
            frame.enter = call.enter;
            const [names, heap] = this.snapshot();
            const fresh = {};
            let anyNew = false;
            for (const [o, c] of heap) {
                if (!this.heap.has(o)) {
                    fresh[o] = c;
                    anyNew = true;
                }
            }
            if (anyNew) frame.new = fresh;
            this.baseline(names, heap);
        }
        this.pending = { frame, call, real: true };
    }

    /**
     * A place in the body of loop i, written on one line: the line's frame starts a pass, unless it already started this one.
     * recorder.py tells a pass by a body line after the header's; on one line there is none, so the body's place tells it.
     */
    onePass(call, i) {
        const p = this.pending;
        if (p === null || p.call !== call || !p.real || call.passFrame.get(i) === p.frame) return;
        call.passFrame.set(i, p.frame);
        const n = call.fresh.get(i) === false ? (call.passes.has(i) ? call.passes.get(i) : -1) + 1 : 0;
        call.fresh.set(i, false);
        call.passes.set(i, n);
        if (!('loop' in p.frame)) {
            p.frame.loop = n;
            if (i) p.frame.of = i;
        }
    }

    /** A call that ended with no place to stop at: it returned what its last place read, if that could be read. */
    leaveQuietly(call) {
        if (call.leaving === null || call.leaving.unknown) {
            throw new Refusal('unsupported', `${fnName(call.fn)} returns from inside a for...of loop or a try with a finally a value that can't be read again`);
        }
        this.onReturn(call, call.leaving.value);
    }

    onReturn(call, v) {
        this.check();
        if (!call.started) {
            this.stack.pop();
            return;
        }
        const out = this.value(v, new Map());
        if (this.pending === null || this.pending.call !== call) this.pending = { frame: { line: call.lastLine }, call, real: false };
        this.finish(v === undefined ? [] : [v], out, true);
        this.stack.pop();
        if (this.stack.length) {
            const caller = this.stack[this.stack.length - 1];
            this.pending = { frame: { line: caller.lastLine }, call: caller, real: false };
        }
    }

    enterOf(call) {
        const fn = call.fn;
        const found = new Map();
        const args = [];
        const shown = [];
        if (call.vals.has('this')) args.push(['this', this.value(call.vals.get('this'), found)]);
        for (const name of fn.params) {
            if (!call.vals.has(name) || !NAME.test(name)) continue;
            const v = call.vals.get(name);
            if (!this.isVariable(v)) continue;
            args.push([name, this.value(v, found)]);
            shown.push(words(v));
        }
        const label = fn.kind === 'constructor' ? (fn.className && NAME.test(fn.className) ? fn.className : 'constructor') : fnName(fn);
        let text = `${label}(${shown.join(', ')})`;
        if (text.length > 120) text = `${text.slice(0, 119)}…`;
        const enter = { fn: fnName(fn), text, args: args.slice(0, 16) };
        const shares = fn.shares.map((s) => s.name).filter((n) => this.stack.some((c) => c.fn.id === fnOwner(fn, n) && c.vals.has(n) && this.isVariable(c.vals.get(n))));
        if (shares.length) enter.shares = shares.slice(0, 16);
        return enter;
    }

    roles() {
        const out = {};
        for (const name of this.entered) {
            for (const fn of this.functions) {
                if (fn.recorded && fnName(fn) === name && fn.roles && Object.keys(fn.roles).length && !(name in out)) out[name] = fn.roles;
            }
        }
        return Object.fromEntries(Object.entries(out).slice(0, 16));
    }
}

function fnName(fn) {
    if (fn.kind === 'constructor') return 'constructor';
    const name = String(fn.name).replace(/[^A-Za-z0-9_]/g, '_');
    return /^[A-Za-z_]/.test(name) ? name : `_${name}`;
}

const fnOwner = (fn, name) => (fn.shares.find((s) => s.name === name) || {}).owner;

// ---------------------------------------------------------------- the error a run ended with

const PATH = /(?:[A-Za-z]:)?(?:\/[\w.\-~+@]+){2,}\/?|(?:[\w.\-]+\/){2,}[\w.\-]*/g;

/** The harness's words for an error (`Class: message (line N)`), as a trace holds them; null for a thrown value that is no error. */
function errorText(message) {
    if (/^Uncaught /.test(message)) return null;
    const first = message.replace(/ \((?:[^()]*? )?line \d+\)$/, '').split('\n')[0];
    return first.split(/\s+/).filter(Boolean).join(' ').replace(PATH, 'a file').slice(0, 200);
}

// ---------------------------------------------------------------- one record

function baseType(text) {
    let t = text.trim();
    while (t.startsWith('list<') && t.endsWith('>')) t = t.slice(5, -1).trim();
    return t;
}

/** The signature's function or class (a design: the whole test is one run, every call it makes), or a refusal. */
function reading(spec) {
    const sig = spec.signature;
    let types;
    if (sig.kind === 'function') {
        types = [...sig.function.params.map((p) => p.type), sig.function.returns];
    } else if (sig.kind === 'design') {
        const d = sig.design;
        // An own key only: a parsed object's `constructor` is otherwise Object's.
        const made = Object.hasOwn(d, 'constructor') ? d.constructor : [];
        types = [...made.map((p) => p.type), ...d.methods.flatMap((m) => [m.returns, ...m.params.map((p) => p.type)])];
    } else {
        throw new Refusal('unsupported', `a signature of kind ${sig.kind}`);
    }
    const hit = [...new Set(types.map(baseType))].filter((t) => UNWALKED.has(t)).sort();
    if (hit.length) throw new Refusal('unsupported', `${hit[0]} is an object with state of its own`);
    return sig.kind === 'function' ? sig.function : sig.design;
}

function results() {
    let text = '';
    try { text = fs.readFileSync('results.jsonl', 'utf8'); } catch (_) { /* none */ }
    return text.split('\n').filter(Boolean).map((line) => {
        try { return JSON.parse(line); } catch (_) { return null; }
    }).filter(Boolean);
}

function main() {
    let spec;
    try {
        spec = JSON.parse(fs.readFileSync(recordPath, 'utf8'));
    } catch (error) {
        return fault(`the record could not be read: ${error.message}`);
    }
    let harnessSpec;
    let facts;
    try {
        reading(spec);
        if (JSON.stringify(spec.args).length > 64 * 1024) throw new Refusal('too-big', 'the input is longer than 64 KB');
        harnessSpec = JSON.parse(fs.readFileSync('spec.json', 'utf8'));
        try {
            facts = analyse(spec.source);
        } catch (error) {
            throw new Refusal('error', `the code does not compile: ${error.message}`);
        }
    } catch (error) {
        if (error instanceof Refusal) return refuse(error.code, error.why);
        return fault(error.message);
    }
    for (const fn of facts.functions) fn.own = [...new Set(fn.decls.map((d) => d.name))];

    const worker = new Worker(path.join(__dirname, 'stepper.js'), { workerData: { facts } });
    worker.on('error', (error) => fault(`the stepper failed: ${error && error.stack}`));
    worker.once('message', (ready) => {
        if (ready.error) return fault(ready.error);
        const rec = new Recorder(facts.functions, spec.limits, Boolean(spec.stops));
        const stack = new Stack(facts, rec);
        let refusal = null;
        const stop = (error) => {
            if (refusal === null) refusal = error instanceof Refusal ? error : new Error(String(error && error.stack || error));
            if (refusal instanceof Refusal) return refuse(refusal.code, refusal.why);
            return fault(refusal.message);
        };
        const guarded = (fn) => (...args) => {
            if (refusal !== null) return false;
            try {
                return fn(...args);
            } catch (error) {
                stop(error);
                return false;
            }
        };
        // What the breakpoints' conditions call, in the stopped frame (stepper.js). Each answers whether to stop.
        Object.defineProperty(globalThis, '__opengrind_rec', {
            value: Object.freeze({
                line: guarded((fn, line, at, kind, loop, starts, inside, vals, self, way, value) => stack.line(fn, line, at, kind, loop, starts, inside, vals, self, way, value)),
                leave: guarded((fn, line, vals, self, value) => stack.leave(fn, line, vals, self, value)),
                stash: guarded((fn, line, vals, self) => stack.stash(fn, line, vals, self)),
                returned: guarded((value) => stack.returned(value)),
                fault: (why) => stop(new Error(`the stepper failed: ${why}`)),
            }),
            enumerable: false,
        });

        process.exit = () => {
            try {
                finish(rec, spec, harnessSpec);
            } catch (error) {
                stop(error);
            }
            exit(0);
        };
        process.argv = [process.argv[0], HARNESS, 'spec.json', 'results.jsonl', '0'];
        try {
            require(HARNESS);
        } catch (error) {
            return fault(`the harness failed: ${error && error.stack}`);
        }
        process.exit(0);
    });
}

const HARNESS = path.resolve('harness.js');
const captureStack = Error.captureStackTrace;

/**
 * Where the learner's calls stand at each place a condition reports, read from the stack itself: which calls left (by an
 * error), which began, and whether the place starts a line. A place in the same statement as the last one folds into its line.
 */
class Stack {
    constructor(facts, rec) {
        this.facts = facts;
        this.rec = rec;
        this.stashed = null;
    }

    functionAt(at) {
        let best = null;
        for (const f of this.facts.functions) if (f.start < at && at <= f.end && (best === null || f.start > best.start)) best = f;
        return best;
    }

    /** The recorded functions on the stack, outermost first; null outside the harness's call of the test (a function's one call, or
     * a class's whole test, every call it makes). */
    now() {
        const saved = Error.prepareStackTrace;
        const limit = Error.stackTraceLimit;
        Error.prepareStackTrace = (_, sites) => sites;
        Error.stackTraceLimit = Infinity;
        const holder = {};
        captureStack(holder);
        const sites = holder.stack;
        Error.prepareStackTrace = saved;
        Error.stackTraceLimit = limit;
        let judged = false;
        const ids = [];
        for (const site of sites) {
            const file = site.getFileName();
            if (file === 'solution.js') {
                const fn = this.functionAt(this.facts.lineStarts[site.getLineNumber() - 1] + site.getColumnNumber() - 1);
                if (fn !== null && fn.recorded) ids.push(fn.id);
            } else if (file === HARNESS && (site.getFunctionName() === 'callFunction' || site.getFunctionName() === 'callDesign')) {
                judged = true;
            }
        }
        return judged ? ids.reverse() : null;
    }

    /**
     * {pop, enter} against the calls the recorder holds. A call that is gone left by an error, or returned quietly (from inside
     * a for...of loop or a try with a finally, where V8 has no place to stop). Its last place tells which: one that read a
     * quiet return's way out means it took it; else an error left it. Only calls left by an error are counted in pop.
     *
     * (V8 mutes a pause on an error thrown where a breakpoint's condition answered false, and nearly every statement has one, so
     * the error itself can't be seen.)
     */
    compare(ids) {
        const calls = this.rec.stack;
        let same = 0;
        while (same < calls.length && same < ids.length && calls[same].fn.id === ids[same]) same++;
        let pop = calls.length - same;
        while (pop > 0 && calls[calls.length - 1].leaving !== null) {
            this.rec.leaveQuietly(calls[calls.length - 1]);
            pop--;
        }
        return { pop, enter: ids.slice(same) };
    }

    line(fn, line, at, kind, loop, starts, inside, vals, self, way, value) {
        const ids = this.now();
        if (ids === null || ids[ids.length - 1] !== fn) return false;
        const { pop, enter } = this.compare(ids);
        if (!pop && !enter.length) {
            const call = this.rec.stack[this.rec.stack.length - 1];
            // A loop's test after its update or its first part is the same look at its header (a for...of takes its list
            // before its item); a statement, a test or an update met again on the same line is that line again (a loop on one
            // line).
            const again = (kind === 1 || kind === 2 || starts === 1) && at <= call.at
                && !((call.kind === 2 || call.kind === 3) && call.loop === loop);
            const fresh = call.line !== line || again;
            call.line = line;
            call.at = at;
            call.kind = kind;
            call.loop = loop;
            if (!fresh) {
                // A place that folds into its line still says what the variables hold, for when the line's frame is written.
                this.rec.take(call, vals, self, true);
                if (inside >= 0) this.rec.onePass(call, inside);
                Stack.wayOut(call, way, value);
                return false;
            }
        }
        this.rec.on({ pop, enter, top: fn, line, ret: false }, vals, self);
        const call = this.rec.stack[this.rec.stack.length - 1];
        Object.assign(call, { line, at, kind, loop });
        if (inside >= 0) this.rec.onePass(call, inside);
        Stack.wayOut(call, way, value);
        return false;
    }

    /** What a place says of a quiet return: none here (0), this value (1), one whose value can't be read (2), as it was (-1). */
    static wayOut(call, way, value) {
        if (way === 0) call.leaving = null;
        else if (way === 1) call.leaving = { value };
        else if (way === 2) call.leaving = { unknown: true };
    }

    leave(fn, line, vals, self, value) {
        const ids = this.now();
        if (ids === null || ids[ids.length - 1] !== fn) return false;
        this.exit(ids, fn, line, vals, self, value);
        return false;
    }

    /** A return whose value the condition can't work out: the thread stops, and the stepper hands the value to returned. */
    stash(fn, line, vals, self) {
        const ids = this.now();
        if (ids === null || ids[ids.length - 1] !== fn) return false;
        this.stashed = { ids, fn, line, vals, self };
        return true;
    }

    returned(value) {
        const s = this.stashed;
        this.stashed = null;
        if (s !== null) this.exit(s.ids, s.fn, s.line, s.vals, s.self, value);
        return false;
    }

    /**
     * The top call returns. A return V8 has no other place in (return x) has had no line of its own yet: its line starts
     * first, as recorder.py's would.
     */
    exit(ids, fn, line, vals, self, value) {
        let { pop, enter } = this.compare(ids);
        const top = pop || enter.length ? null : this.rec.stack[this.rec.stack.length - 1];
        if (line > 0 && (top === null || top.line !== line)) {
            this.rec.on({ pop, enter, top: fn, line, ret: false }, vals, self);
            Object.assign(this.rec.stack[this.rec.stack.length - 1], { line, at: -1, kind: 0, loop: -1 });
            pop = 0;
            enter = [];
        }
        this.rec.returnValue = value;
        this.rec.on({ pop, enter, top: fn, line: null, ret: true }, vals, self);
    }
}

/** The answer, once the harness has judged the run. */
function finish(rec, spec, harnessSpec) {
    const records = results();
    const fatal = records.find((r) => r.event === 'fatal');
    if (fatal) {
        const what = fatal.kind === 'compile' ? 'the code does not compile' : 'the code does not load';
        return refuse('error', `${what}: ${String(fatal.message || '').split('\n')[0]}`);
    }
    const result = records.find((r) => r.event === 'case');
    if (!result) return refuse('error', 'the harness gave no answer');
    let stopped = false;
    // Calls still held when the run answered returned quietly (from inside a for...of loop or a try with a finally).
    if (result.ok) {
        while (rec.stack.length) rec.leaveQuietly(rec.stack[rec.stack.length - 1]);
    }
    if (!result.ok) {
        const text = errorText(String(result.error || ''));
        // The error stopped the learner's code when one of its calls was still running; else the harness failed on the answer.
        if (!rec.stops || text === null || rec.stack.length === 0) return refuse('error', String(result.error || 'the run failed'));
        const call = rec.stack[rec.stack.length - 1];
        if (rec.pending === null) rec.pending = { frame: { line: call.lastLine }, call, real: false };
        rec.pending.frame.error = text;
        rec.finish();
        stopped = true;
    }
    if (!rec.frames.length || !('enter' in rec.frames[0])) {
        return refuse('error', spec.signature.kind === 'design' ? `${harnessSpec.entry} ran no line of its own` : 'the function ran no line of its own');
    }
    const ordered = (frame) => Object.fromEntries(KEY_ORDER.filter((k) => k in frame).map((k) => [k, frame[k]]));
    const trace = {
        format: 1, solution: spec.solution || 'yours', test: spec.test || 'given', language: 'javascript',
        runtime: `node ${process.versions.node}`.slice(0, 40), entry: harnessSpec.entry, frames: rec.frames.map(ordered),
    };
    const roles = rec.roles();
    if (Object.keys(roles).length) trace.roles = roles;
    if (!stopped) trace.result = result.actual;
    return answer({ trace, actual: stopped ? null : result.actual, seconds: Number(process.hrtime.bigint() - begun) / 1e9 });
}

main();
