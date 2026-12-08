// What the learner's JavaScript says, read from its syntax (the JavaScript recorder): its functions and which
// of them are recorded, the variables each can see at a place, the names it shares with the function that made it, its loops,
// the line each place of the code stands on, and its roles (formats/trace.schema.json roles).
//
// Node exposes no parser, so this reads the code with acorn 8.18.0 (acorn.js beside this file, MIT, its notice in
// acorn-LICENSE.txt), copied unchanged from its package.
'use strict';

const acorn = require('./acorn.js');

const NAME = /^[A-Za-z_][A-Za-z0-9_]*$/;
const FUNCTIONS = new Set(['FunctionDeclaration', 'FunctionExpression', 'ArrowFunctionExpression']);
const LOOPS = new Set(['ForStatement', 'ForInStatement', 'ForOfStatement', 'WhileStatement', 'DoWhileStatement']);
// Calls that take an item off a list or a queue, and calls that put one in (recorder.py TAKES_OFF and PUTS_IN).
const TAKES_OFF = new Set(['pop', 'shift', 'dequeue']);
const PUTS_IN = new Set(['push', 'unshift', 'add', 'enqueue']);

function children(node) {
    const out = [];
    for (const key of Object.keys(node)) {
        if (key === 'loc' || key === 'type' || key === 'start' || key === 'end') continue;
        const value = node[key];
        if (Array.isArray(value)) {
            for (const v of value) if (v && typeof v.type === 'string') out.push(v);
        } else if (value && typeof value.type === 'string') {
            out.push(value);
        }
    }
    return out;
}

/** The function a function value is named by, or null for a callback that has none of its own. */
function naming(fn, parent, grand) {
    const keyName = (key, computed) => (!computed && key && key.type === 'Identifier' ? key.name
        : !computed && key && key.type === 'Literal' && typeof key.value === 'string' ? key.value : null);
    if (fn.type === 'FunctionDeclaration') return { name: fn.id ? fn.id.name : null, kind: 'function' };
    if (parent) {
        if (parent.type === 'VariableDeclarator' && parent.init === fn && parent.id.type === 'Identifier') return { name: parent.id.name, kind: 'function' };
        if (parent.type === 'AssignmentExpression' && parent.right === fn) {
            if (parent.left.type === 'Identifier') return { name: parent.left.name, kind: 'function' };
            if (parent.left.type === 'MemberExpression') {
                const name = keyName(parent.left.property, parent.left.computed);
                if (name !== null) return { name, kind: parent.left.object.type === 'ThisExpression' ? 'function' : 'method' };
            }
        }
        if (parent.type === 'MethodDefinition' && parent.value === fn) {
            const name = keyName(parent.key, parent.computed);
            const klass = grand && grand.klass;
            if (parent.kind === 'constructor') return { name: 'constructor', kind: 'constructor', className: klass };
            if (name !== null) return { name, kind: parent.static ? 'function' : 'method' };
        }
        if (parent.type === 'Property' && parent.value === fn) {
            const name = keyName(parent.key, parent.computed);
            if (name !== null) return { name, kind: parent.method || fn.type === 'FunctionExpression' ? 'method' : 'function' };
        }
        if (parent.type === 'PropertyDefinition' && parent.value === fn) {
            const name = keyName(parent.key, parent.computed);
            if (name !== null) return { name, kind: 'function' };
        }
    }
    if (fn.type === 'FunctionExpression' && fn.id) return { name: fn.id.name, kind: 'function' };
    return { name: null, kind: 'function' };
}

/**
 * The code's facts. Throws acorn's SyntaxError when the code does not parse.
 *
 * functions: every function, by id (its index), with its range and whether it is recorded. A recorded function is one with a
 * name of its own (declared, or given to a variable, a property or a method) whose body is a block; an arrow written as one
 * expression counts only at the file's top level, where it can be the function the test calls. The others are callbacks, which
 * recorder.py's lambdas are: their lines are no frames, and what they do shows on the line that ran them.
 */
