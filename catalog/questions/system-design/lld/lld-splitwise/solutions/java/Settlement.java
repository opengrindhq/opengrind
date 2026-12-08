import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Settlement {
    /** The biggest debtor pays the biggest creditor, ties by name, until every balance is 0. */
    static List<String> payments(Map<String, Long> balances) {
        Map<String, Long> left = new HashMap<>();
        for (Map.Entry<String, Long> e : balances.entrySet()) if (e.getValue() != 0) left.put(e.getKey(), e.getValue());
        List<String> lines = new ArrayList<>();
        while (!left.isEmpty()) {
            String creditor = null;
            String debtor = null;
            for (Map.Entry<String, Long> e : left.entrySet()) {
                String name = e.getKey();
                long amount = e.getValue();
                if (amount > 0 && (creditor == null || amount > left.get(creditor)
                        || (amount == left.get(creditor) && name.compareTo(creditor) < 0))) creditor = name;
                if (amount < 0 && (debtor == null || amount < left.get(debtor)
                        || (amount == left.get(debtor) && name.compareTo(debtor) < 0))) debtor = name;
            }
            long pay = Math.min(left.get(creditor), -left.get(debtor));
            lines.add(debtor + " pays " + creditor + " " + pay);
            left.merge(creditor, -pay, Long::sum);
            left.merge(debtor, pay, Long::sum);
            left.values().removeIf(v -> v == 0);
        }
        return lines;
    }
}
