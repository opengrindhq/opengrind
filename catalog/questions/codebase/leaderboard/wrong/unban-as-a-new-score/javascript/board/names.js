'use strict';
// Player ids: which names the board takes, and how two of them compare.
//
// The game client sends a player's id with every score. Ids are compared exactly as sent, so "Ana"
// and "ana" are two players. Keeping one player on one id is the game's job, not the board's.

const MAX_LENGTH = 20;
const ID = /^[A-Za-z0-9_-]+$/;

/** True for an id of 1 to 20 letters, digits, underscores or hyphens. */
function isValid(name) {
    return typeof name === 'string' && name.length > 0 && name.length <= MAX_LENGTH && ID.test(name);
}

/** The id cut to fit a column of the support console. */
function shorten(name, width = 12) {
    if (name.length <= width) return name;
    return name.slice(0, width - 1) + '~';
}

module.exports = { isValid, shorten };
