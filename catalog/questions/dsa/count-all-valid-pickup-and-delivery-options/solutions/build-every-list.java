import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countOrders(int n) {
        final long MOD = 1000000007L;
        List<List<String>> lists = new ArrayList<>();
        lists.add(new ArrayList<>());
        for (int i = 1; i <= n; i++) {
            int events = 2 * i;
            List<List<String>> longer = new ArrayList<>();
            for (List<String> old : lists) {
                for (int pickup = 0; pickup < events - 1; pickup++) {
                    for (int delivery = pickup + 1; delivery < events; delivery++) {
                        // The pair takes these two places; the old events fill the rest in their old order.
                        List<String> made = new ArrayList<>(events);
                        made.addAll(old);
                        made.add(pickup, "P" + i);
                        made.add(delivery, "D" + i);
                        longer.add(made);
                    }
                }
            }
            lists = longer;
        }
        return (int) (lists.size() % MOD);
    }
}
