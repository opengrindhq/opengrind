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
            if (child->end > next->end) next = child;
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

// The milliseconds a request spent in a service, over all its spans there, or -1 when the request
// never reached the service.
inline int timeInService(const SpanTree& tree, const std::string& trace, const std::string& service) {
    int spent = 0;
    bool reached = false;
    for (const Step& step : tree.walk(trace)) {
        if (step.span->service == service) {
            spent += step.span->duration();
            reached = true;
        }
    }
    return reached ? spent : -1;
}

// The ids of the k requests that spent the most time in a service, slowest first. Requests that
// spent the same time come in order of their ids.
inline std::vector<std::string> slowest(const SpanTree& tree, const std::string& service, long long k) {
    std::vector<std::string> traces;
    std::vector<int> times;
    for (const std::string& trace : tree.traces()) {
        int spent = timeInService(tree, trace, service);
        if (spent >= 0) {
            traces.push_back(trace);
            times.push_back(spent);
        }
    }
    std::vector<std::size_t> order(traces.size());
    for (std::size_t i = 0; i < order.size(); i++) order[i] = i;
    std::sort(order.begin(), order.end(), [&](std::size_t a, std::size_t b) {
        if (times[a] != times[b]) return times[a] > times[b];
        return traces[a] < traces[b];
    });
    std::vector<std::string> ranked;
    for (std::size_t i = 0; i < order.size() && static_cast<long long>(i) < k; i++) ranked.push_back(traces[order[i]]);
    return ranked;
}

}  // namespace queries
