import java.util.HashMap;
import java.util.Map;

class Logger {
    private final Map<String, Integer> lastPrinted = new HashMap<>();

    public boolean shouldPrintMessage(int timestamp, String message) {
        Integer last = lastPrinted.get(message);
        if (last != null && timestamp - last < 10) {
            return false;
        }
        lastPrinted.put(message, timestamp);
        return true;
    }
}
