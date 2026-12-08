// Working out what one install needs: a release for each package, in an order that installs requirements first.
#pragma once

#include <algorithm>
#include <stdexcept>
#include <string>
#include <unordered_map>
#include <vector>

#include "registry.hpp"
#include "requirements.hpp"

// Why an install can't go ahead. The message is what install returns.
struct InstallError : std::runtime_error {
    using std::runtime_error::runtime_error;
};

// What is installed is defined in installer.hpp; the plan only asks it which release of a package is there.
template <class Installed>
class Plan {
public:
    Plan(Registry& registry, const Installed& installed) : registry_(registry), installed_(installed) {}

    // The releases that `request` adds, each after every release it requires.
    //
    // A package already installed, or already chosen for this install, is never chosen again. Throws InstallError
    // when a package has no release the range accepts, or requires itself through others.
    std::vector<ReleasePtr> run(const Requirement& request) {
        visit(request, nullptr);
        return order_;
    }

private:
    // Chooses a release for one requirement, then for everything it requires, depth first.
    void visit(const Requirement& need, const Release* wantedBy) {
        auto onPath = std::find(path_.begin(), path_.end(), need.name);
        if (onPath != path_.end()) {
            std::string loop;
            for (auto it = onPath; it != path_.end(); ++it) loop += *it + " > ";
            throw InstallError("cycle: " + loop + need.name);
        }
        ReleasePtr have;
        auto picked = chosen_.find(need.name);
        if (picked != chosen_.end()) {
            have = picked->second;
        } else {
            have = installed_.find(need.name);
        }
        if (have != nullptr) {
            return;
        }
        ReleasePtr release = registry_.highest(need.name, need.wanted);
        if (release == nullptr) throw InstallError("missing: " + need.str() + forWhom(wantedBy));
        chosen_[need.name] = release;
        path_.push_back(need.name);
        visitRequirements(release);
        path_.pop_back();
        order_.push_back(release);
    }

    void visitRequirements(const ReleasePtr& release) {
        for (const Requirement& requirement : release->requires) visit(requirement, release.get());
    }

    // Who asked, for an error message: nothing for the package named in the install itself.
    static std::string forWhom(const Release* wantedBy) {
        return wantedBy == nullptr ? "" : " for " + wantedBy->label();
    }

    Registry& registry_;
    const Installed& installed_;
    std::unordered_map<std::string, ReleasePtr> chosen_;  // name -> the release chosen for it in this install
    std::vector<std::string> path_;                       // the names being worked on, outermost first
    std::vector<ReleasePtr> order_;                       // the releases to install, requirements first
};