function analyse(source) {
    const ast = acorn.parse(source, { ecmaVersion: 'latest', sourceType: 'script', locations: true, allowHashBang: true });
    const lineStarts = [0];
    for (let i = 0; i < source.length; i++) if (source[i] === '\n') lineStarts.push(i + 1);

    const functions = [];
    const scopes = [];
    const references = [];   // {name, at, scope, fn}
    const statements = [];   // {start, end, line, fn}: the statements of each function's own body, nested functions left out
    const heads = [];        // {start, end, line, fn, loop, part}: a loop's header parts

    function newScope(kind, node, parent, fn) {
        const scope = { kind, start: node.start, end: node.end, parent, fn, decls: new Map() };
        scopes.push(scope);
        return scope;
    }
    const functionScope = (scope) => {
        while (scope.kind !== 'function' && scope.kind !== 'script') scope = scope.parent;
        return scope;
    };
    // Where a lexical name can first be read: the end of its declarator, when its value is in it. And the statements after
    // its declaration, in the same list: a name never written again need only be read there (see stable, below).
    let readyAt = null;
    let siblingsAt = null;
    function declare(scope, id, kind) {
        const known = scope.decls.get(id.name);
        if (known) {
            known.written = true;   // declared twice (var): written again
            return;
        }
        scope.decls.set(id.name, { name: id.name, kind, at: id.start, ready: readyAt === null ? id.end : readyAt, siblings: siblingsAt, written: false, scope });
    }
    const startsOf = (list, after) => (list || []).filter((s) => s.start >= after).map((s) => s.start);
    const bodyOf = (node) => (node.type === 'BlockStatement' ? node.body : [node]);
    // A pattern's names: declared in `scope`, or (scope null) read and written where they are.
    function pattern(node, scope, kind, at, fn) {
        if (!node) return;
        switch (node.type) {
        case 'Identifier':
            if (scope) declare(scope, node, kind);
            else references.push({ name: node.name, at: node.start, scope: at, fn, write: true });
            return;
        case 'ObjectPattern':
            for (const p of node.properties) {
                if (p.type === 'RestElement') pattern(p.argument, scope, kind, at, fn);
                else {
                    if (p.computed) walk(p.key, at, fn);
                    pattern(p.value, scope, kind, at, fn);
                }
            }
            return;
        case 'ArrayPattern':
            for (const e of node.elements) pattern(e, scope, kind, at, fn);
            return;
        case 'RestElement':
            pattern(node.argument, scope, kind, at, fn);
            return;
        case 'AssignmentPattern':
            pattern(node.left, scope, kind, at, fn);
            walk(node.right, at, fn);
            return;
        default:
            walk(node, at, fn);   // a member expression written to
        }
    }

    // The classes around a node, for a constructor's class name.
    const classNames = [];
    // Where a node stands, within its own function: inside a for...of loop's body or a try that has a finally (where V8 has
    // no place at a return), and inside a finally.
    let quiet = 0;
    let finale = 0;

    function func(node, parent, scope, fn) {
        const named = naming(node, parent, { klass: classNames[classNames.length - 1] });
        const outer = fn;
        let top = true;
        for (let f = outer; f; f = f.parent) top = false;
        const block = node.body.type === 'BlockStatement';
        const recorded = named.name !== null && (block || top);
        const entry = {
            id: functions.length, node, name: named.name, kind: named.kind, className: named.className || null, parent: outer,
            start: node.start, end: node.end, recorded, generator: Boolean(node.generator || node.async),
            params: [], loops: [], roles: null, returns: [], body: null,
        };
        functions.push(entry);
        const around = [quiet, finale];
        quiet = 0;
        finale = 0;
        if (node.type === 'FunctionDeclaration' && node.id) declare(scope, node.id, 'function');
        const own = newScope('function', node, scope, entry);
        if (node.type === 'FunctionExpression' && node.id) declare(own, node.id, 'function');
        siblingsAt = block ? startsOf(node.body.body, 0) : [node.body.start];
        for (const p of node.params) {
            const id = p.type === 'Identifier' ? p : p.type === 'AssignmentPattern' && p.left.type === 'Identifier' ? p.left
                : p.type === 'RestElement' && p.argument.type === 'Identifier' ? p.argument : null;
            if (id) entry.params.push(id.name);
            pattern(p, own, 'param', own, entry);
        }
        siblingsAt = null;
        if (block) {
            for (const s of node.body.body) walk(s, own, entry, node.body);
        } else {
            statements.push({ start: node.body.start, end: node.body.end, line: node.body.loc.start.line, fn: entry });
            entry.expression = true;
            entry.body = readable(node.body) ? source.slice(node.body.start, node.body.end) : null;
            entry.bodyLine = node.body.loc.start.line;
            walk(node.body, own, entry);
        }
        [quiet, finale] = around;
    }

    function walk(node, scope, fn, parent) {
        if (!node) return;
        const t = node.type;
        if (FUNCTIONS.has(t)) return func(node, parent, scope, fn);
        if (/(Statement|Declaration)$/.test(t) && t !== 'BlockStatement' && t !== 'FunctionDeclaration' && t !== 'ClassDeclaration' && fn) {
            statements.push({ start: node.start, end: node.end, line: node.loc.start.line, fn, fin: finale > 0 });
        }
        switch (t) {
        case 'Identifier':
            references.push({ name: node.name, at: node.start, scope, fn });
            return;
        case 'VariableDeclaration': {
            const target = node.kind === 'var' ? functionScope(scope) : scope;
            const list = parent && (parent.type === 'BlockStatement' || parent.type === 'StaticBlock') ? parent.body
                : parent && parent.type === 'SwitchCase' ? parent.consequent
                    : parent && LOOPS.has(parent.type) ? bodyOf(parent.body) : null;
            for (const d of node.declarations) {
                readyAt = d.end;
                siblingsAt = list ? startsOf(list, node.end) : null;
                pattern(d.id, target, node.kind, scope, fn);
                readyAt = null;
                siblingsAt = null;
                walk(d.init, scope, fn, d);
            }
            return;
        }
        case 'ClassDeclaration':
        case 'ClassExpression': {
            if (t === 'ClassDeclaration' && node.id) declare(scope, node.id, 'class');
            const name = node.id ? node.id.name : parent && parent.type === 'VariableDeclarator' && parent.id.type === 'Identifier' ? parent.id.name : null;
            walk(node.superClass, scope, fn, node);
            classNames.push(name);
            for (const member of node.body.body) walk(member, scope, fn, node.body);
            classNames.pop();
            return;
        }
        case 'MethodDefinition':
        case 'PropertyDefinition':
            if (node.computed) walk(node.key, scope, fn, node);
            walk(node.value, scope, fn, node);
            return;
        case 'StaticBlock': {
            const inner = newScope('block', node, scope, fn);
            for (const s of node.body) walk(s, inner, fn, node);
            return;
        }
        case 'Property':
            if (node.computed) walk(node.key, scope, fn, node);
            walk(node.value, scope, fn, node);
            return;
        case 'MemberExpression':
            walk(node.object, scope, fn, node);
            if (node.computed) walk(node.property, scope, fn, node);
            return;
        case 'ReturnStatement':
            if (fn) {
                // A return V8 gives no place to (quiet) is read before it runs, so its value must be one that can be worked out
                // again without an effect: what readable allows, or a new list or object of such parts (a copy, then).
                const ok = quiet ? evaluable : readable;
                fn.returns.push({ start: node.start, end: node.end, line: node.loc.start.line, quiet: quiet > 0,
                    value: node.argument === null ? '' : ok(node.argument) ? source.slice(node.argument.start, node.argument.end) : null });
            }
            walk(node.argument, scope, fn, node);
            return;
        case 'LabeledStatement':
            walk(node.body, scope, fn, node);
            return;
        case 'BreakStatement':
        case 'ContinueStatement':
        case 'MetaProperty':
            return;
        case 'UpdateExpression':
            if (node.argument.type === 'Identifier') references.push({ name: node.argument.name, at: node.argument.start, scope, fn, write: true });
            else walk(node.argument, scope, fn, node);
            return;
        case 'AssignmentExpression':
            pattern(node.left, null, null, scope, fn);
            walk(node.right, scope, fn, node);
            return;
        case 'BlockStatement':
        case 'SwitchStatement': {
            const inner = newScope('block', node, scope, fn);
            if (t === 'SwitchStatement') {
                walk(node.discriminant, scope, fn, node);
                for (const c of node.cases) walk(c, inner, fn, node);
            } else {
                for (const s of node.body) walk(s, inner, fn, node);
            }
            return;
        }
        case 'TryStatement':
            if (node.finalizer) quiet++;
            walk(node.block, scope, fn, node);
            walk(node.handler, scope, fn, node);
            if (node.finalizer) {
                quiet--;
                finale++;
                walk(node.finalizer, scope, fn, node);
                finale--;
            }
            return;
        case 'CatchClause': {
            const inner = newScope('block', node, scope, fn);
            siblingsAt = startsOf(node.body.body, 0);
            pattern(node.param, inner, 'let', inner, fn);
            siblingsAt = null;
            for (const s of node.body.body) walk(s, inner, fn, node.body);
            return;
        }
        default:
            break;
        }
        if (LOOPS.has(t)) return loop(node, scope, fn);
        for (const child of children(node)) walk(child, scope, fn, node);
    }

    function loop(node, scope, fn) {
        const t = node.type;
        const inner = (t === 'ForStatement' && node.init && node.init.type === 'VariableDeclaration' && node.init.kind !== 'var')
            || ((t === 'ForInStatement' || t === 'ForOfStatement') && node.left.type === 'VariableDeclaration' && node.left.kind !== 'var')
            ? newScope('block', node, scope, fn) : scope;
        const line = node.loc.start.line;
        const index = fn ? fn.loops.length : -1;
        if (fn) {
            const body = node.body.type === 'BlockStatement' ? node.body.body : [node.body];
            const first = body.length ? body[0].loc.start.line : -1;
            const last = body.length ? Math.max(...body.map((s) => s.loc.end.line)) : -1;
            const head = t === 'DoWhileStatement' ? node.test.loc.start.line : line;
            // A loop written on one line: its passes are told by its body's places, not by its lines.
            const oneLine = first === head && last === head;
            fn.loops.push({ head, first, last, start: node.body.start, end: node.body.end, oneLine });
        }
        // after: a part that runs after another written later (a for...of takes its list before its item).
        const head = (part, kind, after = -1) => {
            if (part && fn) heads.push({ start: part.start, end: part.end, line: t === 'DoWhileStatement' ? part.loc.start.line : line, fn, loop: index, kind, after });
        };
        if (t === 'ForStatement') {
            head(node.init, 'init');
            // With a first part and an update, the test is never the first thing a look at the header does: no stop needed.
            head(node.test, node.init && node.update ? 'skip' : 'test');
            head(node.update, 'update');
            walk(node.init, inner, fn, node);
            walk(node.test, inner, fn, node);
            walk(node.update, inner, fn, node);
        } else if (t === 'ForInStatement' || t === 'ForOfStatement') {
            head(node.left, 'test', node.right.start);
            head(node.right, 'init');
            if (node.left.type === 'VariableDeclaration') {
                const target = node.left.kind === 'var' ? functionScope(scope) : inner;
                siblingsAt = startsOf(bodyOf(node.body), 0);
                for (const d of node.left.declarations) pattern(d.id, target, node.left.kind, inner, fn);
                siblingsAt = null;
            } else {
                pattern(node.left, null, null, inner, fn);
            }
            walk(node.right, inner, fn, node);
        } else {
            head(node.test, 'test');
            walk(node.test, scope, fn, node);
        }
        if (t === 'ForOfStatement') quiet++;
        walk(node.body, inner, fn, node);
        if (t === 'ForOfStatement') quiet--;
    }

    const script = newScope('script', ast, null, null);
    for (const s of ast.body) walk(s, script, null, ast);

    // Each reference, to the declaration it reads.
    function resolve(ref) {
        for (let s = ref.scope; s; s = s.parent) {
            const d = s.decls.get(ref.name);
            if (d) return d;
        }
        return null;
    }
    const recordedOf = (fn) => {
        while (fn && !fn.recorded) fn = fn.parent;
        return fn;
    };
    const ownerOf = (scope) => functionScope(scope).fn;

    for (const fn of functions) {
        fn.decls = [];
        fn.shares = [];
    }
    for (const ref of references) {
        if (ref.write) {
            const d = resolve(ref);
            if (d) d.written = true;
        }
    }
    for (const scope of scopes) {
        const owner = ownerOf(scope);
        if (!owner) continue;
        for (const d of scope.decls.values()) {
            if (d.kind === 'function' || d.kind === 'class' || !NAME.test(d.name)) continue;
            const param = d.kind === 'param' ? owner.params.indexOf(d.name) : -1;
            // A lexical declaration can't be read before the place it is written: V8's debugger answers with a stale value there.
            const from = d.kind === 'var' || d.kind === 'param' ? -1 : d.ready;
            // A name never written after its declaration is stable: read where its declaration's list goes on, not everywhere.
            const stable = !d.written && d.siblings !== null;
            owner.decls.push({ name: d.name, start: scope.start, end: scope.end, from, stable, siblings: stable ? d.siblings : null,
                order: param >= 0 ? param - 1e9 : d.at });
        }
    }
    for (const ref of references) {
        const user = recordedOf(ref.fn);
        if (!user) continue;
        const d = resolve(ref);
        if (!d || d.kind === 'function' || d.kind === 'class' || !NAME.test(d.name)) continue;
        const owner = ownerOf(d.scope);
        if (!owner || owner === user || !owner.recorded) continue;
        let inside = false;
        for (let f = user.parent; f; f = f.parent) if (f === owner) inside = true;
        if (inside && !user.shares.some((s) => s.name === d.name)) user.shares.push({ name: d.name, owner: owner.id, written: d.written });
    }
    for (const fn of functions) {
        fn.decls.sort((a, b) => a.order - b.order);
        if (fn.recorded) fn.roles = rolesOf(fn.node);
    }

    return {
        lineStarts,
        functions: functions.map((f) => ({
            id: f.id, name: f.name, kind: f.kind, className: f.className, start: f.start, end: f.end, recorded: f.recorded,
            generator: f.generator, params: f.params, decls: f.decls, shares: f.shares, loops: f.loops, roles: f.roles,
            returns: f.returns, body: f.body, bodyLine: f.bodyLine || -1, expression: Boolean(f.expression),
            parent: f.parent ? f.parent.id : null,
        })),
        statements: statements.map((s) => ({ start: s.start, end: s.end, line: s.line, fn: s.fn.id, fin: s.fin })),
        heads: heads.map((h) => ({ start: h.start, end: h.end, line: h.line, fn: h.fn.id, loop: h.loop, kind: h.kind, after: h.after })),
    };
}

