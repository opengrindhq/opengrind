// OpenGrind test harness for JavaScript solutions.
//
// Used verbatim for every problem: everything problem-specific comes from the spec file.
// Protocol (shared by every language, see docs/mac/modules/runner.md):
//
//     node harness.js spec.json results.jsonl START
//
// The candidate's code is solution.js in the working directory. It runs as a classic
// script in this context, so its top-level `function`, `var`, `let`, `const` and `class`
// declarations are all reachable by name. Results go to the results file as JSON lines,
// never to stdout, so whatever the candidate prints cannot corrupt them.
'use strict';

const fs = require('fs');
const nodePath = require('path');
const util = require('util');
const vm = require('vm');

const SOURCE_FILE = 'solution.js';
// Every file of the candidate's project, as paths relative to the workspace. Set from the spec.
const PROJECT_FILES = new Set([SOURCE_FILE]);
const MAX_NODES = 1000000;

function ListNode(val, next) {
    this.val = (val === undefined ? 0 : val);
    this.next = (next === undefined ? null : next);
}

function TreeNode(val, left, right) {
    this.val = (val === undefined ? 0 : val);
    this.left = (left === undefined ? null : left);
    this.right = (right === undefined ? null : right);
}

// ------------------------------------------------------------------ priority queues
//
// The usual judge JavaScript environment has @datastructures-js/priority-queue (version 6)
// loaded as globals, and candidates used to it reach for it instead of writing a heap.
// This is the same API with the same ordering rules, written here (the package is MIT;
// no code copied) and checked against its source (priority-queue 6.4.0 on heap 4.3.7).
// The rule that matters: the heap moves `b` ahead of `a` only when `compare(a, b) > 0`,
// and never asks whether a result is negative or zero. That is what makes the boolean
// comparators judge solutions often use, such as `(a, b) => a > b`, order correctly, so
// nothing below compares a result any other way (Array.prototype.sort included).
// Version 5's `enqueue(element, priority)` and `{ element, priority }` results are not
// supported, as on the usual judges today.

class PriorityQueue {
    constructor(compare, values) {
        if (typeof compare !== 'function') {
            throw new TypeError('PriorityQueue needs a compare function, e.g. new PriorityQueue((a, b) => a - b)');
        }
        this._compare = compare;
        // A copy: the package adopts the caller's array and reorders it in place, which no
        // solution should rely on.
        this._nodes = Array.isArray(values) ? values.slice() : [];
        this.fix();
    }

    static fromArray(values, compare) { return new PriorityQueue(compare, values); }

    size() { return this._nodes.length; }
    isEmpty() { return this._nodes.length === 0; }
    clear() { this._nodes = []; this._back = null; }

    /** The element that comes out next, or null. */
    front() { return this._nodes.length > 0 ? this._nodes[0] : null; }

    /**
     * The element that comes out last, or null. Tracked rather than searched for, so it is
     * O(1) as in the package: a solution that checks back() on every step must not time
     * out here when it passes on a judge.
     */
    back() { return this._nodes.length > 0 ? this._back : null; }

    enqueue(element) {
        const nodes = this._nodes;
        nodes.push(element);
        this._siftUp(nodes, nodes.length - 1);
        if (nodes.length === 1 || this._compare(element, this._back) > 0) this._back = element;
        return this;
    }

    push(element) { return this.enqueue(element); }

    /** Removes and returns the element that comes out next, or null. */
    dequeue() {
        const nodes = this._nodes;
        if (nodes.length === 0) return null;
        const first = nodes[0];
        const last = nodes.pop();
        if (nodes.length > 0) {
            nodes[0] = last;
            this._siftDown(nodes, 0, nodes.length);
        }
        // The last element out can only come out first when everything left ties with it,
        // so the new front is a last element too (or null when the queue is now empty).
        if (first === this._back) this._back = this.front();
        return first;
    }

    pop() { return this.dequeue(); }

    contains(predicate) {
        if (typeof predicate !== 'function') throw new TypeError('contains takes a function, e.g. queue.contains((x) => x === 3)');
        return this._nodes.some(predicate);
    }

    /** Removes every element that matches and returns them in the order they would have come out. */
    remove(predicate) {
        if (typeof predicate !== 'function') throw new TypeError('remove takes a function, e.g. queue.remove((x) => x === 3)');
        const removed = [];
        const kept = [];
        for (const element of this.toArray()) (predicate(element) ? removed : kept).push(element);
        if (removed.length > 0) {
            this._nodes = kept;
            this.fix();
        }
        return removed;
    }

    /** The elements in the order they would come out, without removing them. */
    toArray() {
        // A heap sort of a copy. Each step moves the front behind the unsorted part and
        // sifts down exactly as dequeue() does, so ties come out in dequeue order too.
        const nodes = this._nodes.slice();
        for (let end = nodes.length - 1; end > 0; end--) {
            const front = nodes[0];
            nodes[0] = nodes[end];
            nodes[end] = front;
            this._siftDown(nodes, 0, end);
        }
        return nodes.reverse();
    }

    /** Restores the order after elements were changed in place. Returns the queue. */
    fix() {
        const nodes = this._nodes;
        for (let i = (nodes.length >> 1) - 1; i >= 0; i--) this._siftDown(nodes, i, nodes.length);
        // Some element that comes out last is always a leaf, and the leaves are the back half.
        this._back = null;
        if (nodes.length > 0) {
            let last = nodes.length >> 1;
            for (let i = last + 1; i < nodes.length; i++) {
                if (this._compare(nodes[i], nodes[last]) > 0) last = i;
            }
            this._back = nodes[last];
        }
        return this;
    }

    /** Drains the queue in order, as the package's iterator does: `[...queue]` empties it. */
    *[Symbol.iterator]() {
        for (let left = this._nodes.length; left > 0; left--) yield this.dequeue();
    }

    _siftUp(nodes, i) {
        while (i > 0) {
            const parent = (i - 1) >> 1;
            if (!(this._compare(nodes[parent], nodes[i]) > 0)) return;
            const element = nodes[i];
            nodes[i] = nodes[parent];
            nodes[parent] = element;
            i = parent;
        }
    }

    /** Sifts `nodes[i]` down within the first `size` nodes. */
    _siftDown(nodes, i, size) {
        for (;;) {
            const left = 2 * i + 1;
            if (left >= size) return;
            const right = left + 1;
            const child = right < size && this._compare(nodes[left], nodes[right]) > 0 ? right : left;
            if (!(this._compare(nodes[i], nodes[child]) > 0)) return;
            const element = nodes[i];
            nodes[i] = nodes[child];
            nodes[child] = element;
            i = child;
        }
    }
}

/**
 * The order of a MinPriorityQueue or MaxPriorityQueue: by the elements themselves, by a
 * function giving each element's priority, or, as the package's 6.4 still accepts, by an
 * options object's own `compare`. Ties never come back as 0, as in the package; under the
 * `> 0` rule that changes nothing, but a NaN or undefined priority then orders as it does
 * on the usual judges.
 */
