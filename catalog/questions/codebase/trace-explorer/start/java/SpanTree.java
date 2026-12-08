import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Deque;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * Every span seen so far, linked to its parent.
 *
 * <p>Services write their own log files and ship them on their own schedule, so the files arrive in
 * no particular order. A child span often shows up before its parent: in an earlier file, or earlier
 * in the same one, since a span is written when it ends. Such a child waits under its parent's id
 * and is attached when the parent arrives. A span whose parent never arrives is not part of its
 * trace: the answers only follow links down from a trace's root.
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

    private final List<Span> spans = new ArrayList<>(); // every span, in the order it arrived
    private Map<String, Span> byKey = new HashMap<>();
    private Map<String, Span> roots = new LinkedHashMap<>(); // trace -> its root span
    private Map<String, List<Span>> children = new HashMap<>(); // the spans each span called, in arrival order
    private Map<String, List<Span>> waiting = new HashMap<>(); // parent key -> spans whose parent hasn't arrived

    /** Takes the spans of one log file. */
    void add(List<Span> more) {
        spans.addAll(more);
        link();
    }

    private void link() {
        byKey = new HashMap<>();
        roots = new LinkedHashMap<>();
        children = new HashMap<>();
        waiting = new HashMap<>();
        for (Span span : spans) {
            byKey.put(span.key(), span);
            if (span.isRoot()) {
                roots.putIfAbsent(span.trace, span);
            }
        }
        for (Span span : spans) {
            if (span.isRoot()) {
                continue;
            }
            String parent = span.parentKey();
            if (byKey.containsKey(parent)) {
                children.computeIfAbsent(parent, k -> new ArrayList<>()).add(span);
            } else {
                waiting.computeIfAbsent(parent, k -> new ArrayList<>()).add(span);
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
        return spans.size();
    }
}
