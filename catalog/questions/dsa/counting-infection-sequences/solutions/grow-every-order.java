import java.util.ArrayList;
import java.util.List;

class Solution {
    public int numberOfSequence(int n, int[] sick) {
        final int MOD = 1_000_000_007;
        int total = n - sick.length;
        List<List<Integer>> orders = new ArrayList<>();
        orders.add(new ArrayList<>());
        for (int turn = 1; turn <= total; turn++) {
            List<List<Integer>> longer = new ArrayList<>();
            for (List<Integer> order : orders) {
                boolean[] caught = new boolean[n];
                for (int person : sick) caught[person] = true;
                for (int person : order) caught[person] = true;
                for (int person = 0; person < n; person++) {
                    boolean leftSick = person > 0 && caught[person - 1];
                    boolean rightSick = person + 1 < n && caught[person + 1];
                    if (!caught[person] && (leftSick || rightSick)) {
                        List<Integer> next = new ArrayList<>(order);
                        next.add(person);
                        longer.add(next);
                    }
                }
            }
            orders = longer;
        }
        return orders.size() % MOD;
    }
}
