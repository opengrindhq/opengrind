'use strict';
// Every submission the board receives, numbered in the order it arrived.
//
// Support reads the log when a player disputes a score. The board uses the numbers to tell which of
// two players reached a score first.

class Submission {
    constructor(number, player, score) {
        this.number = number;
        this.player = player;
        this.score = score;
        this.kept = false;
    }

    describe() {
        const mark = this.kept ? 'kept' : 'not kept';
        return `#${this.number} ${this.player} ${this.score} (${mark})`;
    }
}

/** Numbers submissions from 1 and remembers each player's latest few. */
class SubmissionLog {
    constructor(perPlayer = 20, numbered = 0) {
        this._count = numbered; // a restored board carries on from the snapshot's count
        this._kept = 0;
        this._perPlayer = perPlayer;
        this._recent = new Map(); // player -> their latest submissions, oldest first
    }

    /** Numbers a submission and remembers it. It counts as not kept until markKept says so. */
    record(player, score) {
        this._count += 1;
        const submission = new Submission(this._count, player, score);
        let recent = this._recent.get(player);
        if (recent === undefined) {
            recent = [];
            this._recent.set(player, recent);
        }
        recent.push(submission);
        if (recent.length > this._perPlayer) recent.shift();
        return submission;
    }

    markKept(submission) {
        if (!submission.kept) {
            submission.kept = true;
            this._kept += 1;
        }
    }

    /** The player's latest n submissions, newest first. */
    recent(player, n = 5) {
        const found = (this._recent.get(player) || []).slice().reverse();
        return found.slice(0, n);
    }

    get count() {
        return this._count;
    }

    get kept() {
        return this._kept;
    }
}

module.exports = { Submission, SubmissionLog };