/**
 * Whether an expression can be worked out again where it was returned, to the same value and with no effect: it only reads
 * names and places and computes from them. A call, a new object, a write or a function can't be.
 */
function readable(node) {
    if (!node) return true;
    switch (node.type) {
    case 'Identifier':
    case 'Literal':
    case 'ThisExpression':
        return true;
    case 'TemplateLiteral':
        return node.expressions.every(readable);
    case 'MemberExpression':
        return readable(node.object) && (!node.computed || readable(node.property));
    case 'ChainExpression':
        return readable(node.expression);
    case 'UnaryExpression':
        return node.operator !== 'delete' && readable(node.argument);
    case 'BinaryExpression':
    case 'LogicalExpression':
        return readable(node.left) && readable(node.right);
    case 'ConditionalExpression':
        return readable(node.test) && readable(node.consequent) && readable(node.alternate);
    default:
        return false;
    }
}

const PURE_CALLS = new Set(['Number', 'String', 'Boolean', 'parseInt', 'parseFloat', 'BigInt']);
const PURE_STATICS = new Set(['Math', 'Object', 'Array', 'Number', 'String']);
const PURE_METHODS = new Set(['slice', 'join', 'concat', 'indexOf', 'lastIndexOf', 'includes', 'charAt', 'charCodeAt', 'codePointAt', 'at',
    'has', 'get', 'substring', 'substr', 'trim', 'trimStart', 'trimEnd', 'toUpperCase', 'toLowerCase', 'toString', 'toFixed', 'startsWith',
    'endsWith', 'split', 'repeat', 'padStart', 'padEnd', 'flat', 'keys', 'values', 'entries', 'from', 'of', 'isArray', 'isInteger', 'max',
    'min', 'abs', 'floor', 'ceil', 'round', 'trunc', 'sqrt', 'pow', 'sign', 'log2', 'log10', 'hypot', 'fromCharCode']);

