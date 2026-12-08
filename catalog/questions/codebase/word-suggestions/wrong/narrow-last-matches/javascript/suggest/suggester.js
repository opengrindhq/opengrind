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
        this._lastPrefix = null; // the last keystroke's prefix and matches
        this._lastMatches = [];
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
        this._lastPrefix = null;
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
            this._lastPrefix = null;
        }
    }

    /** Up to k words that start with prefix, in the order the box shows them. */
    suggest(prefix, k) {
        const clean = words.cleanPrefix(prefix);
        if (clean === null) return [];
        let matches;
        if (this._lastPrefix !== null && clean.startsWith(this._lastPrefix)) {
            matches = this._lastMatches.filter((match) => match.word.startsWith(clean));
        } else {
            matches = this._tree.wordsUnder(clean);
        }
        this._lastPrefix = clean;
        this._lastMatches = matches;
        return ranking.best(matches, k);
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
