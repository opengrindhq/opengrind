// Discount codes, and what an amount comes to after one.
#pragma once

#include <string>
#include <unordered_map>

class DiscountCodes {
public:
    // Adds a code, or changes the percent of one already added. A blank code or a percent outside 1 to 100 is ignored.
    void add(const std::string& code, int percentOff) {
        if (code.empty() || percentOff < 1 || percentOff > 100) return;
        percent_[code] = percentOff;
    }

    // The code's percent off, or 0 for no code or one we don't know.
    int percentFor(const std::string& code) const {
        auto it = percent_.find(code);
        return it == percent_.end() ? 0 : it->second;
    }

    // An amount in cents after the code's discount. The discount is rounded down to a whole cent.
    int apply(const std::string& code, int amount) const {
        long long off = static_cast<long long>(amount) * percentFor(code) / 100;
        return static_cast<int>(amount - off);
    }

private:
    std::unordered_map<std::string, int> percent_;  // code -> percent off, 1 to 100
};