function queueCompare(name, options, smallestFirst) {
    if (options && typeof options === 'object' && typeof options.compare === 'function') {
        const compare = options.compare;
        return (a, b) => (compare(a, b) <= 0 ? -1 : 1);
    }
    if (options && typeof options !== 'function') {
        throw new TypeError(`${name} takes a function that returns an element's priority, e.g. new ${name}((task) => task.cost); `
            + 'an options object such as { priority } is the old version 5 API');
    }
    const priority = options || ((element) => element);
    return smallestFirst
        ? (a, b) => (priority(a) <= priority(b) ? -1 : 1)
        : (a, b) => (priority(a) < priority(b) ? 1 : -1);
}

class MinPriorityQueue extends PriorityQueue {
    constructor(options, values) { super(queueCompare('MinPriorityQueue', options, true), values); }

    static fromArray(values, options) { return new MinPriorityQueue(options, values); }
}

class MaxPriorityQueue extends PriorityQueue {
    constructor(options, values) { super(queueCompare('MaxPriorityQueue', options, false), values); }

    static fromArray(values, options) { return new MaxPriorityQueue(options, values); }
}

const PRIORITY_QUEUE_MODULE = '@datastructures-js/priority-queue';

// ------------------------------------------------------------------ kinds
//
// The structures and APIs some questions need beyond lists, trees and linked lists, in the
// shape interviews use. Several structures are all called Node, so a question
// gets only the classes and functions of the kinds its signature uses (installKinds).

const orNull = (value) => (value === undefined ? null : value);
const present = (value) => value !== null && value !== undefined;

const NODES = {
    graph: class Node {
        constructor(val, neighbors) {
            this.val = (val === undefined ? 0 : val);
            this.neighbors = (neighbors === undefined ? [] : neighbors);
        }
    },
    narytree: class Node {
        constructor(val, children) {
            this.val = (val === undefined ? 0 : val);
            this.children = (children === undefined ? [] : children);
        }
    },
    randomlist: class Node {
        constructor(val, next, random) {
            this.val = (val === undefined ? 0 : val);
            this.next = orNull(next);
            this.random = orNull(random);
        }
    },
    nexttree: class Node {
        constructor(val, left, right, next) {
            this.val = (val === undefined ? 0 : val);
            this.left = orNull(left);
            this.right = orNull(right);
            this.next = orNull(next);
        }
    },
    multilevel: class Node {
        constructor(val, prev, next, child) {
            this.val = (val === undefined ? 0 : val);
            this.prev = orNull(prev);
            this.next = orNull(next);
            this.child = orNull(child);
        }
    },
    dlist: class Node {
        constructor(val, prev, next) {
            this.val = (val === undefined ? 0 : val);
            this.prev = orNull(prev);
            this.next = orNull(next);
        }
    },
    treelist: class Node {
        constructor(val, left, right) {
            this.val = (val === undefined ? 0 : val);
            this.left = orNull(left);
            this.right = orNull(right);
        }
    },
    quadtree: class Node {
        constructor(val, isLeaf, topLeft, topRight, bottomLeft, bottomRight) {
            this.val = (val === undefined ? false : val);
            this.isLeaf = (isLeaf === undefined ? false : isLeaf);
            this.topLeft = orNull(topLeft);
            this.topRight = orNull(topRight);
            this.bottomLeft = orNull(bottomLeft);
            this.bottomRight = orNull(bottomRight);
        }
    },
};

/** An integer, or a list of NestedIntegers: NestedInteger() is an empty list. */
class NestedInteger {
    constructor(value) {
        this._value = orNull(value);
        this._list = [];
    }

    isInteger() { return this._value !== null; }

    /** The integer it holds, or null when it holds a list. */
    getInteger() { return this._value; }

    setInteger(value) { this._value = value; }

    add(item) {
        this._value = null;
        this._list.push(item);
    }

    /** The list it holds (empty when it holds an integer). */
    getList() { return this._value === null ? this._list : []; }
}

class Employee {
    constructor(id, importance, subordinates) {
        this.id = (id === undefined ? 0 : id);
        this.importance = (importance === undefined ? 0 : importance);
        this.subordinates = (subordinates === undefined ? [] : subordinates);
    }
}

// The APIs keep the test's data in private fields: a solution sees only the calls.

class MountainArray {
    #values;
    #maxCalls;
    #test;
    #calls = 0;

    constructor(values, maxCalls, test) {
        this.#values = values;
        this.#maxCalls = maxCalls;
        this.#test = test;
    }

