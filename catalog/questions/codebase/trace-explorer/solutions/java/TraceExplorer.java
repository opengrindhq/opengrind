import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;

/**
 * What on-call uses to ask about requests. Feed it log files with addLog, in the order they
 * arrive, then ask:
 *
 * <pre>
 * TraceExplorer explorer = new TraceExplorer();
 * explorer.addLog(Files.readString(Path.of("payments-0930.log")));
 * explorer.criticalPath("r1");      // "gateway>payments>card-check"
 * explorer.errorOrigin("r1");       // "card-check"
 * explorer.slowest("payments", 10); // [r7, r1, ...]
 * </pre>
 */
public class TraceExplorer {
    private final SpanTree tree = new SpanTree();
    private int logs = 0;
    // service -> every request that reached it, slowest first. A new log can change any request's
    // time, so the whole cache goes when one arrives.
    private final Map<String, List<String>> ranked = new HashMap<>();

    /** Takes the whole text of one log file. */
    public void addLog(String text) {
        tree.add(LogReader.readSpans(text));
        logs++;
        ranked.clear();
    }

    public String criticalPath(String trace) {
        return Queries.criticalPath(tree, trace);
    }

    public String errorOrigin(String trace) {
        return Queries.errorOrigin(tree, trace);
    }

    /**
     * The ids of the k requests that spent the most time in a service, slowest first. Requests
     * that spent the same time come in order of their ids.
     */
    public List<String> slowest(String service, int k) {
        List<String> all = ranked.computeIfAbsent(service, s -> Queries.rankedByTime(tree, s));
        return new ArrayList<>(all.subList(0, Math.min(k, all.size())));
    }

    /** The trace as an indented outline, one span per line, for reading in a terminal. */
    public String describe(String trace) {
        StringBuilder out = new StringBuilder();
        for (SpanTree.Step step : tree.walk(trace)) {
            if (out.length() > 0) {
                out.append('\n');
            }
            out.append("  ".repeat(step.depth)).append(step.span);
        }
        return out.toString();
    }

    public Map<String, Integer> stats() {
        Map<String, Integer> stats = new LinkedHashMap<>();
        stats.put("logs", logs);
        stats.put("spans", tree.size());
        stats.put("traces", tree.traces().size());
        return stats;
    }
}
