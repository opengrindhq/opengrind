'use strict';
// Saving the board as text and reading it back, for the nightly backup.
//
// The first line names the format and holds how many submissions the log had numbered, so numbering
// carries on after a restore. Then one line per player, best first: id, best score, and the number
// of the submission that set it.
const names = require('./names.js');
const { Entry, isValidScore } = require('./entry.js');

const HEADER = 'leaderboard-v1';

class SnapshotError extends Error {}

function write(entries, submissions) {
    const lines = [`${HEADER} ${submissions}`];
    for (const entry of entries) lines.push(`${entry.name} ${entry.score} ${entry.reached}`);
    return lines.join('\n') + '\n';
}

/** { entries, submissions } from a snapshot. Throws SnapshotError on anything it doesn't recognise. */
function read(text) {
    const lines = text.split(/\r?\n/);
    const head = lines[0].trim().split(/\s+/);
    if (head.length !== 2 || head[0] !== HEADER || !/^[0-9]+$/.test(head[1])) {
        throw new SnapshotError('not a leaderboard snapshot');
    }
    const submissions = Number(head[1]);
    const entries = [];
    const seen = new Set();
    for (let i = 1; i < lines.length; i++) {
        const number = i + 1;
        if (lines[i].trim() === '') continue;
        const parts = lines[i].trim().split(/\s+/);
        if (parts.length !== 3) throw new SnapshotError(`line ${number}: expected an id, a score and a number`);
        const [name, scoreText, reachedText] = parts;
        if (!names.isValid(name) || seen.has(name)) throw new SnapshotError(`line ${number}: bad or repeated id ${name}`);
        if (!/^[+-]?[0-9]+$/.test(scoreText) || !/^[+-]?[0-9]+$/.test(reachedText)) {
            throw new SnapshotError(`line ${number}: the score and number must be integers`);
        }
        const score = Number(scoreText);
        const reached = Number(reachedText);
        if (!isValidScore(score) || !(reached > 0 && reached <= submissions)) {
            throw new SnapshotError(`line ${number}: score or number out of range`);
        }
        seen.add(name);
        entries.push(new Entry(name, score, reached));
    }
    return { entries, submissions };
}

module.exports = { write, read, SnapshotError, HEADER };
