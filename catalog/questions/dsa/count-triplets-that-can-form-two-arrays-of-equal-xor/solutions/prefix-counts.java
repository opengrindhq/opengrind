class Solution {
    public int countTriplets(int[] arr) {
        int n = arr.length;
        // prefix[m] is the XOR of the first m values. Two segments have equal XOR
        // exactly when prefix[i] == prefix[k + 1].
        int[] prefix = new int[n + 1];
        for (int m = 0; m < n; m++) prefix[m + 1] = prefix[m] ^ arr[m];
        HashMap<Integer, Long> count = new HashMap<>();     // how many positions so far have each prefix value
        HashMap<Integer, Long> indexSum = new HashMap<>();  // the sum of those positions
        long answer = 0;
        for (int m = 0; m <= n; m++) {
            int v = prefix[m];
            if (count.containsKey(v)) {
                // Each earlier position i with this value pairs with m; j can be any of the m - i - 1 positions between.
                answer += count.get(v) * (m - 1) - indexSum.get(v);
            }
            count.merge(v, 1L, Long::sum);
            indexSum.merge(v, (long) m, Long::sum);
        }
        return (int) answer;
    }
}
