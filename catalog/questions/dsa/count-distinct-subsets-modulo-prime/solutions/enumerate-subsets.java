class Solution {
    public int countDistinctSubsets(int[] arr) {
        final long MOD = 1000000007L;
        // Only short lists can finish, so 62 bits are plenty.
        int n = Math.min(arr.length, 62);
        long choices = 1L << n;
        long count = 0;
        for (long mask = 0; mask < choices; mask++) {
            // Each bit of mask says whether that position is in the choice.
            List<Integer> chosen = new ArrayList<>();
            for (int i = 0; i < n; i++)
                if ((mask >> i & 1) == 1) chosen.add(i);
            List<Integer> values = new ArrayList<>();
            for (int i : chosen) values.add(arr[i]);
            if (new HashSet<>(values).size() == values.size()) count++;
        }
        return (int) (count % MOD);
    }
}
