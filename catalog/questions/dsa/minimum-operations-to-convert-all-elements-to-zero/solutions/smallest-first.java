class Solution {
    public int minOperations(int[] nums) {
        int[] row = nums.clone();
        int ops = 0;
        List<int[]> stretches = new ArrayList<>();
        stretches.add(new int[] {0, row.length - 1});
        for (int k = 0; k < stretches.size(); k++) { // the list grows as stretches are split
            int first = stretches.get(k)[0], last = stretches.get(k)[1];
            int low = row[first];
            for (int i = first; i <= last; i++) low = Math.min(low, row[i]);
            if (low > 0) ops++;
            int begin = first;
            for (int i = first; i <= last; i++) {
                if (row[i] == low) {
                    row[i] = 0;
                    if (begin < i) stretches.add(new int[] {begin, i - 1});
                    begin = i + 1;
                }
            }
            if (begin <= last) stretches.add(new int[] {begin, last});
        }
        return ops;
    }
}
