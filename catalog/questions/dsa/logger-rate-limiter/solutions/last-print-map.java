import java.util.HashMap;
import java.util.Map;

class Logger {
    private final Map<String, Integer> lastPrinted = new HashMap<>();  // message -> the time it last printed

    public boolean shouldPrintMessage(int timestamp, String message) {
        Integer last = lastPrinted.get(message);
        if (last != null) {
            int gap = timestamp - last;
            if (gap < 10) return false;
        }
        lastPrinted.put(message, timestamp);
        return true;
    }
}
