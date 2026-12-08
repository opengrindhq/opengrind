import java.util.ArrayList;
import java.util.List;

/** Takes only balanced batches of entries, so money is never recorded in halves. */
class Ledger {
    private final List<Entry> entries = new ArrayList<>();

    boolean post(List<Entry> batch) {
        long sum = 0;
        for (Entry entry : batch) {
            sum += entry.paisa;
        }
        if (batch.isEmpty() || sum != 0) {
            return false;
        }
        entries.addAll(batch);
        return true;
    }

    List<String> history(String account) {
        List<String> lines = new ArrayList<>();
        for (Entry entry : entries) {
            if (entry.account.equals(account)) {
                lines.add(entry.line);
            }
        }
        return lines;
    }

    long sumOf(String account) {
        long sum = 0;
        for (Entry entry : entries) {
            if (entry.account.equals(account)) {
                sum += entry.paisa;
            }
        }
        return sum;
    }

    long total() {
        long sum = 0;
        for (Entry entry : entries) {
            sum += entry.paisa;
        }
        return sum;
    }
}
