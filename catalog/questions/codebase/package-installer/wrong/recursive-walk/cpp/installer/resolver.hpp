// Working out what one install needs: a release for each package, in an order that installs requirements first.
//
// The walk is depth first, in the order requirements are listed, and calls itself for each requirement.
#pragma once

#include <stdexcept>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>

#include "registry.hpp"
#include "requirements.hpp"

// Why an install can't go ahead. The message is what install returns.
struct InstallError : std::runtime_error {
    using std::runtime_error::runtime_error;
};

// What is installed. Defined in installer.hpp; the resolver only asks it which release of a package is there.
template <class Installed>
class Plan {
public:
    Plan(Registry& registry, const Installed& installed) : registry_(registry), installed_(installed) {}

    // The releases that `request` adds, each after every release it requires.
    //
    // A package already installed, or already chosen for this install, is never chosen again, and every later
    // requirement of it must accept its version. Throws InstallError when a package has no release the range
    // accepts, when a range doesn't accept the version already chosen, or when a package requires itself.
    std::vector<ReleasePtr> run(const Requirement& request) {
        visit(request, nullptr);
        return order_;
    }

private:
    // Chooses a release for one requirement, then for everything it requires, by calling itself.
    void visit(const Requirement& need, const Release* wantedBy) {
        if (onPath_.count(need.name) > 0) {
            std::size_t start = 0;
            while (path_[start] != need.name) start++;
            std::string loop;
            for (std::size_t i = start; i < path_.size(); i++) loop += path_[i] + " > ";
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
            if (!need.wanted.accepts(have->version)) {
                throw InstallError("conflict: " + need.str() + forWhom(wantedBy) + ", have " + have->label());
            }
            return;
        }
        ReleasePtr release = registry_.highest(need.name, need.wanted);
        if (release == nullptr) throw InstallError("missing: " + need.str() + forWhom(wantedBy));
        chosen_[need.name] = release;
        onPath_.insert(need.name);
        path_.push_back(need.name);
        for (const Requirement& requirement : release->requires) visit(requirement, release.get());
        path_.pop_back();
        onPath_.erase(need.name);
        order_.push_back(release);
    }

    // Who asked, for an error message: nothing for the package named in the install itself.
    static std::string forWhom(const Release* wantedBy) {
        return wantedBy == nullptr ? "" : " for " + wantedBy->label();
    }

    Registry& registry_;
    const Installed& installed_;
    std::unordered_map<std::string, ReleasePtr> chosen_;  // name -> the release chosen for it in this install
    std::vector<std::string> path_;                       // the names being worked on, outermost first
    std::unordered_set<std::string> onPath_;              // the names on the path
    std::vector<ReleasePtr> order_;                       // the releases to install, requirements first
};
