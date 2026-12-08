'use strict';
// One player's line on the board: their best score, and when they first reached it.

const MIN_SCORE = -1_000_000_000;
const MAX_SCORE = 1_000_000_000;

/** Scores are integers from MIN_SCORE to MAX_SCORE. Anything else is a client bug and is dropped. */
function isValidScore(score) {
    return Number.isInteger(score) && score >= MIN_SCORE && score <= MAX_SCORE;
}

class Entry {
    constructor(name, score, reached) {
        this.name = name;
        this.score = score;     // the player's best score so far
        this.reached = reached; // the number of the submission that set it
    }

    /** How the entry reads in a listing: the id, a space, the score. */
    show() {
        return `${this.name} ${this.score}`;
    }
}

module.exports = { Entry, isValidScore, MIN_SCORE, MAX_SCORE };
