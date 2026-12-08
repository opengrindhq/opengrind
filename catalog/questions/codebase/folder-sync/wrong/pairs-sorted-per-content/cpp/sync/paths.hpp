// Paths inside a synced folder, as snapshots write them: relative to the folder's top and split by
// '/', such as "photos/2024/beach.jpg". A file at the top has no '/' in its path, and its folder is
// the top itself, written "".
//
// The backup disk doesn't tell upper case from lower case, so "Photos/Beach.JPG" and
// "photos/beach.jpg" name the same file there. Code that compares paths compares fold(path); what
// the plan prints keeps the spelling the snapshot gave.
#pragma once

#include <optional>
#include <string>

namespace paths {

// The form two paths are compared in.
inline std::string fold(const std::string& path) {
    std::string out = path;
    for (char& c : out) {
        if (c >= 'A' && c <= 'Z') c = static_cast<char>(c - 'A' + 'a');
    }
    return out;
}

// The folder a path is in: "photos/2024/beach.jpg" gives "photos/2024", "notes.txt" gives "".
inline std::string parent(const std::string& path) {
    std::size_t cut = path.rfind('/');
    return cut == std::string::npos ? std::string() : path.substr(0, cut);
}

// The last part of a path: "photos/2024/beach.jpg" gives "beach.jpg".
inline std::string name(const std::string& path) {
    std::size_t cut = path.rfind('/');
    return cut == std::string::npos ? path : path.substr(cut + 1);
}

inline bool isAllowed(char c) {
    return (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '.' || c == '_' || c == '-';
}

// Why a path can't be synced, or nothing when it can.
inline std::optional<std::string> problem(const std::string& path) {
    if (path.empty()) return "empty path";
    if (path[0] == '/') return "path starts at the root of the disk";
    std::size_t from = 0;
    while (true) {
        std::size_t cut = path.find('/', from);
        std::string part = path.substr(from, cut == std::string::npos ? std::string::npos : cut - from);
        if (part.empty() || part == "." || part == "..") return "path has a part '" + part + "'";
        for (char c : part) {
            if (!isAllowed(c)) return "path has a character snapshots don't write";
        }
        if (cut == std::string::npos) return std::nullopt;
        from = cut + 1;
    }
}

}  // namespace paths
