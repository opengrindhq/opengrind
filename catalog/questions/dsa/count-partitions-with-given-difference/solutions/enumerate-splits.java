import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countPartitions(int[] arr, int diff) {
        final long MOD = 1000000007L;
        int n = arr.length;
        long count = 0;
        for (long mask = 0; mask < (1L << n); mask++) {
            // Bit i of mask says whether position i is in S1.
            List<Integer> first = new ArrayList<>();
            List<Integer> second = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if ((mask >> i & 1) == 1) first.add(arr[i]);
                else second.add(arr[i]);
            }
            int firstSum = 0, secondSum = 0;
            for (int value : first) firstSum += value;
            for (int value : second) secondSum += value;
            int gap = firstSum - secondSum;
            if (gap == diff) count++;
        }
        return (int) (count % MOD);
    }
}
