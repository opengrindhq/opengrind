// What a cell holds once it is worked out, and how each value is shown.
// A value is a number or an error. A cell with nothing in it has no value at all.
#pragma once

#include <cmath>
#include <cstdio>
#include <cstdlib>
#include <optional>
#include <string>
#include <vector>

struct Value {
    double number = 0;
    std::string error;  // empty for a number

    static Value of(double number) { return Value{number, ""}; }
    static Value failure(std::string error) { return Value{0, std::move(error)}; }
    bool isError() const { return !error.empty(); }
};

namespace values {

inline const std::string REF = "#REF!";        // a reference to a cell that can't exist, like A0
inline const std::string DIV_ZERO = "#DIV/0!";
inline const std::string CYCLE = "#CYCLE!";    // the cell reads itself, directly or through other cells
inline const std::string BAD = "#ERROR!";      // neither a number nor a formula we can read

inline std::string strip(const std::string& text) {
    auto space = [](char ch) { return ch == ' ' || (ch >= '\t' && ch <= '\r'); };
    std::size_t from = 0, to = text.size();
    while (from < to && space(text[from])) from++;
    while (to > from && space(text[to - 1])) to--;
    return text.substr(from, to - from);
}

inline std::string upper(std::string text) {
    for (char& ch : text) {
        if (ch >= 'a' && ch <= 'z') ch = static_cast<char>(ch - 'a' + 'A');
    }
    return text;
}

// The number written in text, if text is a plain number: an optional sign, digits, an optional point.
inline std::optional<double> parseNumber(const std::string& raw) {
    std::string text = strip(raw);
    std::size_t i = 0;
    if (i < text.size() && (text[i] == '+' || text[i] == '-')) i++;
    std::size_t whole = 0, fraction = 0;
    while (i < text.size() && text[i] >= '0' && text[i] <= '9') { i++; whole++; }
    if (i < text.size() && text[i] == '.') {
        i++;
        while (i < text.size() && text[i] >= '0' && text[i] <= '9') { i++; fraction++; }
    }
    if (i != text.size() || (whole == 0 && fraction == 0)) return std::nullopt;
    return std::strtod(text.c_str(), nullptr);
}

// The error a calculation over these items gives, if any item is an error.
// A loop wins over any other error, so every cell on a loop shows #CYCLE! whatever else it reads.
// Otherwise the leftmost error wins.
inline const Value* firstError(const std::vector<Value>& items) {
    const Value* found = nullptr;
    for (const Value& item : items) {
        if (item.error == CYCLE) return &item;
        if (found == nullptr && item.isError()) found = &item;
    }
    return found;
}

// The text a cell shows: "" when empty, whole numbers without a point, others to at most six places.
inline std::string show(const Value* value) {
    if (value == nullptr) return "";
    if (value->isError()) return value->error;
    if (!std::isfinite(value->number)) return BAD;
    int size = std::snprintf(nullptr, 0, "%.6f", value->number);
    std::string text(static_cast<std::size_t>(size) + 1, '\0');
    std::snprintf(&text[0], text.size(), "%.6f", value->number);
    text.resize(static_cast<std::size_t>(size));
    while (!text.empty() && text.back() == '0') text.pop_back();
    if (!text.empty() && text.back() == '.') text.pop_back();
    return text == "-0" ? "0" : text;
}

}  // namespace values
