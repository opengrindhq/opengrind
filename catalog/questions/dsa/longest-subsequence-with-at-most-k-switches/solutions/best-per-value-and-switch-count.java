class Solution {
    public int longestSubsequence(int[] nums, int k) {
        // best[value][j]: the longest subsequence so far that ends with this value and uses at most j switches.
        Map<Integer, int[]> best = new HashMap<>();
        // top[j] = {length1, value1, length2, value2}: the two best entries under two different values.
        int[][] top = new int[k + 1][];
        for (int j = 0; j <= k; j++) top[j] = new int[] {0, -1, 0, -1};
        int answer = 0;
        for (int x : nums) {
            int[] row = best.computeIfAbsent(x, key -> new int[k + 1]);
            int[] extended = new int[k + 1];
            for (int j = 0; j <= k; j++) {
                int length = row[j] + 1;
                if (j > 0) {
                    int[] entry = top[j - 1];
                    int other = entry[1] == x ? entry[2] : entry[0];
                    length = Math.max(length, other + 1);
                }
                extended[j] = length;
            }
            for (int j = 0; j <= k; j++) {
                if (extended[j] > row[j]) {
                    row[j] = extended[j];
                    insertTop(top[j], extended[j], x);
                }
            }
            answer = Math.max(answer, extended[k]);
        }
        return answer;
    }

    private void insertTop(int[] entry, int length, int value) {
        if (entry[1] == value) {
            entry[0] = length;
        } else if (entry[3] == value) {
            if (length > entry[0]) {
                entry[2] = entry[0];
                entry[3] = entry[1];
                entry[0] = length;
                entry[1] = value;
            } else {
                entry[2] = length;
                entry[3] = value;
            }
        } else if (length > entry[0]) {
            entry[2] = entry[0];
            entry[3] = entry[1];
            entry[0] = length;
            entry[1] = value;
        } else if (length > entry[2]) {
            entry[2] = length;
            entry[3] = value;
        }
    }
}
