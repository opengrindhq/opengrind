// Every span seen so far, linked to its parent.
//
// Services write their own log files and ship them on their own schedule, so the files arrive in no
// particular order. A child span often shows up before its parent: in an earlier file, or earlier
// in the same one, since a span is written when it ends. A span whose parent never arrives is not
// part of its trace: the answers only follow links down from a trace's root.
#pragma once

#include <deque>
#include <string>
#include <unordered_map>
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
        for (Span& item : more) store_.push_back(std::move(item));
        link();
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

    int size() const { return static_cast<int>(store_.size()); }

private:
    void link() {
        byKey_.clear();
        roots_.clear();
        rootOrder_.clear();
        children_.clear();
        waiting_.clear();
        for (const Span& span : store_) {
            byKey_[span.key()] = &span;
            if (span.isRoot() && roots_.find(span.trace) == roots_.end()) {
                roots_[span.trace] = &span;
                rootOrder_.push_back(span.trace);
            }
        }
        for (const Span& span : store_) {
            if (span.isRoot()) continue;
            std::string parent = span.parentKey();
            if (byKey_.count(parent) > 0) {
                children_[parent].push_back(&span);
            } else {
                waiting_[parent].push_back(&span);
            }
        }
    }

    std::deque<Span> store_;  // every span, in the order it arrived
    std::unordered_map<std::string, const Span*> byKey_;
    std::unordered_map<std::string, const Span*> roots_;  // trace -> its root span
    std::vector<std::string> rootOrder_;
    std::unordered_map<std::string, std::vector<const Span*>> children_;  // the spans each span called, in arrival order
    std::unordered_map<std::string, std::vector<const Span*>> waiting_;   // parent key -> spans whose parent hasn't arrived
    std::vector<const Span*> none_;
};
