// One player's line on the board: their best score, and when they first reached it.
#pragma once

#include <string>

constexpr int MIN_SCORE = -1'000'000'000;
constexpr int MAX_SCORE = 1'000'000'000;

// Scores are integers from MIN_SCORE to MAX_SCORE. Anything else is a client bug and is dropped.
inline bool isValidScore(long long score) {
    return score >= MIN_SCORE && score <= MAX_SCORE;
}

struct Entry {
    std::string name;
    int score;       // the player's best score so far
    long long reached;  // the number of the submission that set it

    Entry(std::string name, int score, long long reached) : name(std::move(name)), score(score), reached(reached) {}

    // How the entry reads in a listing: the id, a space, the score.
    std::string show() const {
        return name + " " + std::to_string(score);
    }
};
