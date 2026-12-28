class Solution {
    public boolean[] allUniqueInRanges(int[] nums, int[][] queries) {
        int n = nums.length;
        Map<Integer, Integer> last = new HashMap<>();  // value -> the index it was last seen at
        int[] prev = new int[n];  // prev[i] is the link of i: where nums[i] last appeared before i, or -1
        for (int i = 0; i < n; i++) {
            int link = last.getOrDefault(nums[i], -1);
            prev[i] = link;
            last.put(nums[i], i);
        }
        List<int[]> table = new ArrayList<>();  // table.get(k)[i] is the largest link among the 2^k positions from i
        table.add(prev);
        for (int size = 2; size <= n; size *= 2) {
            int half = size / 2;
            int[] below = table.get(table.size() - 1);
            int[] row = new int[n - size + 1];
            for (int start = 0; start < row.length; start++) {
                int first = below[start];  // the block's first half
                int second = below[start + half];  // its second half
                row[start] = Math.max(first, second);
            }
            table.add(row);
        }
        boolean[] answers = new boolean[queries.length];
        for (int q = 0; q < queries.length; q++) {
            int l = queries[q][0], r = queries[q][1];
            int length = r - l + 1;
            int k = 0;
            while ((1 << (k + 1)) <= length) k++;
            int span = 1 << k;  // the largest power of two that fits
            int tail = r - span + 1;  // the second block ends at r
            int front = table.get(k)[l];
            int back = table.get(k)[tail];
            int top = Math.max(front, back);
            answers[q] = top < l;  // every link leaves the range
        }
        return answers;
    }
}
