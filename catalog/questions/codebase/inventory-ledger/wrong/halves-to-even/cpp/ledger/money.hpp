// Money in the ledger: unit costs as suppliers write them, and amounts in whole cents.
//
// A unit cost is kept in mills, tenths of a cent, so "2.495" is exactly 2495 and floating point never touches it.
#pragma once

#include <cmath>
#include <stdexcept>
#include <string>

namespace money {

constexpr long long MILLS_PER_DOLLAR = 1000;
constexpr long long MILLS_PER_CENT = 10;

// A unit cost the ledger can't read.
struct CostError : std::runtime_error {
    explicit CostError(const std::string& text) : std::runtime_error("not a cost: " + text) {}
};

inline bool allDigits(const std::string& text) {
    if (text.empty()) return false;
    for (char c : text) {
        if (c < '0' || c > '9') return false;
    }
    return true;
}

// A unit cost in dollars such as "2.495", "0.5" or "12", as whole mills. One to nine digits, then optionally a
// point and one to three more digits. Nothing else, not even a space.
inline long long parseCost(const std::string& text) {
    std::size_t point = text.find('.');
    std::string whole = point == std::string::npos ? text : text.substr(0, point);
    std::string fraction = point == std::string::npos ? "" : text.substr(point + 1);
    if (!allDigits(whole) || whole.size() > 9) throw CostError(text);
    if (point != std::string::npos && (!allDigits(fraction) || fraction.size() > 3)) throw CostError(text);
    long long mills = std::stoll(whole) * MILLS_PER_DOLLAR;
    if (!fraction.empty()) mills += std::stoll((fraction + "00").substr(0, 3));
    return mills;
}

// Mills to the nearest whole cent; half a cent goes up.
inline long long cents(long long mills) {
    return static_cast<long long>(std::nearbyint(mills / static_cast<double>(MILLS_PER_CENT)));
}

// What some units taken from one lot cost, in cents.
inline long long pieceCost(long long units, long long unitMills) {
    return cents(units * unitMills);
}

}  // namespace money