    get(index) {
        if (++this.#calls > this.#maxCalls) throw this.#test.misuse(`called get more than ${this.#maxCalls} times`);
        if (!(Number.isInteger(index) && index >= 0 && index < this.#values.length)) throw new Error(`get(${index}) is out of range`);
        return this.#values[index];
    }

    length() { return this.#values.length; }
}

class Master {
    #secret;
    #guesses;
    #calls = 0;
    #found = false;

    constructor(secret, guesses) {
        this.#secret = secret;
        this.#guesses = guesses;
    }

    /** How many positions match the secret; -1 for another length, and for every call past the allowed guesses. */
    guess(word) {
        if (++this.#calls > this.#guesses) return -1;
        if (typeof word !== 'string' || word.length !== this.#secret.length) return -1;
        if (word === this.#secret) this.#found = true;
        let same = 0;
        for (let i = 0; i < word.length; i++) if (word[i] === this.#secret[i]) same++;
        return same;
    }

    /** The answer: whether the secret was guessed within the allowed guesses. */
    static found(master) { return master.#found; }
}

/** Counts the calls to one provided object against its maxCalls; the call past it fails the test even if caught. */
class Calls {
    #max;
    #test;
    #count = 0;

    constructor(max, test) {
        this.#max = max;
        this.#test = test;
    }

    count(name) {
        if (++this.#count > this.#max) throw this.#test.misuse(`called ${name} more than ${this.#max} times`);
    }
}

class BinaryMatrix {
    #rows;
    #calls;

    constructor(rows, maxCalls, test) {
        this.#rows = rows;
        this.#calls = new Calls(maxCalls, test);
    }

    get(row, col) {
        this.#calls.count('get');
        if (!(Number.isInteger(row) && Number.isInteger(col) && row >= 0 && row < this.#rows.length && col >= 0 && col < this.#rows[row].length)) {
            throw new Error(`get(${row}, ${col}) is out of range`);
        }
        return this.#rows[row][col];
    }

    dimensions() { return [this.#rows.length, this.#rows.length === 0 ? 0 : this.#rows[0].length]; }
}

class HtmlParser {
    #links;
    #calls;

    constructor(links, maxCalls, test) {
        this.#links = links;
        this.#calls = new Calls(maxCalls, test);
    }

    getUrls(url) {
        this.#calls.count('getUrls');
        return Object.hasOwn(this.#links, url) ? this.#links[url].slice() : [];
    }
}

class ArrayReader {
    #values;
    #calls;

    constructor(values, maxCalls, test) {
        this.#values = values;
        this.#calls = new Calls(maxCalls, test);
    }

    length() { return this.#values.length; }

    #at(i) {
        if (!(Number.isInteger(i) && i >= 0 && i < this.#values.length)) throw new Error(`index ${i} is out of range`);
        return this.#values[i];
    }

    /** Four increasing indices of a 0/1 array: 4 if the values are all equal, 2 if three are, 0 if two and two. */
    query(a, b, c, d) {
        this.#calls.count('query');
        if (!(a < b && b < c && c < d)) throw new Error('query needs four different indices in increasing order');
        const ones = this.#at(a) + this.#at(b) + this.#at(c) + this.#at(d);
        return ones === 0 || ones === 4 ? 4 : ones === 2 ? 0 : 2;
    }

    /** 1, 0 or -1: the sum of l..r against the sum of x..y (inclusive, equally long). */
    compareSub(l, r, x, y) {
        this.#calls.count('compareSub');
        if (!(l <= r && x <= y && r - l === y - x)) throw new Error('compareSub needs two ranges of the same length');
        let left = 0;
        let right = 0;
        for (let i = l; i <= r; i++) left += this.#at(i);
        for (let i = x; i <= y; i++) right += this.#at(i);
        return Math.sign(left - right);
    }
}

class Sea {
    #ships;
    #calls;

    constructor(ships, maxCalls, test) {
        this.#ships = ships;
        this.#calls = new Calls(maxCalls, test);
    }

    hasShips(topRight, bottomLeft) {
        this.#calls.count('hasShips');
        if (topRight[0] < bottomLeft[0] || topRight[1] < bottomLeft[1]) throw new Error('hasShips needs topRight to be above and to the right of bottomLeft');
        return this.#ships.some(([x, y]) => bottomLeft[0] <= x && x <= topRight[0] && bottomLeft[1] <= y && y <= topRight[1]);
    }
}

/** A hidden grid of costs (0 is a wall); the code starts at one cell and looks for the target. */
class GridMaster {
    static #STEPS = { U: [-1, 0], D: [1, 0], L: [0, -1], R: [0, 1] };
    #grid;
    #at;
    #target;
    #calls;

    constructor(grid, start, target, maxCalls, test) {
        this.#grid = grid;
        this.#at = start.slice();
        this.#target = target;
        this.#calls = new Calls(maxCalls, test);
    }

    #next(direction) {
        const step = GridMaster.#STEPS[direction];
        if (step === undefined || typeof direction !== 'string') throw new Error(`direction ${JSON.stringify(direction)} is not one of U, D, L, R`);
        const row = this.#at[0] + step[0];
        const col = this.#at[1] + step[1];
        const open = row >= 0 && row < this.#grid.length && col >= 0 && col < this.#grid[row].length && this.#grid[row][col] > 0;
        return open ? [row, col] : null;
    }

    canMove(direction) {
        this.#calls.count('canMove');
        return this.#next(direction) !== null;
    }

    /** Moves and returns the cost of the cell moved to, or -1 (and stays) if it is a wall or off the grid. */
    move(direction) {
        this.#calls.count('move');
        const to = this.#next(direction);
        if (to === null) return -1;
        this.#at = to;
        return this.#grid[to[0]][to[1]];
    }

    isTarget() {
        this.#calls.count('isTarget');
        return this.#at[0] === this.#target[0] && this.#at[1] === this.#target[1];
    }
}

/** A robot facing up on a hidden grid (1 is open, 0 is a wall). The answer: whether it cleaned every cell it could reach. */
class Robot {
    static #STEPS = [[-1, 0], [0, 1], [1, 0], [0, -1]];
    #grid;
    #origin;
    #at;
    #facing = 0;
    #cleaned = new Set();
    #calls;

    constructor(grid, row, col, maxCalls, test) {
        this.#grid = grid;
        this.#origin = this.#at = [row, col];
        this.#calls = new Calls(maxCalls, test);
    }

    #open(row, col) { return row >= 0 && row < this.#grid.length && col >= 0 && col < this.#grid[row].length && this.#grid[row][col] === 1; }

    move() {
        this.#calls.count('move');
        const step = Robot.#STEPS[this.#facing];
        const row = this.#at[0] + step[0];
        const col = this.#at[1] + step[1];
        if (!this.#open(row, col)) return false;
        this.#at = [row, col];
        return true;
    }

    turnLeft() {
        this.#calls.count('turnLeft');
        this.#facing = (this.#facing + 3) % 4;
    }

    turnRight() {
        this.#calls.count('turnRight');
        this.#facing = (this.#facing + 1) % 4;
    }

    clean() {
        this.#calls.count('clean');
        this.#cleaned.add(this.#at.join(','));
    }

    static done(robot) {
        const seen = new Set([robot.#origin.join(',')]);
        const stack = [robot.#origin];
        while (stack.length > 0) {
            const [row, col] = stack.pop();
            for (const [dr, dc] of Robot.#STEPS) {
                const key = `${row + dr},${col + dc}`;
                if (!seen.has(key) && robot.#open(row + dr, col + dc)) {
                    seen.add(key);
                    stack.push([row + dr, col + dc]);
                }
            }
        }
        return [...seen].every((key) => robot.#cleaned.has(key));
    }
}

/** What a method that fills a `readbuf` answers: the text in the first `count` places. */
function readText(buf, count) {
    if (!(Number.isInteger(count) && count >= 0 && count <= buf.length)) throw new Error(`returned ${JSON.stringify(count)}, but the buffer holds ${buf.length} characters`);
    const text = buf.slice(0, count).join('');
    if (text.length !== count || text.includes('\0')) throw new Error(`returned ${count}, but the first ${count} places of the buffer were not all written`);
    return text;
}

const FORMULAS = [
    null,
    (x, y) => x + y,
    (x, y) => x * y,
    (x, y) => x * x + y,
    (x, y) => x + y * y,
    (x, y) => x * x + y * y,
    (x, y) => x * y + x + y,
    (x, y) => 2 * x + 3 * y,
    (x, y) => x * x * x + y,
    (x, y) => x + y * y * y,
];

class CustomFunction {
    #formula;

    constructor(id) {
        if (!(Number.isInteger(id) && id >= 1 && id < FORMULAS.length)) throw new CaseFailure(`test data: there is no formula ${id}`, 'internal');
        this.#formula = FORMULAS[id];
    }

    f(x, y) { return this.#formula(x, y); }
}

class Iterator {
    #values;
    #next = 0;

    constructor(values) {
        this.#values = values;
    }

    hasNext() { return this.#next < this.#values.length; }

    next() {
        if (this.#next >= this.#values.length) throw new Error('next() called with no elements left');
        return this.#values[this.#next++];
    }
}

// The functions some questions call without being passed them. Building the test value of the
// parameter that isn't passed sets what they answer in that test.
const answers = new Map();

function providedNow(name) {
    const answer = answers.get(name);
    if (answer === undefined) throw new Error(`${name} can only be called while a test runs`);
    return answer;
}

function isBadVersion(version) { return providedNow('isBadVersion')(version); }
function guess(num) { return providedNow('guess')(num); }
function rand7() { return providedNow('rand7')(); }
function read4(buf4) { return providedNow('read4')(buf4); }

/** `answer` under the name a solution calls, failing the test past `maxCalls` calls. */
function provide(name, maxCalls, test, answer) {
    let calls = 0;
    answers.set(name, (...args) => {
        if (++calls > maxCalls) throw test.misuse(`called ${name} more than ${maxCalls} times`);
        return answer(...args);
    });
    return null;
}

/** Uniform draws from 1 to 7, the same for the same seed (mulberry32, with rejection so no value is favoured). */
function sevens(seed) {
    let state = Number(seed) >>> 0;
    const word = () => {
        state = (state + 0x6D2B79F5) >>> 0;
        let t = Math.imul(state ^ (state >>> 15), state | 1);
        t ^= t + Math.imul(t ^ (t >>> 7), t | 61);
        return (t ^ (t >>> 14)) >>> 0;
    };
    const limit = 2 ** 32 - (2 ** 32 % 7);
    return () => {
        for (;;) {
            const w = word();
            if (w < limit) return 1 + (w % 7);
        }
    };
}

/** What each kind makes available by name, besides Node. */
const KIND_GLOBALS = {
    nested: { NestedInteger },
    employee: { Employee },
    mountain: { MountainArray },
    master: { Master },
    formula: { CustomFunction },
    iterator: { Iterator },
    badversion: { isBadVersion },
    guessgame: { guess },
    rand7: { rand7 },
    read4: { read4 },
    matrix: { BinaryMatrix },
    pages: { HtmlParser },
    reader: { ArrayReader },
    sea: { Sea },
    gridmaster: { GridMaster },
    robot: { Robot },
};

/** The kinds a signature names, lists unwrapped. */
function kindsOf(signature) {
    const types = signature.kind === 'function'
        ? [...signature.function.params.map((p) => p.type), signature.function.returns]
        : [...signature.design.constructor.map((p) => p.type),
            ...signature.design.methods.flatMap((m) => [m.returns, ...m.params.map((p) => p.type)])];
    return types.map((text) => {
        let type = parseType(text);
        while (typeof type === 'object') type = type.list;
        return type;
    });
}

function installKinds(signature) {
    // Plain assignments, as for ListNode: the candidate's own Node or Iterator still wins.
    for (const kind of kindsOf(signature)) {
        if (NODES[kind]) globalThis.Node = NODES[kind];
        Object.assign(globalThis, KIND_GLOBALS[kind]);
    }
}

class CaseFailure extends Error {
    constructor(message, kind, partial) {
        super(message);
        this.kind = kind || 'exception';
        this.partial = partial;
    }
}

// An unpaired UTF-16 surrogate isn't text: JSON.stringify writes it as a \udXXX escape that JSON
// readers reject. toWellFormed (Node 20+) makes it U+FFFD; the runner does the same for older Nodes.
const wellFormed = typeof String.prototype.toWellFormed === 'function' ? (s) => s.toWellFormed() : (s) => s;

// ------------------------------------------------------------------ output capture

const capture = {
    limit: 8192,
    parts: [],
    size: 0,
    truncated: false,
    reset() { this.parts = []; this.size = 0; this.truncated = false; },
    write(text) {
        text = String(text);
        const room = this.limit - this.size;
        if (room > 0) {
            let piece = text.slice(0, room);
            // The cap counts UTF-16 units; don't keep half of a surrogate pair.
            if (piece.length < text.length && /[\uD800-\uDBFF]$/.test(piece)) piece = piece.slice(0, -1);
            this.parts.push(piece);
            this.size += piece.length;
        }
        if (text.length > Math.max(room, 0)) this.truncated = true;
    },
    text() { return wellFormed(this.parts.join('')); },
};

function installCapture() {
    const log = (...args) => capture.write(util.format(...args) + '\n');
    for (const name of ['log', 'info', 'warn', 'error', 'debug', 'trace']) console[name] = log;
    console.dir = (value) => capture.write(util.inspect(value) + '\n');
    console.table = log;
    const write = (chunk, encoding, callback) => {
        capture.write(typeof chunk === 'string' ? chunk : Buffer.from(chunk).toString('utf8'));
        if (typeof encoding === 'function') encoding();
        else if (typeof callback === 'function') callback();
        return true;
    };
    process.stdout.write = write;
    process.stderr.write = write;
}

// ------------------------------------------------------------------ types and values

function parseType(text) {
    text = text.trim();
    if (text.startsWith('list<') && text.endsWith('>')) return { list: parseType(text.slice(5, -1)) };
    return text;
}

/**
 * What the harness built for one test: each argument's nodes by position (a tree's level-order
 * index, nulls counted; a list's index; a record's index), so a test value can name one
 * ("root[3]") and so can the answer; every node it built, when the answer must be new nodes;
 * and the first call past a provided API's limit, which fails the test even if the solution
 * catches the error.
 */
class TestValues {
    constructor(trackNodes) {
        this.positions = new Map();
        this.made = trackNodes ? new Set() : null;
        this.misused = null;
    }

    misuse(message) {
        const error = new Error(message);
        if (this.misused === null) this.misused = error;
        return error;
    }

    /** The node a test value such as "root[3]" names, in an argument built earlier. */
    node(ref) {
        const match = /^(\w+)\[(\d+)\]$/.exec(ref);
        const nodes = match ? this.positions.get(match[1]) : undefined;
        const node = nodes ? nodes[Number(match[2])] : undefined;
        if (!present(node)) throw new CaseFailure(`test data: ${ref} is not a node`, 'internal');
        return node;
    }

    /** A returned node as "name[i]": the first argument, in parameter order, that holds it. */
    nameOf(node, params) {
        if (!present(node)) return null;
        for (const param of params) {
            const i = (this.positions.get(param.name) || []).indexOf(node);
            if (i >= 0) return `${param.name}[${i}]`;
        }
        return "a node that isn't in the input";
    }
}

// Structures of nodes with positions: a test value may name one of their nodes, and null is [].
const NODE_TYPES = new Set(['ListNode', 'TreeNode', 'graph', 'narytree', 'randomlist', 'nexttree', 'multilevel', 'dlist', 'treelist']);

/**
 * A linked list; `{"values": [...], "tailTo": "name[i]"}` is one whose last node links to a
 * node of an argument built earlier, or of this one (a cycle).
 */
function buildList(values, nodes = [], test) {
    let tailTo = null;
    if (values !== null && typeof values === 'object' && !Array.isArray(values)) {
        tailTo = values.tailTo;
        values = values.values;
        if (!Array.isArray(values) || values.length === 0) throw new CaseFailure('test data: a list with tailTo needs values', 'internal');
    }
    const dummy = new ListNode(0);
    let tail = dummy;
    for (const value of values || []) {
        tail.next = new ListNode(value);
        tail = tail.next;
        nodes.push(tail);
    }
    if (present(tailTo)) tail.next = test.node(tailTo);
    return dummy.next;
}

/** A tree from level order with nulls; `nodes` gets each index's node, or null. */
function buildTree(values, nodes = [], make = (v) => new TreeNode(v)) {
    if (!values || values.length === 0 || values[0] === null) return null;
    const root = make(values[0]);
    nodes.push(root);
    const queue = [root];
    let front = 0;
    let i = 1;
    while (front < queue.length && i < values.length) {
        const node = queue[front++];
        if (i < values.length && values[i] !== null) {
            node.left = make(values[i]);
            queue.push(node.left);
        }
        if (i < values.length) nodes.push(node.left);
        i++;
        if (i < values.length && values[i] !== null) {
            node.right = make(values[i]);
            queue.push(node.right);
        }
        if (i < values.length) nodes.push(node.right);
        i++;
    }
    return root;
}

/**
 * Nodes from records `[val, ...]`, position 0 first; `link(node, record, at, i)` sets the
 * pointers, `at(j)` being the node at position j (null for null).
 */
function buildRecords(records, nodes, Node, link) {
    for (const record of records || []) nodes.push(new Node(record[0]));
    const at = (j) => {
        if (!present(j)) return null;
        if (!(Number.isInteger(j) && j >= 0 && j < nodes.length)) throw new CaseFailure(`test data: there is no node at position ${j}`, 'internal');
        return nodes[j];
    };
    (records || []).forEach((record, i) => link(nodes[i], record, at, i));
    return nodes.length > 0 ? nodes[0] : null;
}

/** For each type that isn't plain JSON: (test value, nodes built, test, parameter) => value. */
const BUILDERS = new Map([
    ['ListNode', (value, nodes, test) => buildList(value, nodes, test)],
    ['TreeNode', (value, nodes) => buildTree(value, nodes)],
    ['nexttree', (value, nodes) => buildTree(value, nodes, (v) => new NODES.nexttree(v))],
    ['graph', (value, nodes) => buildRecords(value, nodes, NODES.graph, (node, [, links], at) => {
        node.neighbors = links.map(at);
    })],
    ['narytree', (value, nodes) => buildRecords(value, nodes, NODES.narytree, (node, [, links], at) => {
        node.children = links.map(at);
    })],
    ['randomlist', (value, nodes) => buildRecords(value, nodes, NODES.randomlist, (node, [, random], at, i) => {
        node.next = i + 1 < nodes.length ? nodes[i + 1] : null;
        node.random = at(random);
    })],
    ['multilevel', (value, nodes) => {
        const head = buildRecords(value, nodes, NODES.multilevel, (node, [, next, child], at) => {
            node.next = at(next);
            node.child = at(child);
        });
        // A node's prev is the node whose next it is; heads have none.
        for (const node of nodes) if (node.next !== null) node.next.prev = node;
        return head;
    }],
    ['dlist', (value, nodes) => {
        for (const v of value || []) nodes.push(new NODES.dlist(v));
        nodes.forEach((node, i) => {
            if (i + 1 < nodes.length) {
                node.next = nodes[i + 1];
                nodes[i + 1].prev = node;
            }
        });
        return nodes.length > 0 ? nodes[0] : null;
    }],
    ['treelist', (value, nodes) => buildTree(value, nodes, (v) => new NODES.treelist(v))],
    ['quadtree', (value, nodes) => {
        const build = (v) => {
            if (v === null) return null;
            if (Array.isArray(v) && v.length !== 4) throw new CaseFailure('test data: an internal quad tree node needs 4 children', 'internal');
            const node = Array.isArray(v) ? new NODES.quadtree(true, false, ...v.map(build)) : new NODES.quadtree(Boolean(v), true);
            nodes.push(node);
            return node;
        };
        return build(value);
    }],
    ['nested', (value, nodes) => {
        const build = (v) => {
            if (v === null) return null;
            const item = Array.isArray(v) ? new NestedInteger() : new NestedInteger(v);
            if (Array.isArray(v)) for (const x of v) item.add(build(x));
            nodes.push(item);
            return item;
        };
        return build(value);
    }],
    ['employee', (value) => (value === null ? null : new Employee(value[0], value[1], value[2].slice()))],
    ['mountain', (value, nodes, test, param) => new MountainArray(value, callLimit(param), test)],
    ['master', (value) => new Master(value.secret, value.guesses)],
    ['formula', (value) => new CustomFunction(value)],
    ['iterator', (value) => new Iterator(value)],
    ['badversion', (bad, nodes, test, param) => provide('isBadVersion', callLimit(param), test, (version) => version >= bad)],
    ['guessgame', (pick, nodes, test, param) => provide('guess', callLimit(param), test, (num) => (num > pick ? -1 : num < pick ? 1 : 0))],
    ['rand7', (seed, nodes, test, param) => provide('rand7', callLimit(param), test, sevens(seed))],
    ['read4', (text, nodes, test, param) => {
        let at = 0;
        return provide('read4', callLimit(param), test, (buf4) => {
            const chunk = text.slice(at, at + 4);
            at += chunk.length;
            for (let i = 0; i < chunk.length; i++) buf4[i] = chunk[i];
            return chunk.length;
        });
    }],
    ['readbuf', (capacity) => new Array(capacity).fill('\0')],
    ['matrix', (value, nodes, test, param) => new BinaryMatrix(value, callLimit(param), test)],
    ['pages', (value, nodes, test, param) => new HtmlParser(value, callLimit(param), test)],
    ['reader', (value, nodes, test, param) => new ArrayReader(value, callLimit(param), test)],
    ['sea', (value, nodes, test, param) => new Sea(value, callLimit(param), test)],
    ['gridmaster', (value, nodes, test, param) => new GridMaster(value.grid, value.start, value.target, callLimit(param), test)],
    ['robot', (value, nodes, test, param) => new Robot(value.grid, value.row, value.col, callLimit(param), test)],
]);

const callLimit = (param) => (param.maxCalls === undefined ? Infinity : param.maxCalls);

/**
 * A test value as the solution sees it. `param` is given for a whole argument (not for a list's
 * elements): its nodes then get positions in `test`.
 */
function decode(value, type, test, param) {
    if (typeof type === 'object') return value === null ? null : value.map((v) => decode(v, type.list, test));
    const build = BUILDERS.get(type);
    if (build === undefined) return value;
    if (NODE_TYPES.has(type) && typeof value === 'string') return test.node(value);
    const nodes = [];
    // Registered before building, so a list's tailTo can name its own nodes.
    if (param !== undefined && NODE_TYPES.has(type)) test.positions.set(param.name, nodes);
    const built = build(value, nodes, test, param || {});
    if (test.made !== null) for (const node of nodes) if (present(node)) test.made.add(node);
    return built;
}

/**
 * Builds the arguments of one call over all its parameters: those that aren't passed first (one
 * may set a provided function), then the passed ones, each in order.
 */
function buildArguments(params, raw, test) {
    const values = new Array(raw.length);
    for (const passed of [false, true]) {
        raw.forEach((value, i) => {
            if (isPassed(params[i]) === passed) values[i] = decode(value, parseType(params[i].type), test, params[i]);
        });
    }
    return values;
}

// A provided function's parameter is never passed, whatever the signature says.
const PROVIDED_TYPES = new Set(['badversion', 'guessgame', 'rand7', 'read4']);
const isPassed = (param) => param.passed !== false && !PROVIDED_TYPES.has(param.type);
const passedOnly = (values, params) => values.filter((_, i) => isPassed(params[i]));

/** Fails the answer when `made` (the nodes built for the test) holds `node`. */
function fresh(node, made) {
    if (made !== null && made.has(node)) throw new Error('returned a node of the input; the answer must be new nodes');
}

function listToJson(node, made = null) {
    const out = [];
    while (node !== null && node !== undefined) {
        if (out.length >= MAX_NODES) throw new Error('the returned linked list has more than 1,000,000 nodes (is there a cycle?)');
        fresh(node, made);
        out.push(plain(node.val));
        node = node.next;
    }
    return out;
}

function treeToJson(root, made = null) {
    if (root === null || root === undefined) return [];
    const out = [];
    const queue = [root];
    let front = 0;
    while (front < queue.length) {
        const node = queue[front++];
        if (node === null || node === undefined) {
            out.push(null);
            continue;
        }
        if (queue.length > 2 * MAX_NODES) throw new Error('the returned tree has more than 1,000,000 nodes (is there a cycle?)');
        fresh(node, made);
        out.push(plain(node.val));
        queue.push(node.left === undefined ? null : node.left, node.right === undefined ? null : node.right);
    }
    while (out.length > 0 && out[out.length - 1] === null) out.pop();
    return out;
}

/**
 * A graph or N-ary tree as records `[val, [numbers of the nodes in field]]`, numbered depth-first
 * from `root` in the list's order; a node met again keeps its first number.
 */
function linksToJson(root, field, noun, made) {
    const number = new Map();
    const order = [];
    const stack = [root];
    while (stack.length > 0) {
        const node = stack.pop();
        if (number.has(node)) continue;
        if (order.length >= MAX_NODES) throw new Error(`the returned ${noun} has more than 1,000,000 nodes`);
        fresh(node, made);
        number.set(node, order.length);
        order.push(node);
        const links = Array.from(node[field] || []);
        for (let i = links.length - 1; i >= 0; i--) if (present(links[i])) stack.push(links[i]);
    }
    return order.map((node) => [plain(node.val), Array.from(node[field] || [], (n) => (present(n) ? number.get(n) : null))]);
}

/** A list with random pointers as `[val, position of random or null]` records. */
function randomListToJson(head, made) {
    const position = new Map();
    const order = [];
    for (let node = head; present(node); node = node.next) {
        if (order.length >= MAX_NODES) throw new Error('the returned linked list has more than 1,000,000 nodes (is there a cycle?)');
        fresh(node, made);
        position.set(node, order.length);
        order.push(node);
    }
    return order.map((node, i) => {
        if (!present(node.random)) return [plain(node.val), null];
        if (!position.has(node.random)) throw new Error(`the random pointer of node ${i} points outside the returned list`);
        return [plain(node.val), position.get(node.random)];
    });
}

/** A tree with next pointers as one list per depth, read by following next from the depth's leftmost node. */
function nextTreeToJson(root, made) {
    const leftmost = [];
    let count = 0;
    for (let level = [root]; level.length > 0;) {
        leftmost.push(level[0]);
        count += level.length;
        if (count > MAX_NODES) throw new Error('the returned tree has more than 1,000,000 nodes (is there a cycle?)');
        const below = [];
        for (const node of level) {
            fresh(node, made);
            if (present(node.left)) below.push(node.left);
            if (present(node.right)) below.push(node.right);
        }
        level = below;
    }
    let steps = 0;
    return leftmost.map((first) => {
        const values = [];
        for (let node = first; present(node); node = node.next) {
            if (++steps > count) throw new Error('next pointers loop');
            values.push(plain(node.val));
        }
        return values;
    });
}

/**
 * A multilevel list as `[val, next, child]` records of positions, numbered depth-first from the
 * head (next before child); then every prev must point back.
 */
function multilevelToJson(head, made) {
    const position = new Map();
    const order = [];
    const stack = [head];
    while (stack.length > 0) {
        const node = stack.pop();
        if (!present(node) || position.has(node)) continue;
        if (order.length >= MAX_NODES) throw new Error('the returned list has more than 1,000,000 nodes');
        fresh(node, made);
        position.set(node, order.length);
        order.push(node);
        stack.push(node.child, node.next);
    }
    const at = (node) => (present(node) ? position.get(node) : null);
    const records = order.map((node) => [plain(node.val), at(node.next), at(node.child)]);
    if (present(head.prev)) throw new Error("the head's prev isn't null");
    order.forEach((node, i) => {
        if (present(node.next) && node.next.prev !== node) throw new Error(`prev of the node after position ${i} doesn't point back to it`);
    });
    return records;
}

/** The values along `forward`; every node's `back` must point to the one before it, which also rules out a loop. */
function chainToJson(head, back, forward, made) {
    const values = [];
    if (!present(head)) return values;
    if (present(head[back])) throw new Error(`the head's ${back} isn't null`);
    for (let node = head; present(node); node = node[forward]) {
        if (values.length >= MAX_NODES) throw new Error('the returned list has more than 1,000,000 nodes');
        fresh(node, made);
        values.push(plain(node.val));
        const after = node[forward];
        if (present(after) && after[back] !== node) throw new Error(`${back} of the node after position ${values.length - 1} doesn't point back to it`);
    }
    return values;
}

/** A quad tree: a leaf is 1 or 0 (its val), an internal node [topLeft, topRight, bottomLeft, bottomRight]. */
function quadTreeToJson(node, made) {
    if (!present(node)) return null;
    fresh(node, made);
    if (node.isLeaf) return node.val ? 1 : 0;
    const children = [node.topLeft, node.topRight, node.bottomLeft, node.bottomRight];
    if (!children.every(present)) throw new Error('an internal node is missing a child');
    return children.map((child) => quadTreeToJson(child, made));
}

function nestedToJson(item, made) {
    fresh(item, made);
    if (item.isInteger()) return plain(item.getInteger());
    return Array.from(item.getList(), (x) => nestedToJson(x, made));
}

/** For each kind returned as an object: (value, nodes built for the test or null) => JSON. */
const WRITERS = new Map([
    ['graph', (value, made) => linksToJson(value, 'neighbors', 'graph', made)],
    ['narytree', (value, made) => linksToJson(value, 'children', 'tree', made)],
    ['randomlist', randomListToJson],
    ['nexttree', nextTreeToJson],
    ['multilevel', multilevelToJson],
    ['dlist', (head, made) => chainToJson(head, 'prev', 'next', made)],
    ['treelist', (head, made) => chainToJson(head, 'left', 'right', made)],
    ['quadtree', quadTreeToJson],
    ['nested', nestedToJson],
    ['employee', (e) => [plain(e.id), plain(e.importance), plain(e.subordinates)]],
    ['master', (value) => (value instanceof Master ? Master.found(value) : plain(value))],
    ['robot', (value) => (value instanceof Robot ? Robot.done(value) : plain(value))],
]);

function plain(value) {
    if (value === undefined || value === null) return null;
    if (typeof value === 'number') {
        if (Number.isFinite(value)) return value;
        return Number.isNaN(value) ? 'NaN' : (value > 0 ? 'Infinity' : '-Infinity');
    }
    if (typeof value === 'bigint') {
        // Past Double's range Number() is Infinity; say what it was instead.
        const number = Number(value);
        return Number.isFinite(number) ? number : `<an integer with ${(value < 0n ? -value : value).toString().length} digits>`;
    }
    if (typeof value === 'string') return wellFormed(value);
    if (typeof value === 'boolean') return value;
    if (value instanceof ListNode) return listToJson(value);
    if (value instanceof TreeNode) return treeToJson(value);
    if (Array.isArray(value) || ArrayBuffer.isView(value) || value instanceof Set) return Array.from(value, plain);
    if (value instanceof Map) return Object.fromEntries(Array.from(value, ([k, v]) => [String(k), plain(v)]));
    if (typeof value === 'object') {
        const out = {};
        for (const key of Object.keys(value)) out[key] = plain(value[key]);
        return out;
    }
    throw new Error(`returned a ${typeof value}, which can't be compared with the expected answer`);
}

/** A returned value as JSON. With `made` (the nodes built for the test), no node may be one of them. */
function encode(value, type, made = null) {
    if (type === 'void') return null;
    if (value === undefined || value === null) return NODE_TYPES.has(type) ? [] : null;
    if (typeof type === 'object' && typeof value !== 'string' && value[Symbol.iterator]) {
        return Array.from(value, (v) => encode(v, type.list, made));
    }
    if (type === 'ListNode' && typeof value === 'object' && 'next' in value) return listToJson(value, made);
    if (type === 'TreeNode' && typeof value === 'object' && 'left' in value) return treeToJson(value, made);
    const write = WRITERS.get(type);
    if (write !== undefined && typeof value === 'object') return write(value, made);
    return plain(value);
}

// ------------------------------------------------------------------ errors

// The stack's file as a path in the project, or null. The entry runs under its plain name;
// a module the project requires has an absolute one.
function projectPath(file) {
    // Project paths use '/', and Windows' use '\\'.
    const relative = (nodePath.isAbsolute(file) ? nodePath.relative(__dirname, file) : file).split(nodePath.sep).join('/');
    return PROJECT_FILES.has(relative) ? relative : null;
}

// The deepest place in any project file, as { file, line }. Stacks list the deepest call first.
function sourceLocation(error) {
    const stack = error && typeof error.stack === 'string' ? error.stack : '';
    for (const match of stack.matchAll(/([^\s()]+\.js):(\d+)/g)) {
        const file = projectPath(match[1]);
        if (file !== null) return { file, line: Number(match[2]) };
    }
    return null;
}

function describe(error) {
    if (!(error instanceof Error) && !(error && typeof error === 'object' && 'message' in error)) {
        let shown;
        try { shown = JSON.stringify(error); } catch (_) { shown = String(error); }
        return `Uncaught ${shown === undefined ? String(error) : shown}`;
    }
    const name = error.name || 'Error';
    let message = error.message ? `${name}: ${error.message}` : name;
    const location = sourceLocation(error);
    if (location !== null) message += location.file === SOURCE_FILE ? ` (line ${location.line})` : ` (${location.file} line ${location.line})`;
    return message;
}

function failure(error, partial) {
    const isMemory = error instanceof RangeError && /allocation failed|Invalid array length|Array buffer allocation/i.test(error.message);
    return new CaseFailure(describe(error), isMemory ? 'memory' : 'exception', partial);
}

function formatSyntaxError(error) {
    // V8 puts "file:line\n<code>\n<caret>\n\n" in front of the stack of a SyntaxError.
    const stack = String(error.stack || '');
    const location = stack.match(/^([^\n]+?\.js):(\d+)\n([^\n]*)\n([^\n]*)/);
    const file = location ? projectPath(location[1]) : null;
    if (file === null) return `${error.name}: ${error.message}`;
    const place = file === SOURCE_FILE ? 'Line' : `${file} line`;
    return `${place} ${location[2]}: ${error.name}: ${error.message}\n    ${location[3].trim()}\n    ${location[4].slice(location[3].length - location[3].trimStart().length)}`;
}

// A file the entry requires that doesn't parse: the require line says nothing about what is wrong.
function isSyntaxErrorInAnotherFile(error) {
    if (!(error instanceof SyntaxError)) return false;
    const location = String(error.stack || '').match(/^([^\n]+?\.js):\d+\n/);
    const file = location ? projectPath(location[1]) : null;
    return file !== null && file !== SOURCE_FILE;
}

// ------------------------------------------------------------------ running

function lookup(name) {
    // Top-level `let`/`const`/`class` live in the script scope, not on globalThis, so
    // resolve the name by evaluating it in the same context. What the harness itself
    // provides doesn't count: a design problem whose class is called PriorityQueue must
    // be the candidate's.
    const provided = [ListNode, TreeNode, PriorityQueue, MinPriorityQueue, MaxPriorityQueue, ...Object.values(NODES),
        ...Object.values(KIND_GLOBALS).flatMap(Object.values)];
    const found = vm.runInThisContext(`typeof ${name} === 'undefined' ? undefined : ${name}`);
    return provided.includes(found) ? undefined : found;
}

function callFunction(fn, signature, rawArgs) {
    const params = signature.params;
    if (rawArgs.length !== params.length) {
        throw new CaseFailure(`test has ${rawArgs.length} arguments but the signature has ${params.length}`, 'internal');
    }
    const test = new TestValues(signature.returnsCopy === true);
    const values = buildArguments(params, rawArgs, test);
    const args = passedOnly(values, params);
    const started = process.hrtime.bigint();
    let result;
    try {
        result = fn(...args);
    } catch (error) {
        throw failure(test.misused || error);
    }
    const elapsed = Number(process.hrtime.bigint() - started) / 1e6;
    if (test.misused !== null) throw failure(test.misused);
    const inPlace = signature.inPlaceArgument;
    try {
        let actual;
        if (inPlace !== undefined && inPlace !== null) actual = encode(values[inPlace], parseType(params[inPlace].type));
        else if (signature.returnsNode) actual = test.nameOf(result, params);
        else actual = encode(result, parseType(signature.returns), test.made);
        return [actual, elapsed];
    } catch (error) {
        throw new CaseFailure(describe(error));
    }
}

/** A test input `{"from": k}`: the output of call k as the harness wrote it, which `used` records. */
function pipedInput(value, step, outputs, used) {
    if (value === null || typeof value !== 'object' || Array.isArray(value)) return value;
    const keys = Object.keys(value);
    if (keys.length !== 1 || keys[0] !== 'from') return value;
    const k = value.from;
    if (!(Number.isInteger(k) && k >= 0 && k < step)) throw new CaseFailure(`test data: {"from": ${k}} at operation ${step} isn't an earlier call`, 'internal', outputs);
    used.add(k);
    return JSON.parse(JSON.stringify(outputs[k]));
}

function callDesign(cls, signature, rawArgs, methodNames) {
    const [ops, opArgs] = rawArgs;
    const methods = new Map(signature.methods.map((m) => [m.name, m]));
    const test = new TestValues(false);
    const outputs = [];
    // Outputs that later calls take as input differ between correct solutions (a codec's
    // encoding), so they're reported as null, also when the test fails.
    const piped = new Set();
    let elapsed = 0;
    let instance = null;
    try {
        for (let step = 0; step < ops.length; step++) {
            const op = ops[step];
            try {
                const values = (opArgs[step] || []).map((a) => pipedInput(a, step, outputs, piped));
                if (step === 0 || op === signature.className) {
                    // A call named after the class makes a new instance; later calls go to it.
                    const args = passedOnly(buildArguments(signature.constructor, values, test), signature.constructor);
                    const started = process.hrtime.bigint();
                    instance = new cls(...args);
                    elapsed += Number(process.hrtime.bigint() - started) / 1e6;
                    if (test.misused !== null) throw test.misused;
                    outputs.push(null);
                    continue;
                }
                const spec = methods.get(op);
                if (!spec) throw new CaseFailure(`unknown operation '${op}' in the test`, 'internal', outputs);
                const built = buildArguments(spec.params, values, test);
                const args = passedOnly(built, spec.params);
                const buffer = built.find((_, i) => spec.params[i].type === 'readbuf');
                const started = process.hrtime.bigint();
                const result = instance[methodNames[op]](...args);
                elapsed += Number(process.hrtime.bigint() - started) / 1e6;
                if (test.misused !== null) throw test.misused;
                outputs.push(buffer === undefined ? encode(result, parseType(spec.returns)) : readText(buffer, result));
            } catch (error) {
                if (error instanceof CaseFailure) throw error;
                const failed = failure(test.misused || error, outputs);
                failed.message += ` [operation ${step}: ${op}]`;
                throw failed;
            }
        }
    } finally {
        for (const k of piped) outputs[k] = null;
    }
    return [outputs, elapsed];
}

function main() {
    const [specPath, resultsPath, startText] = process.argv.slice(2);
    const spec = JSON.parse(fs.readFileSync(specPath, 'utf8'));
    const resultsFd = fs.openSync(resultsPath, 'a');
    const emit = (record) => fs.writeSync(resultsFd, JSON.stringify(record) + '\n');
    const start = Number(startText);
    for (const file of spec.files || []) PROJECT_FILES.add(file);
    capture.limit = spec.outputLimit || 8192;
    installCapture();

    // Plain assignments make configurable properties, so the candidate's own top-level
    // `class MinPriorityQueue` or `function ListNode` still shadows them.
    globalThis.ListNode = ListNode;
    globalThis.TreeNode = TreeNode;
    globalThis.PriorityQueue = PriorityQueue;
    globalThis.MinPriorityQueue = MinPriorityQueue;
    globalThis.MaxPriorityQueue = MaxPriorityQueue;
    const priorityQueues = { PriorityQueue, MinPriorityQueue, MaxPriorityQueue };
    globalThis.require = (id) => (id === PRIORITY_QUEUE_MODULE ? priorityQueues : require(id));
    installKinds(spec.signature);
    // The entry is a script, so these don't exist there; a habit of writing them shouldn't fail the run.
    if (spec.files) {
        globalThis.module = { exports: {} };
        globalThis.exports = globalThis.module.exports;
    }

    let script;
    try {
        script = new vm.Script(fs.readFileSync(SOURCE_FILE, 'utf8'), { filename: SOURCE_FILE });
    } catch (error) {
        emit({ event: 'fatal', kind: 'compile', message: formatSyntaxError(error) });
        return;
    }
    try {
        script.runInThisContext();
    } catch (error) {
        if (isSyntaxErrorInAnotherFile(error)) emit({ event: 'fatal', kind: 'compile', message: formatSyntaxError(error) });
        else emit({ event: 'fatal', kind: 'load', message: describe(error) });
        return;
    }
    let loadOutput = start === 0 ? capture.text() : '';

    const signature = spec.signature;
    let details;
    let target;
    let runner;
    if (signature.kind === 'function') {
        details = signature.function;
        const name = spec.entry;
        target = lookup(name);
        if (typeof target !== 'function') {
            const params = details.params.map((p) => p.name).join(', ');
            emit({ event: 'fatal', kind: 'compile', message: `No function named ${name} is defined. The tests call ${name}(${params}).` });
            return;
        }
        runner = callFunction;
    } else {
        details = signature.design;
        target = lookup(spec.entry);
        if (typeof target !== 'function') {
            emit({ event: 'fatal', kind: 'compile', message: `No class named ${spec.entry} is defined.` });
            return;
        }
        const missing = Object.values(spec.methodNames).filter((m) => typeof target.prototype[m] !== 'function');
        if (missing.length > 0) {
            emit({ event: 'fatal', kind: 'compile', message: `Class ${details.className} has no method named ${missing.join(', ')}.` });
            return;
        }
        runner = callDesign;
    }

    for (let index = start; index < spec.tests.length; index++) {
        emit({ event: 'start', index });
        capture.reset();
        answers.clear();
        if (loadOutput) {
            capture.write(loadOutput);
            loadOutput = '';
        }
        const record = { event: 'case', index };
        try {
            const [actual, elapsed] = runner(target, details, spec.tests[index], spec.methodNames);
            Object.assign(record, { ok: true, actual, ms: elapsed });
        } catch (error) {
            const failed = error instanceof CaseFailure ? error : new CaseFailure(describe(error), 'internal');
            Object.assign(record, { ok: false, error: failed.message, kind: failed.kind });
            if (failed.partial !== undefined) record.actual = failed.partial.map(plain);
        }
        Object.assign(record, { stdout: capture.text(), truncated: capture.truncated });
        emit(record);
    }
    emit({ event: 'done' });
}

main();
// Pending timers or handles the candidate left behind must not keep the run alive.
process.exit(0);
