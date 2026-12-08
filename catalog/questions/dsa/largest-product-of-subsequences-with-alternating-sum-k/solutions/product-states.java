import java.math.BigInteger;
import java.util.HashMap;
import java.util.Map;

class Solution {
    public int maxProduct(int[] nums, int k, int limit) {
        final int OFF = 1800;
        final int OVER = limit + 1;
        // key = parity * (limit + 2) + product; each value is a bitset of alternating sums (bit OFF + sum).
        Map<Integer, BigInteger> cur = new HashMap<>();
        for (int v : nums) {
            int start = v == 0 ? 0 : (v <= limit ? v : OVER);
            Map<Integer, BigInteger> ext = new HashMap<>();
            ext.put(key(1, start, limit), BigInteger.ONE.shiftLeft(OFF + v));
            for (Map.Entry<Integer, BigInteger> e : cur.entrySet()) {
                int par = e.getKey() / (limit + 2);
                int p = e.getKey() % (limit + 2);
                BigInteger bits = e.getValue();
                BigInteger moved = par == 0 ? bits.shiftLeft(v) : bits.shiftRight(v);
                ext.merge(key(1 - par, times(p, v, limit, OVER), limit), moved, BigInteger::or);
            }
            for (Map.Entry<Integer, BigInteger> e : ext.entrySet()) {
                cur.merge(e.getKey(), e.getValue(), BigInteger::or);
            }
        }
        int target = OFF + k;
        int best = -1;
        if (target >= 0 && target <= 2 * OFF) {
            for (Map.Entry<Integer, BigInteger> e : cur.entrySet()) {
                int p = e.getKey() % (limit + 2);
                if (p != OVER && e.getValue().testBit(target) && p > best) best = p;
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
