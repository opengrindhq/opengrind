// Version numbers: reading them, ordering them and showing them.
#pragma once

#include <stdexcept>
#include <string>
#include <vector>

#include "text.hpp"

// Text that isn't a version.
struct BadVersion : std::invalid_argument {
    explicit BadVersion(const std::string& text) : std::invalid_argument("not a version: '" + text + "'") {}
};

// A version such as 1.4.2. Versions order by their numbers, the first number first.
class Version {
public:
    explicit Version(std::vector<long long> numbers) : numbers_(std::move(numbers)) {}

    const std::vector<long long>& numbers() const { return numbers_; }
    long long major() const { return numbers_.at(0); }

    bool operator==(const Version& other) const { return numbers_ == other.numbers_; }
    bool operator<(const Version& other) const { return numbers_ < other.numbers_; }
    bool operator>(const Version& other) const { return other < *this; }
    bool operator<=(const Version& other) const { return !(other < *this); }
    bool operator>=(const Version& other) const { return !(*this < other); }

    std::string str() const {
        std::string out;
        for (std::size_t i = 0; i < numbers_.size(); i++) {
            if (i > 0) out += '.';
            out += std::to_string(numbers_[i]);
        }
        return out;
    }

private:
    std::vector<long long> numbers_;
};

// The Version that text such as "1.4.2" or "2.0" stands for. Throws BadVersion for anything else.
inline Version parseVersion(const std::string& text) {
    std::string trimmed = text::strip(text);
    std::vector<std::string> parts;
    std::size_t from = 0;
    while (true) {
        std::size_t dot = trimmed.find('.', from);
        if (dot == std::string::npos) {
            parts.push_back(trimmed.substr(from));
            break;
        }
        parts.push_back(trimmed.substr(from, dot - from));
        from = dot + 1;
    }
    if (parts.size() < 1 || parts.size() > 3) throw BadVersion(text);
    std::vector<long long> numbers;
    for (const std::string& part : parts) {
        bool digits = !part.empty() && part.size() <= 18;
        for (char c : part) digits = digits && c >= '0' && c <= '9';
        if (!digits || (part.size() > 1 && part[0] == '0')) throw BadVersion(text);
        numbers.push_back(std::stoll(part));
    }
    while (numbers.size() < 3) numbers.push_back(0);
    return Version(numbers);
}

// Whether the text reads as a version.
inline bool isVersion(const std::string& text) {
    try {
        parseVersion(text);
    } catch (const BadVersion&) {
        return false;
    }
    return true;
}
