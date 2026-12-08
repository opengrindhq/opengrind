// The leaderboard service: players submit scores, and the game asks where they stand.
//
//     Leaderboard board;
//     board.submit("ana", 120);
//     board.submit("ben", 90);
//     board.rank("ben");        // 2
//     board.top(10);            // {"ana 120", "ben 90"}
#pragma once

#include <algorithm>
#include <map>
#include <string>
#include <vector>

#include "entry.hpp"
#include "log.hpp"
#include "names.hpp"
#include "report.hpp"
#include "snapshot.hpp"
#include "standings.hpp"
#include "window.hpp"

class Leaderboard {
public:
    // A board as a backup left it. Throws snapshot::SnapshotError for a damaged backup.
    static Leaderboard restore(const std::string& text) {
        snapshot::Saved saved = snapshot::read(text);
        Leaderboard board;
        board.log_ = SubmissionLog(20, saved.submissions);
        for (Entry& entry : saved.entries) board.standings_.add(entry);
        return board;
    }

    // Takes the score of one finished game. The board keeps each player's best.
    void submit(const std::string& player, int score) {
        if (!names::isValid(player) || !isValidScore(score)) return;
        auto submission = log_.record(player, score);
        Entry* entry = standings_.get(player);
        int best = entry != nullptr ? entry->score : 0;
        if (score <= best) return;
        if (entry == nullptr) {
            standings_.add(Entry(player, score, submission->number));
        } else {
            entry->score = score;
            entry->reached = submission->number;
        }
        log_.markKept(*submission);
    }

    // 1 for the leader, 2 for the next, and so on; 0 for a player who isn't on the board.
    int rank(const std::string& player) {
        return standings_.indexOf(player) + 1;
    }

    std::vector<std::string> top(int k) {
        return window::first(standings_.ordered(), k);
    }

    std::vector<std::string> around(const std::string& player, int distance) {
        int index = standings_.indexOf(player);
        if (index < 0) return {};
        return window::around(standings_.ordered(), index, distance);
    }

    // One page of the full board, for the game's standings screen.
    std::vector<std::string> page(int number, int size = 50) {
        return window::page(standings_.ordered(), number, size);
    }

    // The support console and the nightly backup.

    // The top k as a table.
    std::string describe(int k = 20) {
        return report::table(standings_.ordered().slice(0, static_cast<std::size_t>(std::max(k, 0))));
    }

    // The players near one player as a table, with their real places.
    std::string describePlayer(const std::string& player, int distance = 5) {
        int index = standings_.indexOf(player);
        if (index < 0) return player + " is not on the board";
        int start = std::max(0, index - distance);
        return report::table(standings_.ordered().slice(start, static_cast<std::size_t>(index) + distance + 1), start + 1);
    }

    // Ids on the board that start with prefix, best placed first.
    std::vector<std::string> find(const std::string& prefix, int limit = 10) {
        std::vector<std::string> found;
        Order order = standings_.ordered();
        for (std::size_t start = 0; start < order.size(); start += 256) {
            for (const Entry* entry : order.slice(start, start + 256)) {
                if (static_cast<int>(found.size()) == limit) return found;
                if (entry->name.compare(0, prefix.size(), prefix) == 0) found.push_back(entry->name);
            }
        }
        return found;
    }

    std::string history(const std::string& player, int n = 5) {
        return report::history(player, log_.recent(player, static_cast<std::size_t>(std::max(n, 0))));
    }

    std::string backup() {
        return snapshot::write(standings_.ordered(), log_.count());
    }

    std::map<std::string, long long> stats() const {
        return {{"players", static_cast<long long>(standings_.size())}, {"submissions", log_.count()}, {"kept", log_.kept()}};
    }

private:
    Standings standings_;
    SubmissionLog log_;
};
