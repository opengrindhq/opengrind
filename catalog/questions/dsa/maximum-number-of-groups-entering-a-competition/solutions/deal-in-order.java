import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Solution {
    public int maximumGroups(int[] grades) {
        int[] order = grades.clone();
        Arrays.sort(order);
        List<Long> totals = new ArrayList<>(); // one total for each group built
        int first = 0;
        int size = 1;
        while (first < order.length) {
            int end = Math.min(first + size, order.length);
            long total = 0;
            for (int i = first; i < end; i++) total += order[i];
            if (end - first == size) {
                totals.add(total);
            } else {
                // Too few students for a bigger group: they join the last one.
                int last = totals.size() - 1;
                totals.set(last, totals.get(last) + total);
            }
            first += size;
            size++;
        }
        return totals.size();
    }
}
