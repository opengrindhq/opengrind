import java.util.ArrayList;
import java.util.List;

class Logger {
    private record Print(int printedAt, String text) {}

    private final List<Print> printed = new ArrayList<>();  // every print so far, oldest first

    public boolean shouldPrintMessage(int timestamp, String message) {
        for (int i = 0; i < printed.size(); i++) {
            Print print = printed.get(i);
            int gap = timestamp - print.printedAt();
            if (print.text().equals(message) && gap < 10) {
                return false;
            }
        }
        printed.add(new Print(timestamp, message));
        return true;
    }
}
