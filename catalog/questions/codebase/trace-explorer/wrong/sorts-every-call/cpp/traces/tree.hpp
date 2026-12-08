// Every span seen so far, linked to its parent.
//
// Services write their own log files and ship them on their own schedule, so the files arrive in no
// particular order. A child span often shows up before its parent: in an earlier file, or earlier
// in the same one, since a span is written when it ends. Such a child waits under its parent's id
// and is attached when the parent arrives. A span whose parent never arrives is not part of its
// trace: the answers only follow links down from a trace's root.
//
// Each span is linked once, when it arrives, and reaches its root once, so a log costs the spans it
// holds plus the waiting spans it brings in, never the spans that came before.
#pragma once

#include <deque>
#include <string>
#include <unordered_map>
#include <unordered_set>
#include <vector>

#include "span.hpp"

// A span met on a walk down a trace, and how many calls below the root it is.
struct Step {
    const Span* span;
    int depth;
};

class SpanTree {
public:
    // Takes the spans of one log file.
    void add(std::vector<Span> more) {
        for (Span& item : more) {
            count_++;
            store_.push_back(std::move(item));
            const Span* span = &store_.back();
            if (span->isRoot()) {
                if (roots_.find(span->trace) == roots_.end()) {
                    roots_[span->trace] = span;
                    rootOrder_.push_back(span->trace);
                    link(span);
                }
                continue;
            }
            std::string parent = span->parentKey();
            children_[parent].push_back(span);
            if (linked_.count(parent) > 0) link(span);
        }
    }

    const Span* root(const std::string& trace) const {
        auto found = roots_.find(trace);
        return found == roots_.end() ? nullptr : found->second;
    }

    const std::vector<const Span*>& childrenOf(const Span& span) const {
        auto found = children_.find(span.key());
        return found == children_.end() ? none_ : found->second;
    }

    // The ids of the traces whose root has arrived, in the order the roots arrived.
    std::vector<std::string> traces() const { return rootOrder_; }

    // Trace -> milliseconds, for the traces that reached the service.
    const std::unordered_map<std::string, int>& timeByTrace(const std::string& service) const {
        auto found = spent_.find(service);
        return found == spent_.end() ? noTime_ : found->second;
    }

    // A Step for every span of the trace, each parent before its children.
    std::vector<Step> walk(const std::string& trace) const {
        std::vector<Step> steps;
        const Span* start = root(trace);
        if (start == nullptr) return steps;
        std::vector<Step> stack{{start, 0}};
        while (!stack.empty()) {
            Step step = stack.back();
            stack.pop_back();
            steps.push_back(step);
            const auto& calls = childrenOf(*step.span);
            for (std::size_t i = calls.size(); i-- > 0;) stack.push_back({calls[i], step.depth + 1});
        }
        return steps;
    }

    int size() const { return count_; }

private:
    // Links a span to its root, with every span waiting below it.
    void link(const Span* first) {
        std::vector<const Span*> stack{first};
        while (!stack.empty()) {
            const Span* span = stack.back();
            stack.pop_back();
            if (!linked_.insert(span->key()).second) continue;
            spent_[span->service][span->trace] += span->duration();
            auto found = children_.find(span->key());
            if (found == children_.end()) continue;
            for (const Span* child : found->second) stack.push_back(child);
        }
    }

    int count_ = 0;
    std::deque<Span> store_;  // keeps every span where the links can point at it
    std::unordered_map<std::string, const Span*> roots_;  // trace -> its root span
    std::vector<std::string> rootOrder_;
    // The spans each span called, in arrival order. A child is listed here as soon as it arrives,
    // so it is waiting until its parent is linked to the root.
    std::unordered_map<std::string, std::vector<const Span*>> children_;
    std::unordered_set<std::string> linked_;  // keys of the spans linked to their trace's root
    // service -> trace -> milliseconds spent there, over the linked spans
    std::unordered_map<std::string, std::unordered_map<std::string, int>> spent_;
    std::vector<const Span*> none_;
    std::unordered_map<std::string, int> noTime_;
};
