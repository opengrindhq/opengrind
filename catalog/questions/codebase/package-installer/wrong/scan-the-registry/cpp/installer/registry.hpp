// The registry: every release anyone has published, kept by package name.
#pragma once

#include <algorithm>
#include <memory>
#include <string>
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
        for (ReleasePtr& old : all_) {
            if (old->name == name && old->version == number) {
                old = release;
                return;
            }
        }
        all_.push_back(release);
    }

    // Every release of the package, highest version first.
    std::vector<ReleasePtr> releases(const std::string& name) const {
        std::vector<ReleasePtr> found;
        for (const ReleasePtr& release : all_) {
            if (release->name == name) found.push_back(release);
        }
        std::sort(found.begin(), found.end(),
                  [](const ReleasePtr& a, const ReleasePtr& b) { return a->version > b->version; });
        return found;
    }

    // The release of the package with the highest version the range accepts, or null.
    ReleasePtr highest(const std::string& name, const Range& wanted) const {
        for (const ReleasePtr& release : releases(name)) {
            if (wanted.accepts(release->version)) return release;
        }
        return nullptr;
    }

    std::size_t size() const { return all_.size(); }

private:
    std::vector<ReleasePtr> all_;
};
