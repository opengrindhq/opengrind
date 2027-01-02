import java.util.HashSet;
import java.util.Set;

class Solution {
    private static final long MOD = 1_000_000_007L;

    // Turns order into the next one in counting order, or returns false after the last.
    private static boolean nextOrder(int[] order) {
        int i = order.length - 2;
        while (i >= 0 && order[i] > order[i + 1]) i--;
        if (i < 0) return false;
        int j = order.length - 1;
        while (order[j] < order[i]) j--;
        int held = order[i];
        order[i] = order[j];
        order[j] = held;
        for (int a = i + 1, b = order.length - 1; a < b; a++, b--) {
            held = order[a];
            order[a] = order[b];
            order[b] = held;
        }
        return true;
    }

    public int countSentenceAnagrams(String s) {
        long total = 1;
        for (String word : s.split(" ")) {
            Set<String> seen = new HashSet<>();
            int[] order = new int[word.length()];
            for (int i = 0; i < order.length; i++) order[i] = i;
            do {
                StringBuilder spelled = new StringBuilder();
                for (int i : order) spelled.append(word.charAt(i));
                seen.add(spelled.toString());
            } while (nextOrder(order));
            total = total * seen.size() % MOD;
        }
        return (int) total;
    }
}