/**
 * Whether an expression can be worked out a second time to the same value, or a copy of it, with no effect: what readable
 * allows, new lists and objects of such parts, and calls of a few functions of the language that only compute.
 */
function evaluable(node) {
    if (readable(node)) return true;
    switch (node.type) {
    case 'ArrayExpression':
        return node.elements.every((e) => e === null || evaluable(e.type === 'SpreadElement' ? e.argument : e));
    case 'ObjectExpression':
        return node.properties.every((p) => (p.type === 'SpreadElement' ? evaluable(p.argument) : !p.computed && evaluable(p.value)));
    case 'UnaryExpression':
        return node.operator !== 'delete' && evaluable(node.argument);
    case 'BinaryExpression':
    case 'LogicalExpression':
        return evaluable(node.left) && evaluable(node.right);
    case 'ConditionalExpression':
        return evaluable(node.test) && evaluable(node.consequent) && evaluable(node.alternate);
    case 'TemplateLiteral':
        return node.expressions.every(evaluable);
    case 'MemberExpression':
        return evaluable(node.object) && (!node.computed || evaluable(node.property));
    case 'ArrowFunctionExpression':
        return node.body.type !== 'BlockStatement' && evaluable(node.body);
    case 'NewExpression':
        return node.callee.type === 'Identifier' && ['Array', 'Set', 'Map'].includes(node.callee.name) && node.arguments.every(evaluable);
    case 'CallExpression': {
        const c = node.callee;
        const pure = (c.type === 'Identifier' && PURE_CALLS.has(c.name))
            || (c.type === 'MemberExpression' && !c.computed && PURE_METHODS.has(c.property.name)
                && (c.object.type === 'Identifier' && PURE_STATICS.has(c.object.name) ? true : evaluable(c.object)));
        return pure && node.arguments.every((a) => evaluable(a.type === 'SpreadElement' ? a.argument : a));
    }
    default:
        return false;
    }
}

