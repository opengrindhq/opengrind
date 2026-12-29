import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countTime(String time) {
        List<String> fills = new ArrayList<>();
        fills.add("");
        for (char ch : time.toCharArray()) {
            String choices = ch == '?' ? "0123456789" : String.valueOf(ch);
            List<String> longer = new ArrayList<>();
            for (String fill : fills) {
                for (char choice : choices.toCharArray()) {
                    longer.add(fill + choice);
                }
            }
            fills = longer;
        }

        int total = 0;
        for (String fill : fills) {
            int hour = Integer.parseInt(fill.substring(0, 2));
            int minute = Integer.parseInt(fill.substring(3));
            if (hour <= 23 && minute <= 59) {
                total++;
            }
        }
        return total;
    }
}
