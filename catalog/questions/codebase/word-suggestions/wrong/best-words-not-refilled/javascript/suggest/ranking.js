'use strict';
// The order the search box shows matching words in.

const MAX_SUGGESTIONS = 10; // the box has room for ten lines

/** A word that matches what was typed, with how many times it has been searched. */
class Match {
    constructor(word, count) {
        this.word = word;
        this.count = count;
    }
}

/** Compares two matches in the box's order: the most searched first, alphabetical among equal counts. */
function compare(a, b) {
    if (a.count !== b.count) return b.count - a.count;
    if (a.word === b.word) return 0;
    return a.word < b.word ? -1 : 1;
}

/** The matches in the box's order. */
function ranked(matches) {
    return [...matches].sort(compare);
}

/** The words of the first k matches in the box's order, at most MAX_SUGGESTIONS of them. */
function best(matches, k) {
    if (k <= 0) return [];
    return ranked(matches).slice(0, Math.min(k, MAX_SUGGESTIONS)).map((match) => match.word);
}

module.exports = { MAX_SUGGESTIONS, Match, compare, ranked, best };
