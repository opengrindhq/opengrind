class Solution {
    public int countTriplets(int[] arr) {
        int n = arr.length;
        // prefix[m] is the XOR of the first m values, the running XOR at cut m.
        // Two parts have equal XOR exactly when prefix[i] == prefix[k + 1].
        int[] prefix = new int[n + 1];
        for (int m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
        HashMap<Integer, Long> count = new HashMap<>();     // how many cuts so far have each running XOR
        HashMap<Integer, Long> indexSum = new HashMap<>();  // the sum of those cuts
        long answer = 0;
        for (int m = 0; m <= n; m++) {
            int v = prefix[m];
            long starts = count.getOrDefault(v, 0L);
            long startSum = indexSum.getOrDefault(v, 0L);
            // A start at cut i leaves the middle cuts i + 1 to m - 1, which is last - i of them.
            long last = m - 1;
            long added = starts * last - startSum;
            answer += added;
            count.put(v, starts + 1);
            indexSum.put(v, startSum + m);
        }
        return (int) answer;
    }
}
