// Player ids: which names the board takes, and how two of them compare.
//
// The game client sends a player's id with every score. Ids are compared exactly as sent, so "Ana"
// and "ana" are two players. Keeping one player on one id is the game's job, not the board's.
#pragma once

#include <string>

namespace names {

constexpr std::size_t MAX_LENGTH = 20;

// True for an id of 1 to 20 letters, digits, underscores or hyphens.
inline bool isValid(const std::string& name) {
    if (name.empty() || name.size() > MAX_LENGTH) return false;
    for (unsigned char c : name) {
        bool letter = (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
        bool digit = c >= '0' && c <= '9';
        if (!letter && !digit && c != '_' && c != '-') return false;
    }
    return true;
}

// The id cut to fit a column of the support console.
inline std::string shorten(const std::string& name, std::size_t width = 12) {
    if (name.size() <= width) return name;
    return name.substr(0, width - 1) + "~";
}

}  // namespace names
