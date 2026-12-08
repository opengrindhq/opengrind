'use strict';
// The nightly word file: every word and its count, so a restarted service starts where it left off.
//
// One word per line, its count first and a tab between them. Lines that start with # are notes, and
// blank lines are skipped.
//
//     # words 2
//     30<tab>rainbow
//     12<tab>rain

const { Match } = require('./ranking.js');
const words = require('./words.js');

class WordFileError extends Error {
    constructor(line, reason) {
        super(`line ${line}: ${reason}`);
        this.name = 'WordFileError';
        this.line = line;
        this.reason = reason;
    }
}

/** The words and counts in a word file, in file order. Throws WordFileError on a damaged line. */
function read(text) {
    const pairs = [];
    const seen = new Set();
    text.split('\n').forEach((raw, i) => {
        const number = i + 1;
        const line = raw.replace(/\r+$/, '');
        if (line === '' || line.startsWith('#')) return;
        const tab = line.indexOf('\t');
        if (tab < 0) throw new WordFileError(number, 'no tab between the count and the word');
        const countText = line.slice(0, tab);
        if (!/^[0-9]+$/.test(countText) || Number(countText) === 0) {
            throw new WordFileError(number, `bad count '${countText}'`);
        }
        const wordText = line.slice(tab + 1);
        const word = words.clean(wordText);
        if (word === null) throw new WordFileError(number, `bad word '${wordText}'`);
        if (seen.has(word)) throw new WordFileError(number, `'${word}' is listed twice`);
        seen.add(word);
        pairs.push(new Match(word, Number(countText)));
    });
    return pairs;
}

/** A word file holding matches, most searched first. */
function write(matches) {
    const lines = [`# words ${matches.length}`];
    for (const match of matches) lines.push(`${match.count}\t${match.word}`);
    return lines.join('\n') + '\n';
}

module.exports = { WordFileError, read, write };
