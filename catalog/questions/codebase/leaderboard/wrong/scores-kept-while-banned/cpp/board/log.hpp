// Every submission the board receives, numbered in the order it arrived.
//
// Support reads the log when a player disputes a score. The board uses the numbers to tell which of
// two players reached a score first.
#pragma once

#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

struct Submission {
    long long number;
    std::string player;
    int score;
    bool kept = false;

    Submission(long long number, std::string player, int score) : number(number), player(std::move(player)), score(score) {}

    std::string describe() const {
        return "#" + std::to_string(number) + " " + player + " " + std::to_string(score) + (kept ? " (kept)" : " (not kept)");
    }
};

// Numbers submissions from 1 and remembers each player's latest few.
class SubmissionLog {
public:
    explicit SubmissionLog(std::size_t perPlayer = 20, long long numbered = 0) : count_(numbered), perPlayer_(perPlayer) {}

    // Numbers a submission and remembers it. It counts as not kept until markKept says so.
    std::shared_ptr<Submission> record(const std::string& player, int score) {
        count_ += 1;
        auto submission = std::make_shared<Submission>(count_, player, score);
        auto& recent = recent_[player];
        recent.push_back(submission);
        if (recent.size() > perPlayer_) recent.erase(recent.begin());
        return submission;
    }

    void markKept(Submission& submission) {
        if (!submission.kept) {
            submission.kept = true;
            kept_ += 1;
        }
    }

    // The player's latest n submissions, newest first.
    std::vector<std::shared_ptr<Submission>> recent(const std::string& player, std::size_t n = 5) const {
        std::vector<std::shared_ptr<Submission>> found;
        auto it = recent_.find(player);
        if (it == recent_.end()) return found;
        for (auto s = it->second.rbegin(); s != it->second.rend() && found.size() < n; ++s) found.push_back(*s);
        return found;
    }

    long long count() const { return count_; }
    long long kept() const { return kept_; }

private:
    long long count_;  // a restored board carries on from the snapshot's count
    long long kept_ = 0;
    std::size_t perPlayer_;
    std::unordered_map<std::string, std::vector<std::shared_ptr<Submission>>> recent_;  // player -> their latest, oldest first
};
