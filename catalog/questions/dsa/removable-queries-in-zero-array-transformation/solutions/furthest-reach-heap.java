import java.util.*;

class Solution {
    public int maxRemoval(int[] nums, int[][] queries) {
        int n = nums.length;
        List<List<Integer>> starts = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            starts.add(new ArrayList<>());
        }
        for (int[] query : queries) {
            starts.get(query[0]).add(query[1]);
        }
        // Max-heap of right ends for the queries that have started and are not chosen yet.
        PriorityQueue<Integer> heap = new PriorityQueue<>(Collections.reverseOrder());
        // ends[k] counts the chosen queries whose coverage stops just before index k.
        int[] ends = new int[n + 1];
        int active = 0, chosen = 0;
        for (int i = 0; i < n; i++) {
            for (int right : starts.get(i)) {
                heap.add(right);
            }
            active -= ends[i];
            int need = nums[i] - active;
            while (need > 0) {
                while (!heap.isEmpty() && heap.peek() < i) {
                    heap.poll();
                }
                if (heap.isEmpty()) {
                    return -1;
                }
                int furthest = heap.poll();
                chosen++;
                active++;
                ends[furthest + 1]++;
                need--;
            }
        }
        return queries.length - chosen;
    }
}