// ---------------------------------------------------------------- roles (recorder.py roles_of, in JavaScript's words)

/** The nodes of a function's own body, in the order written, nested functions and classes left out. */
function ownNodes(fn) {
    const out = [];
    const visit = (node) => {
        out.push(node);
        for (const child of children(node)) {
            if (FUNCTIONS.has(child.type) || child.type === 'ClassDeclaration' || child.type === 'ClassExpression') continue;
            visit(child);
        }
    };
    if (fn.body.type === 'BlockStatement') for (const s of fn.body.body) visit(s);
    else visit(fn.body);
    return out.sort((a, b) => a.start - b.start);
}

const nameOf = (node) => (node && node.type === 'Identifier' ? node.name : null);
const subscript = (node) => node && node.type === 'MemberExpression' && node.computed;

/** [a, b] when the expression is a pair of bare names. */
function pairOf(node) {
    if (node && node.type === 'ArrayExpression' && node.elements.length === 2 && node.elements.every((e) => e && e.type === 'Identifier')) {
        return node.elements.map((e) => e.name).join(',');
    }
    if (node && node.type === 'ArrayPattern' && node.elements.length === 2 && node.elements.every((e) => e && e.type === 'Identifier')) {
        return node.elements.map((e) => e.name).join(',');
    }
    return null;
}

