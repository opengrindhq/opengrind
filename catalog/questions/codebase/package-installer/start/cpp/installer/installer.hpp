// The installer the tests call: publish releases, install packages, list what is installed.
//
//     Installer installer;
//     installer.publish("log", "1.4.0", "");
//     installer.publish("app", "1.0.0", "log ^1.4");
//     installer.install("app", "");   // "log@1.4.0 app@1.0.0"
#pragma once

#include <algorithm>
#include <memory>
#include <string>
#include <vector>

#include "ranges.hpp"
#include "registry.hpp"
#include "requirements.hpp"
#include "resolver.hpp"

// What is installed: at most one release of each package, in the order installed.
class Installed {
public:
    // The installed release of the package, or null.
    ReleasePtr find(const std::string& name) const {
        for (const ReleasePtr& release : releases_) {
            if (release->name == name) return release;
        }
        return nullptr;
    }

    void add(const ReleasePtr& release) { releases_.push_back(release); }

    std::vector<ReleasePtr> releases() const { return releases_; }

    std::size_t size() const { return releases_.size(); }

private:
    std::vector<ReleasePtr> releases_;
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
        return labels(order);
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
