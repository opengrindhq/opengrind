/**
 * One span: one timed step of one request, in one service.
 *
 * <p>A request that passes through several services leaves one span per step. All the spans of a
 * request share its trace id. Each span names the span that called it, its parent; the first step
 * of a request has no parent and is the root of the trace.
 */
final class Span {
    /** What a log writes in the parent field of a root span. */
    static final String NO_PARENT = "-";

    final String trace;
    final String id;
    final String parent;
    final String service;
    final int start; // milliseconds since midnight
    final int end; // milliseconds since midnight
    final boolean ok;

    Span(String trace, String id, String parent, String service, int start, int end, boolean ok) {
        this.trace = trace;
        this.id = id;
        this.parent = parent;
        this.service = service;
        this.start = start;
        this.end = end;
        this.ok = ok;
    }

    /** How long the step took, in milliseconds. */
    int duration() {
        return end - start;
    }

    boolean isRoot() {
        return parent.equals(NO_PARENT);
    }

    /** Span ids are only unique inside one trace, so a span is found by both. */
    String key() {
        return key(trace, id);
    }

    String parentKey() {
        return key(trace, parent);
    }

    static String key(String trace, String id) {
        // No field holds a space: the reader splits lines on spaces.
        return trace + " " + id;
    }

    @Override
    public String toString() {
        return service + " [" + id + "] " + TimeFormat.format(start) + " +"
                + TimeFormat.formatDuration(duration()) + (ok ? " ok" : " error");
    }
}
