import java.math.BigInteger;
import java.util.HashMap;
import java.util.Map;

class Solution {
    public int maxProduct(int[] nums, int k, int limit) {
        int OFF = 0; // every alternating sum lies between -OFF and OFF
        for (int v : nums) OFF += v;
        final int OVER = limit + 1;
        // key = parity * (limit + 2) + product; each value is a bitset of alternating sums (bit OFF + sum).
        Map<Integer, BigInteger> cur = new HashMap<>();
        for (int v : nums) {
            int start = times(1, v, limit, OVER);
            Map<Integer, BigInteger> ext = new HashMap<>();
            ext.put(key(1, start, limit), BigInteger.ONE.shiftLeft(OFF + v));
            for (Map.Entry<Integer, BigInteger> e : cur.entrySet()) {
                int par = e.getKey() / (limit + 2);
                int p = e.getKey() % (limit + 2);
                BigInteger bits = e.getValue();
                BigInteger moved = par == 0 ? bits.shiftLeft(v) : bits.shiftRight(v);
                int grown = times(p, v, limit, OVER);
                ext.merge(key(1 - par, grown, limit), moved, BigInteger::or);
            }
            for (Map.Entry<Integer, BigInteger> e : ext.entrySet()) {
                cur.merge(e.getKey(), e.getValue(), BigInteger::or);
            }
        }
        int target = OFF + k;
        int best = -1;
        if (target >= 0 && target <= 2 * OFF) {
            for (Map.Entry<Integer, BigInteger> e : cur.entrySet()) {
                int product = e.getKey() % (limit + 2);
                if (product != OVER && e.getValue().testBit(target)) {
                    int found = product;
                    best = Math.max(best, found);
                }
            }
        }
        return best;
    }

    private static int key(int par, int p, int limit) {
        return par * (limit + 2) + p;
    }

    private static int times(int p, int v, int limit, int OVER) {
        if (v == 0 || p == 0) return 0;
        if (p == OVER || (long) p * v > limit) return OVER;
        return p * v;
    }
}
