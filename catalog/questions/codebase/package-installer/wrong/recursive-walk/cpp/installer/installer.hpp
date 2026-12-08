// The installer the tests call: publish releases, install and remove packages, list what is installed.
//
//     Installer installer;
//     installer.publish("log", "1.4.0", "");
//     installer.publish("app", "1.0.0", "log ^1.4");
//     installer.install("app", "");   // "log@1.4.0 app@1.0.0"
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>

#include "ranges.hpp"
#include "registry.hpp"
#include "requirements.hpp"
#include "resolver.hpp"

// What is installed: at most one release of each package, which ones were asked for by name, and how many
// installed releases require each package. A release is removed once nothing asks for it.
class Installed {
public:
    // The installed release of the package, or null.
    ReleasePtr find(const std::string& name) const {
        auto it = releases_.find(name);
        return it == releases_.end() ? nullptr : it->second;
    }

    void add(const ReleasePtr& release) {
        releases_[release->name] = release;
        for (const Requirement& requirement : release->requires) neededBy_[requirement.name] += 1;
    }

    void askFor(const std::string& name) { askedFor_.insert(name); }

    // Stops asking for the package, then removes every release nothing asks for or requires any more.
    std::vector<ReleasePtr> remove(const std::string& name) {
        std::vector<ReleasePtr> removed;
        if (askedFor_.erase(name) == 0) return removed;
        std::vector<std::string> stack{name};
        while (!stack.empty()) {
            std::string next = std::move(stack.back());
            stack.pop_back();
            if (askedFor_.count(next) > 0 || neededBy_[next] > 0) continue;
            auto it = releases_.find(next);
            if (it == releases_.end()) continue;
            ReleasePtr release = it->second;
            releases_.erase(it);
            removed.push_back(release);
            for (const Requirement& requirement : release->requires) {
                neededBy_[requirement.name] -= 1;
                stack.push_back(requirement.name);
            }
        }
        return removed;
    }

    std::vector<ReleasePtr> releases() const {
        std::vector<ReleasePtr> all;
        for (const auto& entry : releases_) all.push_back(entry.second);
        return all;
    }

    std::size_t size() const { return releases_.size(); }

private:
    std::unordered_map<std::string, ReleasePtr> releases_;  // name -> the installed release
    std::unordered_set<std::string> askedFor_;              // names an install named itself
    std::unordered_map<std::string, int> neededBy_;         // name -> how many installed releases require it
};

class Installer {
public:
    // Adds a release to the registry, such as publish("app", "1.0.0", "log ^1.4, json").
    void publish(const std::string& name, const std::string& version, const std::string& requirements) {
        std::string trimmed = text::strip(name);
        if (!isPackageName(trimmed)) throw std::invalid_argument("not a package name: '" + trimmed + "'");
        registry_.publish(trimmed, version, requirements);
    }

    // Installs the package and what it requires. Returns what it installed, requirements first, or why not.
    std::string install(const std::string& name, const std::string& wanted) {
        Requirement request{text::strip(name), parseRange(wanted)};
        std::vector<ReleasePtr> order;
        try {
            order = Plan<Installed>(registry_, installed_).run(request);
        } catch (const InstallError& e) {
            return e.what();
        }
        for (const ReleasePtr& release : order) installed_.add(release);
        installed_.askFor(request.name);
        return labels(order);
    }

    // Removes the package, if an install named it, and everything only it needed. Returns what went, by name.
    std::string remove(const std::string& name) {
        return labels(byName(installed_.remove(text::strip(name))));
    }

    // Every installed release, by package name.
    std::string installed() const {
        return labels(byName(installed_.releases()));
    }

private:
    static std::vector<ReleasePtr> byName(std::vector<ReleasePtr> releases) {
        std::sort(releases.begin(), releases.end(),
                  [](const ReleasePtr& a, const ReleasePtr& b) { return a->name < b->name; });
        return releases;
    }

    static std::string labels(const std::vector<ReleasePtr>& releases) {
        std::string out;
        for (const ReleasePtr& release : releases) {
            if (!out.empty()) out += ' ';
            out += release->label();
        }
        return out;
    }

    Registry registry_;
    Installed installed_;
};
