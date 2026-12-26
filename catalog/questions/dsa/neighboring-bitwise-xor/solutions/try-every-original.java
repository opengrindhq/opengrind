import java.util.Arrays;

class Solution {
    public boolean doesValidArrayExist(int[] derived) {
        int n = derived.length;
        int[] bits = new int[n];
        int[] made = new int[n];
        while (true) {
            // What this original gives. The last bit is paired with the first.
            for (int i = 0; i < n; i++) made[i] = bits[i] ^ bits[(i + 1) % n];
            if (Arrays.equals(made, derived)) return true;
            // Move to the next original, counting up in binary.
            int last = n - 1;
            while (last >= 0 && bits[last] == 1) bits[last--] = 0;
            if (last < 0) return false;
            bits[last] = 1;
        }
    }
}
