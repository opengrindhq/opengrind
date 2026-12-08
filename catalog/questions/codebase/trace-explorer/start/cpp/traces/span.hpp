// One span: one timed step of one request, in one service.
//
// A request that passes through several services leaves one span per step, all sharing the request's
// trace id. Each span names the span that called it, its parent; the first step of a request has no
// parent and is the root of the trace.
#pragma once

#include <string>

#include "timefmt.hpp"

// What a log writes in the parent field of a root span.
inline const std::string NO_PARENT = "-";

struct Span {
    std::string trace;
    std::string id;
    std::string parent;
    std::string service;
    int start;  // milliseconds since midnight
    int end;    // milliseconds since midnight
    bool ok;

    Span(std::string trace, std::string id, std::string parent, std::string service, int start, int end, bool ok)
        : trace(std::move(trace)), id(std::move(id)), parent(std::move(parent)), service(std::move(service)),
          start(start), end(end), ok(ok) {}

    // How long the step took, in milliseconds.
    int duration() const { return end - start; }

    bool isRoot() const { return parent == NO_PARENT; }

    // Span ids are only unique inside one trace, so a span is found by both.
    std::string key() const { return keyOf(trace, id); }
    std::string parentKey() const { return keyOf(trace, parent); }

    static std::string keyOf(const std::string& trace, const std::string& id) {
        // No field holds a space: the reader splits lines on spaces.
        return trace + " " + id;
    }

    std::string show() const {
        return service + " [" + id + "] " + timefmt::format(start) + " +" + timefmt::formatDuration(duration()) +
               (ok ? " ok" : " error");
    }
};
