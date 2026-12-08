'use strict';
// The stretches of the board the game shows: the top, and the players around one player.

/** The first k entries of order as text, or all of them when there are fewer. */
function first(order, k) {
    if (k <= 0) return [];
    return order.slice(0, k).map((entry) => entry.show());
}

/** The entries from `distance` places above index to `distance` places below it, cut at the ends. */
function around(order, index, distance) {
    if (distance < 0) return [];
    const start = Math.max(0, index - distance);
    return order.slice(start, index + distance + 1).map((entry) => entry.show());
}

/** Page `number` of the board, counting from 1, `size` entries to a page; [] past the end. */
function page(order, number, size) {
    if (number < 1 || size < 1) return [];
    const start = (number - 1) * size;
    return order.slice(start, start + size).map((entry) => entry.show());
}

module.exports = { first, around, page };
