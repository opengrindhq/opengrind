'use strict';
// The suggestion service: the search box sends each search, and asks for suggestions as people type.
//
//     const box = new Suggester();
//     box.add('rain', 12);
//     box.add('rainbow', 30);
//     box.suggest('rai', 5);    // ['rainbow', 'rain']

const ranking = require('./ranking.js');
const report = require('./report.js');
const wordfile = require('./wordfile.js');
const words = require('./words.js');
const { Match } = ranking;
const { SearchLog } = require('./searchlog.js');
const { PrefixTree } = require('./tree.js');

const MAX_COUNT = 1_000_000;

class Suggester {
    constructor() {
        this._tree = new PrefixTree();
        this._log = new SearchLog();
        this._sorted = []; // every word in alphabetical order
        this._counts = new Map();
    }

    /** A service as last night's word file left it. Throws wordfile.WordFileError for a damaged file. */
    static load(text) {
        const box = new Suggester();
        for (const { word, count } of wordfile.read(text)) box._tree.put(word, count);
        return box;
    }

    /** Counts count more searches for word. A word not seen before starts with count. */
    add(word, count) {
        const clean = words.clean(word);
        if (clean === null || !Number.isInteger(count) || count < 1 || count > MAX_COUNT) {
            this._log.ignored();
            return;
        }
        this._tree.put(clean, this._tree.count(clean) + count);
        this._log.record(clean, count);
        if (!this._counts.has(clean)) this._sorted.splice(this._firstAtLeast(clean), 0, clean);
        this._counts.set(clean, this._tree.count(clean));
    }

    /** How many times word has been searched, or 0. */
    count(word) {
        const clean = words.clean(word);
        return clean === null ? 0 : this._tree.count(clean);
    }

    /** Takes word and its count out of the service. Words that start with it stay. */
    remove(word) {
        const clean = words.clean(word);
        if (clean !== null) {
            this._tree.remove(clean);
            if (this._counts.delete(clean)) this._sorted.splice(this._firstAtLeast(clean), 1);
        }
    }

    /** Up to k words that start with prefix, in the order the box shows them. */
    suggest(prefix, k) {
        const clean = words.cleanPrefix(prefix);
        if (clean === null || !(k > 0)) return [];
        const want = Math.min(k, ranking.MAX_SUGGESTIONS);
        // The best so far, kept as a small max-heap whose top is the worst of them.
        const heap = [];
        const worse = (a, b) => ranking.compare(a, b) > 0;
        const swap = (i, j) => ([heap[i], heap[j]] = [heap[j], heap[i]]);
        const siftDown = () => {
            let i = 0;
            for (;;) {
                let big = i;
                for (const c of [2 * i + 1, 2 * i + 2]) if (c < heap.length && worse(heap[c], heap[big])) big = c;
                if (big === i) return;
                swap(i, big);
                i = big;
            }
        };
        for (let at = this._firstAtLeast(clean); at < this._sorted.length && this._sorted[at].startsWith(clean); at++) {
            const match = new Match(this._sorted[at], this._counts.get(this._sorted[at]));
            if (heap.length < want) {
                heap.push(match);
                for (let i = heap.length - 1; i > 0 && worse(heap[i], heap[(i - 1) >> 1]); i = (i - 1) >> 1) swap(i, (i - 1) >> 1);
            } else if (ranking.compare(match, heap[0]) < 0) {
                heap[0] = match;
                siftDown();
            }
        }
        return heap.sort(ranking.compare).map((match) => match.word);
    }

    /** Where in the alphabetical list word would go: the first entry that is not before it. */
    _firstAtLeast(word) {
        let low = 0;
        let high = this._sorted.length;
        while (low < high) {
            const middle = (low + high) >> 1;
            if (this._sorted[middle] < word) low = middle + 1;
            else high = middle;
        }
        return low;
    }

    // The support console and the nightly job.

    /** The suggestions for prefix as a table, with each word's count. */
    describe(prefix, k = ranking.MAX_SUGGESTIONS) {
        const rows = this.suggest(prefix, k).map((word) => new Match(word, this.count(word)));
        return report.table(`suggestions for '${prefix}'`, rows);
    }

    /** The n most searched words overall, as a table. */
    topWords(n = 20) {
        return report.table('most searched', ranking.ranked(this._tree.words()).slice(0, Math.max(0, n)));
    }

    /** How the counts spread: a few words searched often, most searched rarely. */
    tail() {
        return report.bands(this._tree.words());
    }

    growth() {
        return report.byFirstCharacter(this._tree.words());
    }

    /** What people have searched most in the last few hundred searches, as a table. */
    busiest(n = 10) {
        return report.table('busiest lately', this._log.busiest(n));
    }

    latest(n = 20) {
        return this._log.latest(n).map((search) => `${search.word} +${search.count}`);
    }

    /** Tonight's word file. */
    export() {
        return wordfile.write(ranking.ranked(this._tree.words()));
    }

    stats() {
        return { words: this._tree.size, nodes: this._tree.nodes(), ...this._log.totals() };
    }
}

module.exports = { Suggester };
