// The JavaScript recorder's debugger: a worker thread of the recorder's own process, holding an inspector
// session on the main thread, where the harness runs the learner's code. See recorder.js for the whole.
//
// When the learner's script is compiled, it puts a breakpoint at the first place V8 can stop at in each statement of the
// learner's recorded functions, at each loop header's parts, and at each return; nowhere else, so the harness, Node and the
// callbacks run at full speed. Each breakpoint has a condition, as a logpoint has: V8 works it out in the stopped frame, on the
// main thread, and it hands the frame's variables to the recorder and answers false, so the thread never stops. Only a return
// whose value can't be worked out again (a call, a new object) stops for real: this thread then hands the returned value over
// and resumes.
'use strict';

const inspector = require('inspector');
const { parentPort, workerData } = require('worker_threads');

const session = new inspector.Session();
session.connectToMainThread();
const post = (method, params) => new Promise((resolve, reject) => {
    session.post(method, params || {}, (error, result) => (error ? reject(error) : resolve(result)));
});

const facts = workerData.facts;
const SOURCE_URL = 'solution.js';
const REC = 'globalThis.__opengrind_rec';
const KINDS = { test: 1, update: 2, init: 3 };
const stopping = new Set();   // ids of the breakpoints that stop at a return
let scriptId = null;

/** The innermost of the items (with start and end) that holds the offset, or null. */
function innermost(items, at) {
    let best = null;
    for (const item of items) {
        if (item.start <= at && at < item.end && (best === null || item.start > best.start || (item.start === best.start && item.end < best.end))) best = item;
    }
    return best;
}

const offsetOf = (location) => facts.lineStarts[location.lineNumber] + location.columnNumber;

/** The function a place is in. Its first place is where the code that makes it stands; the place just past its end, its return. */
function functionAt(at) {
    let best = null;
    for (const f of facts.functions) if (f.start < at && at <= f.end && (best === null || f.start > best.start)) best = f;
    return best;
}

/**
 * The evaluation, in the frame, that reads the variables the function sees at the place. Reading a variable is the slow part of
 * a condition, so a stable one (never written after its declaration) is read only at the statements after its declaration and
 * at a return, and a shared one only when some function writes it: elsewhere it holds what it held.
 */
function reads(fn, at, firsts) {
    const names = [...new Set(fn.decls.filter((d) => d.start <= at && at < d.end && at >= d.from
        && (!d.stable || firsts === null || firsts.some((s) => d.siblings.includes(s)))).map((d) => d.name))];
    for (const s of fn.shares) if (s.written && !names.includes(s.name)) names.push(s.name);
    const self = fn.kind === 'method' || fn.kind === 'constructor' ? 'try{__og$t=this}catch(__og$e){}' : '';
    return `const __og$v={};let __og$t;${names.map((n) => `try{__og$v.${n}=${n}}catch(__og$e){}`).join('')}${self}`;
}

