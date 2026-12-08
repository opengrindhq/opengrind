// The registry: every release anyone has published, kept by package name.
#pragma once

#include <algorithm>
#include <map>
#include <memory>
#include <string>
#include <unordered_map>
#include <vector>

#include "requirements.hpp"
#include "versions.hpp"

// One published version of a package, and what it requires.
struct Release {
    std::string name;                   // such as "log"
    Version version;
    std::vector<Requirement> requires;  // in the order listed

    std::string label() const { return name + "@" + version.str(); }
};

using ReleasePtr = std::shared_ptr<const Release>;

class Registry {
public:
    // Adds a release. Publishing a version that is already there replaces what it requires.
    void publish(const std::string& name, const std::string& version, const std::string& requires) {
        Version number = parseVersion(version);
        auto release = std::make_shared<const Release>(Release{name, number, parseRequirements(requires)});
        byName_[name].insert_or_assign(number, release);
        newestFirst_.erase(name);
    }

    // Every release of the package, highest version first.
    const std::vector<ReleasePtr>& releases(const std::string& name) {
        auto cached = newestFirst_.find(name);
        if (cached != newestFirst_.end()) return cached->second;
        std::vector<ReleasePtr> order;
        auto found = byName_.find(name);
        if (found != byName_.end()) {
            for (auto& entry : found->second) order.push_back(entry.second);
            std::sort(order.begin(), order.end(), [](const ReleasePtr& a, const ReleasePtr& b) {
                std::string x = a->version.str(), y = b->version.str();
                return x.size() != y.size() ? x.size() > y.size() : x > y;
            });
        }
        return newestFirst_.emplace(name, std::move(order)).first->second;
    }

    // The release of the package with the highest version the range accepts, or null.
    ReleasePtr highest(const std::string& name, const Range& wanted) {
        for (const ReleasePtr& release : releases(name)) {
            if (wanted.accepts(release->version)) return release;
        }
        return nullptr;
    }

    std::size_t size() const {
        std::size_t total = 0;
        for (const auto& entry : byName_) total += entry.second.size();
        return total;
    }

private:
    std::unordered_map<std::string, std::map<Version, ReleasePtr>> byName_;
    std::unordered_map<std::string, std::vector<ReleasePtr>> newestFirst_;  // dropped when the package gets a release
};
