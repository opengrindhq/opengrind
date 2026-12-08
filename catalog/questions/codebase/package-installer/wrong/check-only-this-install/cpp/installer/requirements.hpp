// What a release requires: a package name and the range of its versions that will do.
#pragma once

#include <stdexcept>
#include <string>
#include <unordered_set>
#include <vector>

#include "ranges.hpp"
#include "text.hpp"

// A requirement that can't be read.
struct BadRequirement : std::invalid_argument {
    using std::invalid_argument::invalid_argument;
};

// Whether the text is a package name: lowercase letters, digits and hyphens, not starting with a hyphen.
inline bool isPackageName(const std::string& name) {
    if (name.empty() || name[0] == '-') return false;
    for (char c : name) {
        if (!((c >= 'a' && c <= 'z') || (c >= '0' && c <= '9') || c == '-')) return false;
    }
    return true;
}

struct Requirement {
    std::string name;  // a package name, such as "log"
    Range wanted;      // the range of its versions that will do

    std::string str() const { return name + " " + wanted.str(); }
};

// One requirement, such as "log ^1.4" or "log" for any version.
inline Requirement parseRequirement(const std::string& raw) {
    std::string text = text::strip(raw);
    std::size_t space = text.find(' ');
    std::string name = space == std::string::npos ? text : text.substr(0, space);
    std::string rest = space == std::string::npos ? "" : text.substr(space + 1);
    if (!isPackageName(name)) throw BadRequirement("not a package name: '" + name + "'");
    return Requirement{name, text::strip(rest).empty() ? anyRange() : parseRange(rest)};
}

// A list of requirements separated by commas, in the order written: "log ^1.4, json >=2.0.0 <3.0.0".
inline std::vector<Requirement> parseRequirements(const std::string& text) {
    std::vector<Requirement> requirements;
    std::unordered_set<std::string> names;
    std::size_t from = 0;
    while (from <= text.size()) {
        std::size_t comma = text.find(',', from);
        std::string part = text.substr(from, comma == std::string::npos ? std::string::npos : comma - from);
        from = comma == std::string::npos ? text.size() + 1 : comma + 1;
        if (text::strip(part).empty()) continue;
        Requirement requirement = parseRequirement(part);
        if (!names.insert(requirement.name).second) throw BadRequirement(requirement.name + " is listed twice");
        requirements.push_back(std::move(requirement));
    }
    return requirements;
}
