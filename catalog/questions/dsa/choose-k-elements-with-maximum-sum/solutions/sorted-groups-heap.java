class Solution {
    public long[] findMaxSum(int[] nums1, int[] nums2, int k) {
        int n = nums1.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(nums1[a], nums1[b]));
        long[] answer = new long[n];
        // The k largest nums2 values seen so far, smallest on top.
        PriorityQueue<Integer> heap = new PriorityQueue<>();
        long total = 0;
        int pos = 0;
        while (pos < n) {
            int limit = nums1[order[pos]];
            int end = pos;
            while (end < n && nums1[order[end]] == limit) end++;
            Integer[] group = Arrays.copyOfRange(order, pos, end);
            // A group reads the total before adding its own values, since equal nums1 values are not smaller.
            for (int i : group) answer[i] = total;
            for (int i : group) {
                int value = nums2[i];
                heap.add(value);
                total += value;
                if (heap.size() > k) {
                    int dropped = heap.poll();
                    total -= dropped;
                }
            }
            pos = end;
        }
        return answer;
    }
}
