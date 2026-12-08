import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;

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
                if (child.end > next.end) {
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
     * The milliseconds a request spent in a service, over all its spans there, or -1 when the
     * request never reached the service.
     */
    static int timeInService(SpanTree tree, String trace, String service) {
        int spent = 0;
        boolean reached = false;
        for (SpanTree.Step step : tree.walk(trace)) {
            if (step.span.service.equals(service)) {
                spent += step.span.duration();
                reached = true;
            }
        }
        return reached ? spent : -1;
    }

    /**
     * The ids of the k requests that spent the most time in a service, slowest first. Requests
     * that spent the same time come in order of their ids.
     */
    static List<String> slowest(SpanTree tree, String service, int k) {
        List<String> traces = new ArrayList<>();
        List<Integer> times = new ArrayList<>();
        for (String trace : tree.traces()) {
            int spent = timeInService(tree, trace, service);
            if (spent >= 0) {
                traces.add(trace);
                times.add(spent);
            }
        }
        List<Integer> order = new ArrayList<>();
        for (int i = 0; i < traces.size(); i++) {
            order.add(i);
        }
        order.sort(Comparator.comparing((Integer i) -> -times.get(i)).thenComparing(i -> traces.get(i)));
        List<String> ranked = new ArrayList<>();
        for (int i = 0; i < Math.min(k, order.size()); i++) {
            ranked.add(traces.get(order.get(i)));
        }
        return ranked;
    }
}
