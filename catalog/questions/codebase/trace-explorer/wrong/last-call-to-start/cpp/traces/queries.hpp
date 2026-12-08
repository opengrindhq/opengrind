// The three questions on-call asks about traces. Each answers from the spans linked to a trace's root.
#pragma once

#include <algorithm>
#include <string>
#include <utility>
#include <vector>

#include "tree.hpp"

namespace queries {

// The chain of calls that held the request up, as services joined by '>', such as
// "gateway>payments>card-check". Empty when the trace's root hasn't arrived.
//
// A span can only finish once the calls it waits on have finished, so the request's time is
// decided by one child at each level. Follow that child down until a span calls nothing.
inline std::string criticalPath(const SpanTree& tree, const std::string& trace) {
    const Span* span = tree.root(trace);
    if (span == nullptr) return "";
    std::string path = span->service;
    while (true) {
        const auto& calls = tree.childrenOf(*span);
        if (calls.empty()) break;
        const Span* next = calls[0];
        for (const Span* child : calls) {
            if (child->start > next->start) next = child;
        }
        span = next;
        path += ">" + span->service;
    }
    return path;
}

// The service where the request's error began, or "" when no step failed.
//
// A failure travels up: a span whose call failed usually fails too. So several spans of a request
// are marked as errors, and only one of them is where it started.
inline std::string errorOrigin(const SpanTree& tree, const std::string& trace) {
    std::vector<Step> failed;
    for (const Step& step : tree.walk(trace)) {
        const auto& calls = tree.childrenOf(*step.span);
        bool callsWorked = std::all_of(calls.begin(), calls.end(), [](const Span* child) { return child->ok; });
        if (!step.span->ok && callsWorked) failed.push_back(step);
    }
    if (failed.empty()) return "";
    std::stable_sort(failed.begin(), failed.end(), [](const Step& a, const Step& b) {
        if (a.depth != b.depth) return a.depth > b.depth;
        return a.span->start < b.span->start;
    });
    return failed[0].span->service;
}

// The ids of every request that reached a service, slowest there first. Requests that spent the
// same time come in order of their ids.
inline std::vector<std::string> rankedByTime(const SpanTree& tree, const std::string& service) {
    const auto& spent = tree.timeByTrace(service);
    std::vector<std::pair<int, std::string>> rows;
    rows.reserve(spent.size());
    for (const auto& item : spent) rows.emplace_back(item.second, item.first);
    std::sort(rows.begin(), rows.end(), [](const auto& a, const auto& b) {
        if (a.first != b.first) return a.first > b.first;
        return a.second < b.second;
    });
    std::vector<std::string> ranked;
    ranked.reserve(rows.size());
    for (auto& row : rows) ranked.push_back(std::move(row.second));
    return ranked;
}

}  // namespace queries
