import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

class Solution {
    public int minOperations(int[] nums, int target) {
        long total = 0;
        List<Integer> first = new ArrayList<>();
        for (int v : nums) {
            total += v;
            first.add(v);
        }
        if (total < target) return -1;
        first.sort(Collections.reverseOrder());
        List<List<Integer>> lists = new ArrayList<>(); // every list reached
        List<Integer> used = new ArrayList<>();        // how many splits each one took
        Set<List<Integer>> seen = new HashSet<>();
        lists.add(first);
        used.add(0);
        seen.add(first);
        for (int at = 0; at < lists.size(); at++) {
            List<Integer> numbers = lists.get(at);
            int splits = used.get(at);
            // Biggest first, take whatever fits. With powers of two this finds the sum if there is one.
            int shortBy = target;
            for (int v : numbers) {
                if (v <= shortBy) shortBy -= v;
            }
            if (shortBy == 0) return splits;
            for (int i = 0; i < numbers.size(); i++) {
                int v = numbers.get(i);
                if (v > 1 && (i + 1 == numbers.size() || numbers.get(i + 1) != v)) {
                    // Halving the last copy of a size keeps the list in order.
                    List<Integer> after = new ArrayList<>(numbers);
                    after.set(i, v / 2);
                    after.add(i + 1, v / 2);
                    if (seen.add(after)) {
                        lists.add(after);
                        used.add(splits + 1);
                    }
                }
            }
        }
        return -1;
    }
}
