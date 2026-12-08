'use strict';
// The leaderboard service: players submit scores, and the game asks where they stand.
//
//     const board = new Leaderboard();
//     board.submit('ana', 120);
//     board.submit('ben', 90);
//     board.rank('ben');        // 2
//     board.top(10);            // ['ana 120', 'ben 90']
const names = require('./names.js');
const report = require('./report.js');
const snapshot = require('./snapshot.js');
const window = require('./window.js');
const { Entry, isValidScore } = require('./entry.js');
const { SubmissionLog } = require('./log.js');
const { Standings } = require('./standings.js');

class Leaderboard {
    constructor() {
        this._standings = new Standings();
        this._log = new SubmissionLog();
        this._banned = new Map(); // player id -> their entry when banned, or null if they had none
    }

    /** A board as a backup left it. Throws snapshot.SnapshotError for a damaged backup. */
    static restore(text) {
        const { entries, submissions } = snapshot.read(text);
        const board = new Leaderboard();
        board._log = new SubmissionLog(20, submissions);
        for (const entry of entries) board._standings.add(entry);
        return board;
    }

    /** Takes the score of one finished game. The board keeps each player's best. */
    submit(player, score) {
        if (!names.isValid(player) || !isValidScore(score)) return;
        const submission = this._log.record(player, score);
        if (this._banned.has(player)) {
            const held = this._banned.get(player);
            if (held === null) this._banned.set(player, new Entry(player, score, submission.number));
            else if (score > held.score) {
                held.score = score;
                held.reached = submission.number;
            }
            return;
        }
        const entry = this._standings.get(player);
        if (entry !== undefined && score <= entry.score) return;
        if (entry === undefined) {
            this._standings.add(new Entry(player, score, submission.number));
        } else {
            this._standings.raiseScore(entry, score, submission.number);
        }
        this._log.markKept(submission);
    }

    /** Takes a player off the board and ignores their scores until unban. Works on ids not seen yet too. */
    ban(player) {
        if (!names.isValid(player) || this._banned.has(player)) return;
        const entry = this._standings.get(player);
        if (entry !== undefined) this._standings.remove(entry);
        this._banned.set(player, entry === undefined ? null : entry);
    }

    /** Puts a banned player back with the score they had, reached when it was first reached. */
    unban(player) {
        if (!this._banned.has(player)) return;
        const entry = this._banned.get(player);
        this._banned.delete(player);
        if (entry !== null) this._standings.add(entry);
    }

    /** 1 for the leader, 2 for the next, and so on; 0 for a player who isn't on the board. */
    rank(player) {
        return this._standings.indexOf(player) + 1;
    }

    top(k) {
        return window.first(this._standings.ordered(), k);
    }

    around(player, distance) {
        const index = this._standings.indexOf(player);
        if (index < 0) return [];
        return window.around(this._standings.ordered(), index, distance);
    }

    /** One page of the full board, for the game's standings screen. */
    page(number, size = 50) {
        return window.page(this._standings.ordered(), number, size);
    }

    // The support console and the nightly backup.

    /** The top k as a table. */
    describe(k = 20) {
        return report.table(this._standings.ordered().slice(0, k));
    }

    /** The players near one player as a table, with their real places. */
    describePlayer(player, distance = 5) {
        const index = this._standings.indexOf(player);
        if (index < 0) return `${player} is not on the board`;
        const start = Math.max(0, index - distance);
        return report.table(this._standings.ordered().slice(start, index + distance + 1), start + 1);
    }

    /** Ids on the board that start with prefix, best placed first. */
    find(prefix, limit = 10) {
        const found = [];
        for (const entry of this._standings.ordered()) {
            if (found.length === limit) break;
            if (entry.name.startsWith(prefix)) found.push(entry.name);
        }
        return found;
    }

    history(player, n = 5) {
        return report.history(player, this._log.recent(player, n));
    }

    backup() {
        return snapshot.write(this._standings.ordered(), this._log.count);
    }

    stats() {
        return { players: this._standings.size, submissions: this._log.count, kept: this._log.kept };
    }
}

module.exports = { Leaderboard };
