import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.Map;

/** The three questions on-call asks about traces. Each answers from the spans linked to a trace's root. */
final class Queries {
    private Queries() {}

    /**
     * The chain of calls that held the request up, as services joined by '>', such as
     * "gateway>payments>card-check". Empty when the trace's root hasn't arrived.
     *
     * <p>A span can only finish once the calls it waits on have finished, so the request's time is
     * decided by one child at each level. Follow that child down until a span calls nothing.
     */
    static String criticalPath(SpanTree tree, String trace) {
        Span span = tree.root(trace);
        if (span == null) {
            return "";
        }
        StringBuilder path = new StringBuilder(span.service);
        while (true) {
            List<Span> calls = tree.childrenOf(span);
            if (calls.isEmpty()) {
                break;
            }
            Span next = calls.get(0);
            for (Span child : calls) {
                if (child.start > next.start) {
                    next = child;
                }
            }
            span = next;
            path.append('>').append(span.service);
        }
        return path.toString();
    }

    /**
     * The service where the request's error began, or "" when no step failed.
     *
     * <p>A failure travels up: a span whose call failed usually fails too. So several spans of a
     * request are marked as errors, and only one of them is where it started.
     */
    static String errorOrigin(SpanTree tree, String trace) {
        List<SpanTree.Step> failed = new ArrayList<>();
        for (SpanTree.Step step : tree.walk(trace)) {
            if (!step.span.ok && tree.childrenOf(step.span).stream().allMatch(child -> child.ok)) {
                failed.add(step);
            }
        }
        if (failed.isEmpty()) {
            return "";
        }
        failed.sort(Comparator.comparingInt((SpanTree.Step step) -> -step.depth)
                .thenComparingInt(step -> step.span.start));
        return failed.get(0).span.service;
    }

    /**
     * The ids of every request that reached a service, slowest there first. Requests that spent
     * the same time come in order of their ids.
     */
    static List<String> rankedByTime(SpanTree tree, String service) {
        Map<String, Integer> spent = tree.timeByTrace(service);
        List<String> ranked = new ArrayList<>(spent.keySet());
        ranked.sort(Comparator.comparing((String trace) -> -spent.get(trace)).thenComparing(trace -> trace));
        return ranked;
    }
}
