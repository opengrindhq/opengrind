// The scheduling service: everyone's calendar, and the questions people ask of them.
#pragma once

#include <memory>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>

#include "clock.hpp"
#include "exports.hpp"
#include "finder.hpp"
#include "person.hpp"

class Scheduler {
public:
    // Sets when a person works each day, as "HH:MM" times. The default is 09:00 to 17:00.
    void setHours(const std::string& person, const std::string& start, const std::string& end) {
        person_(person).setHours(start, end);
    }

    // Marks a person busy from start up to end, as "YYYY-MM-DD HH:MM" times.
    void addBusy(const std::string& person, const std::string& start, const std::string& end) {
        person_(person).addBusy(clk::parseTime(start), clk::parseTime(end));
    }

    // Marks a person busy for every line of a calendar export, and returns how many busy times it read, counting any it ignores.
    int addCalendar(const std::string& person, const std::string& text) {
        auto times = exports::readExport(text);
        Person& target = person_(person);
        for (const auto& [start, end] : times) target.addBusy(start, end);
        return static_cast<int>(times.size());
    }

    // When the earliest meeting of this many minutes that everyone can make starts, or "" if none fits.
    std::string earliest(const std::vector<std::string>& people, int minutes, const std::string& after, const std::string& before) {
        int lo = clk::parseTime(after), hi = clk::parseTime(before);
        if (minutes <= 0 || lo >= hi || people.empty()) return "";
        auto start = finder::earliest(group_(people), minutes, lo, hi);
        return start ? clk::formatTime(*start) : "";
    }

    // When the earliest meeting of this many minutes that at least need of the people can make starts, or "".
    std::string earliestQuorum(const std::vector<std::string>& people, int need, int minutes, const std::string& after, const std::string& before) {
        int lo = clk::parseTime(after), hi = clk::parseTime(before);
        if (minutes <= 0 || need <= 0 || lo >= hi) return "";
        auto start = finder::earliestQuorum(group_(people), need, minutes, lo, hi);
        return start ? clk::formatTime(*start) : "";
    }

    // Every stretch between after and before when everyone is working and not busy.
    std::vector<std::string> freeSlots(const std::vector<std::string>& people, const std::string& after, const std::string& before) {
        int lo = clk::parseTime(after), hi = clk::parseTime(before);
        std::vector<std::string> out;
        if (lo >= hi || people.empty()) return out;
        for (const auto& [start, end] : finder::groupFree(group_(people), lo, hi)) out.push_back(clk::formatSlot(start, end));
        return out;
    }

private:
    Person& person_(const std::string& name) {
        auto it = people_.find(name);
        if (it == people_.end()) it = people_.emplace(name, Person(name)).first;
        return it->second;
    }

    // The people named, each once. Someone never mentioned before works the default hours and is never busy,
    // so one stranger stands in for all of them.
    std::vector<Person*> group_(const std::vector<std::string>& names) {
        std::vector<Person*> group;
        std::unordered_set<std::string> seen;
        for (const std::string& name : names) {
            if (!seen.insert(name).second) continue;
            auto it = people_.find(name);
            group.push_back(it == people_.end() ? &stranger_ : &it->second);
        }
        return group;
    }

    std::unordered_map<std::string, Person> people_;  // name -> Person; names are compared exactly
    Person stranger_{""};
};
