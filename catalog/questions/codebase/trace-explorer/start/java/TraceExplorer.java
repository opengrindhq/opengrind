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

    /** Takes the whole text of one log file. */
    public void addLog(String text) {
        tree.add(LogReader.readSpans(text));
        logs++;
    }

    public String criticalPath(String trace) {
        return Queries.criticalPath(tree, trace);
    }

    public String errorOrigin(String trace) {
        return Queries.errorOrigin(tree, trace);
    }

    public List<String> slowest(String service, int k) {
        return Queries.slowest(tree, service, k);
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
