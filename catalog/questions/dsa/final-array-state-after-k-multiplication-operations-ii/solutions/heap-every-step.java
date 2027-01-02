import java.math.BigInteger;
import java.util.*;

class Solution {
    private record Entry(BigInteger value, int index) {}

    public int[] getFinalState(int[] nums, int k, int multiplier) {
        final BigInteger MOD = BigInteger.valueOf(1_000_000_007L);
        final BigInteger factor = BigInteger.valueOf(multiplier);
        int n = nums.length;
        BigInteger[] vals = new BigInteger[n]; // full-size values soon pass 64 bits
        PriorityQueue<Entry> heap = new PriorityQueue<>((a, b) -> {
            int byValue = a.value().compareTo(b.value());
            return byValue != 0 ? byValue : Integer.compare(a.index(), b.index());
        });
        for (int i = 0; i < n; i++) {
            vals[i] = BigInteger.valueOf(nums[i]);
            heap.add(new Entry(vals[i], i));
        }
        for (int step = 1; step <= k; step++) {
            Entry top = heap.poll();
            int i = top.index();
            BigInteger grown = top.value().multiply(factor); // kept at full size, so the next comparison is right
            vals[i] = grown;
            heap.add(new Entry(grown, i));
        }
        int[] result = new int[n];
        for (int i = 0; i < n; i++) result[i] = vals[i].mod(MOD).intValue();
        return result;
    }
}