/** S, when this expression is an item of the variable S: S[k], S.pop(), S.shift(), S.dequeue(). */
function itemSource(node) {
    if (subscript(node) && node.object.type === 'Identifier') return node.object.name;
    if (node && node.type === 'CallExpression' && node.callee.type === 'MemberExpression' && !node.callee.computed
        && TAKES_OFF.has(nameOf(node.callee.property)) && node.callee.object.type === 'Identifier') {
        return node.callee.object.name;
    }
    return null;
}

/** L, when the expression is L.length, or L.length less something. */
function lengthOf(node) {
    if (node && node.type === 'BinaryExpression' && node.operator === '-') node = node.left;
    if (node && node.type === 'MemberExpression' && !node.computed && nameOf(node.property) === 'length' && node.object.type === 'Identifier') {
        return node.object.name;
    }
    return null;
}

function rolesOf(fn) {
    const nodes = ownNodes(fn);
    const inner = new Set(nodes.filter(subscript).map((n) => n.object));   // G[r] of G[r][c]: a cell's row, not an index
    const index = new Map();
    const cell = [];
    const positions = new Map();
    const add = (table, key, value) => {
        if (key === value) return;
        if (!table.has(key)) table.set(key, []);
        if (!table.get(key).includes(value)) table.get(key).push(value);
    };
    const bound = new Map();
    const pairBound = new Map();
    const put = new Map();
    const putPair = new Map();
    const putIn = (s, a) => {
        if (a && a.type === 'Identifier') {
            if (!put.has(s)) put.set(s, new Set());
            put.get(s).add(a.name);
        } else if (pairOf(a)) {
            if (!putPair.has(s)) putPair.set(s, new Set());
            putPair.get(s).add(pairOf(a));
        }
    };
    const target = (left) => (left && left.type === 'VariableDeclaration' ? left.declarations[0].id : left);
    for (const n of nodes) {
        if (subscript(n) && n.object.type === 'Identifier' && n.property.type === 'Identifier' && !inner.has(n)) add(index, n.property.name, n.object.name);
        if (n.type === 'ForStatement') {
            // for (let i = 0; i < L.length; i++), and for (let i = L.length - 1; i >= 0; i--)
            const init = n.init && n.init.type === 'VariableDeclaration' ? n.init.declarations[0] : null;
            const v = init ? nameOf(init.id) : n.init && n.init.type === 'AssignmentExpression' ? nameOf(n.init.left) : null;
            if (v) {
                const test = n.test && n.test.type === 'BinaryExpression' && nameOf(n.test.left) === v ? lengthOf(n.test.right) : null;
                const from = lengthOf(init ? init.init : n.init.right);
                if (test || from) add(index, v, test || from);
            }
        }
        if (n.type === 'ForOfStatement') {
            const t = target(n.left);
            const it = n.right;
            // for (const [i, x] of L.entries())
            if (t && t.type === 'ArrayPattern' && t.elements[0] && t.elements[0].type === 'Identifier' && it.type === 'CallExpression'
                && it.callee.type === 'MemberExpression' && nameOf(it.callee.property) === 'entries' && it.callee.object.type === 'Identifier') {
                add(index, t.elements[0].name, it.callee.object.name);
            }
            if (it.type === 'Identifier') {
                if (t && t.type === 'Identifier') bound.set(t.name, it.name);
                else if (pairOf(t)) pairBound.set(pairOf(t), it.name);
            }
        }
        if (n.type === 'VariableDeclarator' && n.init && itemSource(n.init)) {
            if (n.id.type === 'Identifier') bound.set(n.id.name, itemSource(n.init));
            else if (pairOf(n.id)) pairBound.set(pairOf(n.id), itemSource(n.init));
        }
        if (n.type === 'AssignmentExpression' && n.operator === '=' && itemSource(n.right)) {
            if (n.left.type === 'Identifier') bound.set(n.left.name, itemSource(n.right));
            else if (pairOf(n.left)) pairBound.set(pairOf(n.left), itemSource(n.right));
        }
        if (n.type === 'CallExpression' && n.callee.type === 'MemberExpression' && !n.callee.computed && n.callee.object.type === 'Identifier' && n.arguments.length) {
            const method = nameOf(n.callee.property);
            if (PUTS_IN.has(method) || method === 'set') putIn(n.callee.object.name, n.arguments[0]);
        }
        if (n.type === 'AssignmentExpression' && subscript(n.left) && n.left.object.type === 'Identifier') putIn(n.left.object.name, n.left.property);
    }
    for (const n of nodes) {
        if (!subscript(n)) continue;
        if (n.object.type === 'Identifier') {   // L[...]
            const list = n.object.name;
            const e = n.property;
            const s = itemSource(e);
            if (s) add(positions, s, list);
            if (e.type === 'Identifier') {
                for (const [source, names] of put) if (names.has(e.name)) add(positions, source, list);
                if (bound.has(e.name)) add(positions, bound.get(e.name), list);
            }
        } else if (subscript(n.object) && n.object.object.type === 'Identifier') {   // L[a][b]
            const list = n.object.object.name;
            const a = n.object.property;
            const b = n.property;
            if (a.type === 'Identifier' && b.type === 'Identifier') {
                if (!cell.some((c) => c[0] === a.name && c[1] === b.name && c[2] === list)) cell.push([a.name, b.name, list]);
                const pair = `${a.name},${b.name}`;
                for (const [source, pairs] of putPair) if (pairs.has(pair)) add(positions, source, list);
                if (pairBound.has(pair)) add(positions, pairBound.get(pair), list);
                else if (bound.has(a.name) && bound.has(b.name) && bound.get(a.name) === bound.get(b.name)) add(positions, bound.get(a.name), list);
            }
        }
    }
    const table = (map) => Object.fromEntries([...map].filter(([k, v]) => NAME.test(k) && v.every((x) => NAME.test(x)))
        .slice(0, 16).map(([k, v]) => [k, v.slice(0, 16)]));
    const out = {};
    if (index.size && Object.keys(table(index)).length) out.index = table(index);
    const cells = cell.filter((c) => c.every((x) => NAME.test(x)));
    if (cells.length) out.cell = cells.slice(0, 16);
    if (positions.size && Object.keys(table(positions)).length) out.positions = table(positions);
    return out;
}

module.exports = { analyse, NAME };
