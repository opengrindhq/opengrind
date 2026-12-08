// What on-call uses to ask about requests. Feed it log files with addLog, in the order they
// arrive, then ask:
//
//     TraceExplorer explorer;
//     explorer.addLog(text);
//     explorer.criticalPath("r1");      // "gateway>payments>card-check"
//     explorer.errorOrigin("r1");       // "card-check"
//     explorer.slowest("payments", 10); // {"r7", "r1", ...}
#pragma once

#include <algorithm>
#include <map>
#include <string>
#include <vector>

#include "queries.hpp"
#include "reader.hpp"
#include "tree.hpp"

class TraceExplorer {
public:
    // Takes the whole text of one log file.
    void addLog(const std::string& text) {
        tree_.add(reader::readSpans(text));
        logs_++;
    }

    std::string criticalPath(const std::string& trace) { return queries::criticalPath(tree_, trace); }

    std::string errorOrigin(const std::string& trace) { return queries::errorOrigin(tree_, trace); }

    // The ids of the k requests that spent the most time in a service, slowest first. Requests
    // that spent the same time come in order of their ids.
    std::vector<std::string> slowest(const std::string& service, int k) {
        return queries::slowest(tree_, service, k);
    }

    // The trace as an indented outline, one span per line, for reading in a terminal.
    std::string describe(const std::string& trace) {
        std::string out;
        for (const Step& step : tree_.walk(trace)) {
            if (!out.empty()) out += "\n";
            out += std::string(2 * step.depth, ' ') + step.span->show();
        }
        return out;
    }

    std::map<std::string, int> stats() {
        return {{"logs", logs_}, {"spans", tree_.size()}, {"traces", static_cast<int>(tree_.traces().size())}};
    }

private:
    SpanTree tree_;
    int logs_ = 0;
};
