// The registry: every release anyone has published.
#pragma once

#include <memory>
#include <string>
#include <vector>

#include "requirements.hpp"
#include "versions.hpp"

// One published version of a package, and what it requires.
struct Release {
    std::string name;                   // such as "log"
    std::string version;                // as shown, such as "1.4.2"
    std::vector<Requirement> requires;  // in the order listed

    std::string label() const { return name + "@" + version; }
};

using ReleasePtr = std::shared_ptr<const Release>;

class Registry {
public:
    // Adds a release. Publishing a version that is already there replaces what it requires.
    void publish(const std::string& name, const std::string& version, const std::string& requires) {
        auto release = std::make_shared<const Release>(
            Release{name, parseVersion(version).str(), parseRequirements(requires)});
        for (ReleasePtr& old : releases_) {
            if (old->name == name && old->version == release->version) {
                old = release;
                return;
            }
        }
        releases_.push_back(release);
    }

    // Every release of the package, in the order published.
    std::vector<ReleasePtr> releases(const std::string& name) const {
        std::vector<ReleasePtr> found;
        for (const ReleasePtr& release : releases_) {
            if (release->name == name) found.push_back(release);
        }
        return found;
    }

    // The release of the package with the highest version the range accepts, or null.
    ReleasePtr highest(const std::string& name, const Range& wanted) const {
        ReleasePtr best;
        for (const ReleasePtr& release : releases(name)) {
            if (!wanted.accepts(parseVersion(release->version))) continue;
            if (best == nullptr || release->version > best->version) best = release;
        }
        return best;
    }

    std::size_t size() const { return releases_.size(); }

private:
    std::vector<ReleasePtr> releases_;
};
