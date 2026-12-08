'use strict';
// Text views of the board for the support console. The game never reads these.
const names = require('./names.js');

/** One line per entry, lined up in columns: place, id, score. */
function table(entries, firstPlace = 1) {
    const lines = [];
    entries.forEach((entry, offset) => {
        const place = String(firstPlace + offset).padStart(7);
        const id = names.shorten(entry.name).padEnd(12);
        lines.push(`${place}. ${id} ${String(entry.score).padStart(11)}`);
    });
    return lines.join('\n');
}

/** A player's latest submissions, newest first, each marked kept or not. */
function history(player, submissions) {
    if (submissions.length === 0) return `${player}: no submissions`;
    const lines = [`${player}:`];
    for (const submission of submissions) lines.push('  ' + submission.describe());
    return lines.join('\n');
}

module.exports = { table, history };