/** The breakpoints to set, each with its condition: [location, condition, stops]. */
function plan(locations) {
    const out = [];
    const lines = [];
    const taken = new Set();
    const begun = new Set();   // the statements whose first kept place is known
    for (const l of locations) {
        const at = offsetOf(l);
        const fn = functionAt(at);
        if (fn === null || !fn.recorded) continue;
        if (l.type === 'return') {
            const statement = fn.returns.find((r) => r.end === at);
            let value = null;
            let line = -1;   // the return's own line; none for the end of the body
            if (statement) {
                value = statement.value;
                line = statement.line;
            } else if (at === fn.end && fn.expression) {
                value = fn.body;   // an arrow's one expression (null: not readable)
                line = fn.bodyLine;
            } else if (at === fn.end || at === fn.end - 1) {
                value = '';        // the end of the body: undefined
            }
            if (value === null) {
                out.push([l, `{${reads(fn, at, null)}${REC}.stash(${fn.id},${line},__og$v,__og$t)}`, true]);
            } else {
                const get = value === '' ? '' : `try{__og$r=(${value})}catch(__og$e){}`;
                out.push([l, `{${reads(fn, at, null)}let __og$r;${get}${REC}.leave(${fn.id},${line},__og$v,__og$t,__og$r)}`, false]);
            }
            continue;
        }
        const head = innermost(facts.heads.filter((h) => h.fn === fn.id), at);
        const statement = innermost(facts.statements.filter((s) => s.fn === fn.id), at);
        let owner = statement;
        let line = l.lineNumber + 1;
        let kind = 0;
        let loop = -1;
        if (head && (!statement || head.start >= statement.start)) {
            if (head.kind === 'skip') continue;
            owner = head;
            line = head.line;
            kind = KINDS[head.kind];
            loop = head.loop;
        } else if (statement) {
            line = statement.line;
        }
        // The first place of a statement is where it starts; the others only fold into the line it began. A loop on one
        // line keeps one place in its body too, which tells its passes.
        const key = owner ? `${owner.start}:${owner.end}:${kind}` : `fn${fn.id}`;
        if (taken.has(key)) continue;
        taken.add(key);
        const starts = facts.statements.some((s) => s.fn === fn.id && s.start === at) ? 1 : 0;
        let inside = -1;
        fn.loops.forEach((lp, i) => {
            if (lp.oneLine && lp.start <= at && at < lp.end && (inside < 0 || lp.start > fn.loops[inside].start)) inside = i;
        });
        const fin = statement !== null && statement.fin;
        const rank = owner !== null && owner.after !== undefined && owner.after >= 0 ? owner.after + 0.5 : at;
        lines.push({ l, fn, at, rank, owner, fin, call: `${fn.id},${line},${at},${kind},${loop},${starts},${inside}` });
    }
    // The statements each place is the first to run in: a stable name declared before them is read there.
    for (const p of [...lines].sort((a, b) => a.rank - b.rank)) {
        const firsts = [];
        for (const s of facts.statements) {
            if (s.fn !== p.fn.id || s.start > p.at || p.at >= s.end || begun.has(s)) continue;
            begun.add(s);
            firsts.push(s.start);
        }
        p.reads = reads(p.fn, p.at, firsts);
    }

    // A return inside a for...of loop or a try with a finally has no place of its own to stop at, and the call just ends. Its
    // value is read at its own first place, or else at the last place before it, and the recorder keeps it as the call's
    // way out until another place of the call says otherwise (one in a finally says nothing).
    const returnAt = new Set(locations.filter((l) => l.type === 'return').map(offsetOf));
    const ways = new Map();   // a line place -> the quiet returns read there
    for (const fn of facts.functions) {
        if (!fn.recorded) continue;
        for (const r of fn.returns) {
            if (!r.quiet || returnAt.has(r.end)) continue;
            const mine = lines.filter((p) => p.fn === fn && p.at < r.end);
            const own = mine.find((p) => p.owner !== null && p.owner.start === r.start);
            const before = own || mine.filter((p) => p.at < r.start).reduce((best, p) => (best === null || p.at > best.at ? p : best), null);
            if (before === null) continue;
            if (!ways.has(before)) ways.set(before, []);
            ways.get(before).push(r);
        }
    }
    for (const p of lines) {
        const rs = ways.get(p) || [];
        // 0: no way out here; 1: this value; 2: a way out whose value can't be read; -1 (in a finally): as it was.
        let way = p.fin ? '-1' : '0';
        if (rs.length === 1 && rs[0].value !== null) {
            way = rs[0].value === '' ? '1' : `__og$k`;
        } else if (rs.length) {
            way = '2';
        }
        const value = way === '__og$k' ? `let __og$q,__og$k=1;try{__og$q=(${rs[0].value})}catch(__og$e){__og$k=2}` : 'let __og$q;';
        out.push([p.l, `{${p.reads}${value}${REC}.line(${p.call},__og$v,__og$t,${way},__og$q)}`, false]);
    }
    return out;
}

async function setBreakpoints(id) {
    const { locations } = await post('Debugger.getPossibleBreakpoints', { start: { scriptId: id, lineNumber: 0, columnNumber: 0 } });
    const planned = plan(locations);
    await Promise.all(planned.map(async ([l, condition, stops]) => {
        const { breakpointId } = await post('Debugger.setBreakpoint', {
            location: { scriptId: id, lineNumber: l.lineNumber, columnNumber: l.columnNumber }, condition,
        });
        if (stops) stopping.add(breakpointId);
    }));
}

async function paused({ params }) {
    if (params.reason === 'instrumentation') {
        const data = params.data || {};
        if (data.url === SOURCE_URL && scriptId === null) {
            scriptId = data.scriptId;
            await setBreakpoints(scriptId);
            await post('Debugger.removeInstrumentationBreakpoint', { instrumentation: 'beforeScriptExecution' }).catch(() => {});
        }
        return post('Debugger.resume');
    }
    const top = params.callFrames[0];
    if (top && top.returnValue !== undefined && (params.hitBreakpoints || []).some((b) => stopping.has(b))) {
        const v = top.returnValue;
        const argument = v.objectId ? { objectId: v.objectId } : v.unserializableValue !== undefined ? { unserializableValue: v.unserializableValue }
            : v.type === 'undefined' ? {} : { value: v.value };
        const answer = await post('Runtime.callFunctionOn', {
            functionDeclaration: `function (v) { ${REC}.returned(v); }`, objectId: top.scopeChain[0].object.objectId, arguments: [argument], silent: true,
        });
        if (answer.exceptionDetails) throw new Error(answer.exceptionDetails.text);
    }
    return post('Debugger.resume');   // anything else, a debugger statement included, goes on
}

session.on('Debugger.paused', (message) => {
    paused(message).catch((error) => {
        post('Runtime.evaluate', { expression: `${REC}.fault(${JSON.stringify(String(error && error.stack || error).slice(0, 600))})` })
            .finally(() => post('Debugger.resume').catch(() => {}));
    });
});

// The port keeps this thread alive: an inspector session alone doesn't.
parentPort.on('message', () => {});

(async () => {
    await post('Debugger.enable');
    await post('Debugger.setInstrumentationBreakpoint', { instrumentation: 'beforeScriptExecution' });
    parentPort.postMessage({ ready: true });
})().catch((error) => parentPort.postMessage({ error: `the debugger did not start: ${error && error.message}` }));
