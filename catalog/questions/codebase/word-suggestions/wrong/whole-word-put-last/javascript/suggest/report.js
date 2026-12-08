'use strict';
// Text views for the support console. The search box never reads these.

const words = require('./words.js');

const WORD_COLUMN = 30;
const BANDS = [[1, 9], [10, 99], [100, 999], [1000, 9999], [10000, null]];

/** One line per row, numbered from 1, the counts lined up on the right. */
function table(title, rows) {
    if (rows.length === 0) return `${title}: nothing to show`;
    const width = Math.min(WORD_COLUMN, Math.max(...rows.map((row) => row.word.length)));
    const lines = [`${title}:`];
    rows.forEach((row, i) => {
        const shown = words.shorten(row.word, WORD_COLUMN).padEnd(width);
        lines.push(`${String(i + 1).padStart(3)}. ${shown} ${String(row.count).padStart(9)}`);
    });
    return lines.join('\n');
}

/** How many words fall in each band of counts, so support can see how long the tail is. */
function bands(matches) {
    const tally = BANDS.map(() => 0);
    for (const { count } of matches) {
        const i = BANDS.findIndex(([low, high]) => count >= low && (high === null || count <= high));
        if (i >= 0) tally[i] += 1;
    }
    return BANDS.map(([low, high], i) => {
        const label = high === null ? `${low}+` : `${low}-${high}`;
        return `${label.padStart(12)} searches: ${tally[i]} words`;
    }).join('\n');
}

/** Words per first character, most first, for watching where the tree grows. */
function byFirstCharacter(matches) {
    const tally = new Map();
    for (const { word } of matches) tally.set(word[0], (tally.get(word[0]) || 0) + 1);
    const order = [...tally].sort((a, b) => b[1] - a[1] || (a[0] < b[0] ? -1 : 1));
    return order.map(([first, n]) => `'${first}': ${n}`).join('\n');
}

module.exports = { WORD_COLUMN, table, bands, byFirstCharacter };
