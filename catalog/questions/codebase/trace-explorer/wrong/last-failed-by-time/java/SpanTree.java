import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * Every span seen so far, linked to its parent.
 *
 * <p>Services write their own log files and ship them on their own schedule, so the files arrive in
 * no particular order. A child span often shows up before its parent: in an earlier file, or earlier
 * in the same one, since a span is written when it ends. Such a child waits under its parent's id
 * and is attached when the parent arrives. A span whose parent never arrives is not part of its
 * trace: the answers only follow links down from a trace's root.
 *
 * <p>Each span is linked once, when it arrives, and reaches its root once, so a log costs the spans
 * it holds plus the waiting spans it brings in, never the spans that came before.
 */
final class SpanTree {
    /** A span met on a walk down a trace, and how many calls below the root it is. */
    static final class Step {
        final Span span;
        final int depth;

        Step(Span span, int depth) {
            this.span = span;
            this.depth = depth;
        }
    }

    private int count = 0;
    private final Map<String, Span> roots = new LinkedHashMap<>(); // trace -> its root span
    // The spans each span called, in arrival order. A child is listed here as soon as it arrives,
    // so it is waiting until its parent is linked to the root.
    private final Map<String, List<Span>> children = new HashMap<>();
    private final Set<String> linked = new HashSet<>(); // keys of the spans linked to their trace's root
    // service -> trace -> milliseconds spent there, over the linked spans
    private final Map<String, Map<String, Integer>> spent = new HashMap<>();

    /** Takes the spans of one log file. */
    void add(List<Span> more) {
        for (Span span : more) {
            count++;
            if (span.isRoot()) {
                if (!roots.containsKey(span.trace)) {
                    roots.put(span.trace, span);
                    link(span);
                }
                continue;
            }
            children.computeIfAbsent(span.parentKey(), k -> new ArrayList<>()).add(span);
            if (linked.contains(span.parentKey())) {
                link(span);
            }
        }
    }

    /** Links a span to its root, with every span waiting below it. */
    private void link(Span first) {
        Deque<Span> stack = new ArrayDeque<>();
        stack.push(first);
        while (!stack.isEmpty()) {
            Span span = stack.pop();
            if (!linked.add(span.key())) {
                continue;
            }
            spent.computeIfAbsent(span.service, k -> new HashMap<>()).merge(span.trace, span.duration(), Integer::sum);
            for (Span child : children.getOrDefault(span.key(), List.of())) {
                stack.push(child);
            }
        }
    }

    Span root(String trace) {
        return roots.get(trace);
    }

    List<Span> childrenOf(Span span) {
        return children.getOrDefault(span.key(), List.of());
    }

    /** The ids of the traces whose root has arrived. */
    List<String> traces() {
        return new ArrayList<>(roots.keySet());
    }

    /** Trace -> milliseconds, for the traces that reached the service. */
    Map<String, Integer> timeByTrace(String service) {
        return spent.getOrDefault(service, Map.of());
    }

    /** A Step for every span of the trace, each parent before its children. */
    List<Step> walk(String trace) {
        List<Step> steps = new ArrayList<>();
        Span root = roots.get(trace);
        if (root == null) {
            return steps;
        }
        Deque<Step> stack = new ArrayDeque<>();
        stack.push(new Step(root, 0));
        while (!stack.isEmpty()) {
            Step step = stack.pop();
            steps.add(step);
            List<Span> calls = childrenOf(step.span);
            for (int i = calls.size() - 1; i >= 0; i--) {
                stack.push(new Step(calls.get(i), step.depth + 1));
            }
        }
        return steps;
    }

    int size() {
        return count;
    }
}
