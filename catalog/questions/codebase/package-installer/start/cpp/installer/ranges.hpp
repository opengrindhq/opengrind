// Version ranges, as written after a package's name in a list of requirements.
//
// A range is one or more conditions separated by spaces, and a version must meet all of them:
// ">=1.2.0 <2.0.0" is two conditions. "^" and "~" each stand for a pair of conditions.
#pragma once

#include <stdexcept>
#include <string>
#include <vector>

#include "text.hpp"
#include "versions.hpp"

// Text that isn't a range.
struct BadRange : std::invalid_argument {
    explicit BadRange(const std::string& text) : std::invalid_argument("not a range: '" + text + "'") {}
};

struct Condition {
    std::string op;
    Version bound;
};

class Range {
public:
    Range(std::string text, std::vector<Condition> conditions)
        : text_(std::move(text)), conditions_(std::move(conditions)) {}

    // Whether the version meets every condition.
    bool accepts(const Version& version) const {
        for (const Condition& c : conditions_) {
            if (!meets(version, c.op, c.bound)) return false;
        }
        return true;
    }

    const std::string& str() const { return text_; }  // as written, or "*" when any version will do

private:
    static bool meets(const Version& version, const std::string& op, const Version& bound) {
        if (op == "=") return version == bound;
        if (op == ">=") return version >= bound;
        if (op == ">") return version > bound;
        if (op == "<=") return version <= bound;
        return version < bound;
    }

    std::string text_;
    std::vector<Condition> conditions_;
};

inline Range anyRange() {
    return Range("*", {});
}

namespace ranges_detail {

// The lowest version above `version` whose first `keep` numbers are not all the same as its own.
inline Version firstPast(const Version& version, std::size_t keep) {
    std::vector<long long> numbers = version.numbers();
    numbers.at(keep) += 1;
    for (std::size_t place = keep + 1; place < numbers.size(); place++) numbers[place] = 0;
    return Version(numbers);
}

// The conditions one word of a range stands for.
inline std::vector<Condition> conditionsOf(const std::string& word) {
    static const char* const operators[] = {">=", "<=", ">", "<", "="};  // longest first, so ">=" isn't read as ">"
    if (word == "*") return {};
    if (word[0] == '^') {
        Version low = parseVersion(word.substr(1));
        // The first number that isn't 0 stays the same, looking no further than the second.
        std::size_t keep = low.major() > 0 ? 1 : 2;
        return {{">=", low}, {"<", firstPast(low, keep)}};
    }
    if (word[0] == '~') {
        Version low = parseVersion(word.substr(1));
        return {{">=", low}, {"<", firstPast(low, 2)}};
    }
    for (const char* op : operators) {
        std::string prefix = op;
        if (word.compare(0, prefix.size(), prefix) == 0) return {{prefix, parseVersion(word.substr(prefix.size()))}};
    }
    return {{"=", parseVersion(word)}};
}

}  // namespace ranges_detail

// The Range that text such as "^1.4", ">=2.0.0 <3.0.0", "1.2.0" or "*" stands for. Empty text is any version.
inline Range parseRange(const std::string& raw) {
    std::string text;
    for (const std::string& word : text::words(raw)) text += (text.empty() ? "" : " ") + word;
    if (text.empty() || text == "*") return anyRange();
    std::vector<Condition> conditions;
    try {
        for (const std::string& word : text::words(text)) {
            for (Condition& c : ranges_detail::conditionsOf(word)) conditions.push_back(std::move(c));
        }
    } catch (const BadVersion&) {
        throw BadRange(text);
    }
    return Range(text, std::move(conditions));
}
