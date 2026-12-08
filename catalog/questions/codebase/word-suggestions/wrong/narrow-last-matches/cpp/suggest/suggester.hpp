// The suggestion service: the search box sends each search, and asks for suggestions as people type.
//
//     Suggester box;
//     box.add("rain", 12);
//     box.add("rainbow", 30);
//     box.suggest("rai", 5);    // {"rainbow", "rain"}
#pragma once

#include <algorithm>
#include <optional>
#include <string>
#include <utility>
#include <vector>

#include "ranking.hpp"
#include "report.hpp"
#include "searchlog.hpp"
#include "tree.hpp"
#include "wordfile.hpp"
#include "words.hpp"

class Suggester {
public:
    static constexpr int MAX_COUNT = 1000000;

    // A service as last night's word file left it. Throws wordfile::WordFileError for a damaged file.
    static Suggester load(const std::string& text) {
        Suggester box;
        for (const Match& pair : wordfile::read(text)) box.tree_.put(pair.word, pair.count);
        return box;
    }

    // Counts count more searches for word. A word not seen before starts with count.
    void add(const std::string& word, int count) {
        auto clean = words::clean(word);
        if (!clean || count < 1 || count > MAX_COUNT) {
            log_.ignored();
            return;
        }
        tree_.put(*clean, tree_.count(*clean) + count);
        log_.record(*clean, count);
        lastPrefix_.reset();
    }

    // How many times word has been searched, or 0.
    int count(const std::string& word) const {
        auto clean = words::clean(word);
        return clean ? tree_.count(*clean) : 0;
    }

    // Takes word and its count out of the service. Words that start with it stay.
    void remove(const std::string& word) {
        auto clean = words::clean(word);
        if (clean) {
            tree_.remove(*clean);
            lastPrefix_.reset();
        }
    }

    // Up to k words that start with prefix, in the order the box shows them.
    std::vector<std::string> suggest(const std::string& prefix, int k) const {
        auto clean = words::cleanPrefix(prefix);
        if (!clean) return {};
        std::vector<Match> matches;
        if (lastPrefix_ && clean->compare(0, lastPrefix_->size(), *lastPrefix_) == 0) {
            for (const Match& match : lastMatches_) {
                if (match.word.compare(0, clean->size(), *clean) == 0) matches.push_back(match);
            }
        } else {
            matches = tree_.wordsUnder(*clean);
        }
        lastPrefix_ = *clean;
        lastMatches_ = matches;
        return ranking::best(matches, k);
    }

    // The support console and the nightly job.

    // The suggestions for prefix as a table, with each word's count.
    std::string describe(const std::string& prefix, int k = ranking::MAX_SUGGESTIONS) const {
        std::vector<Match> rows;
        for (const std::string& word : suggest(prefix, k)) rows.push_back({word, count(word)});
        return report::table("suggestions for '" + prefix + "'", rows);
    }

    // The n most searched words overall, as a table.
    std::string topWords(int n = 20) const {
        std::vector<Match> ranked = ranking::ranked(tree_.words());
        ranked.resize(std::min<std::size_t>(ranked.size(), std::max(0, n)));
        return report::table("most searched", ranked);
    }

    // How the counts spread: a few words searched often, most searched rarely.
    std::string tail() const { return report::bands(tree_.words()); }

    std::string growth() const { return report::byFirstCharacter(tree_.words()); }

    // What people have searched most in the last few hundred searches, as a table.
    std::string busiest(int n = 10) const { return report::table("busiest lately", log_.busiest(std::max(0, n))); }

    std::vector<std::string> latest(int n = 20) const {
        std::vector<std::string> lines;
        for (const Match& search : log_.latest(std::max(0, n))) lines.push_back(search.word + " +" + std::to_string(search.count));
        return lines;
    }

    // Tonight's word file.
    std::string exportWords() const { return wordfile::write(ranking::ranked(tree_.words())); }

    std::vector<std::pair<std::string, long long>> stats() const {
        std::vector<std::pair<std::string, long long>> stats{{"words", static_cast<long long>(tree_.size())},
                                                             {"nodes", static_cast<long long>(tree_.nodes())}};
        for (const auto& total : log_.totals()) stats.push_back(total);
        return stats;
    }

private:
    PrefixTree tree_;
    SearchLog log_;
    mutable std::optional<std::string> lastPrefix_;  // the last keystroke's prefix and matches
    mutable std::vector<Match> lastMatches_;
};
