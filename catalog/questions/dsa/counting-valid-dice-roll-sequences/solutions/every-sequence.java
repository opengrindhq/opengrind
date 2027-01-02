import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countRollSequences(int n) {
        final int MOD = 1000000007;
        long total = 0;
        for (int first = 1; first <= 6; first++) {
            // every valid sequence that starts with first, each one written as a string of digits
            List<String> sequences = new ArrayList<>(List.of(String.valueOf(first)));
            for (int length = 2; length <= n; length++) {
                List<String> grown = new ArrayList<>();
                for (String rolls : sequences) {
                    int last = rolls.charAt(rolls.length() - 1) - '0';
                    String lastTwo = rolls.substring(Math.max(0, rolls.length() - 2));
                    for (int w = 1; w <= 6; w++) {
                        // the new roll w may not match either of the last two rolls
                        if (lastTwo.indexOf('0' + w) >= 0) continue;
                        if (coprime(last, w)) grown.add(rolls + w);
                    }
                }
                sequences = grown;
            }
            total += sequences.size();
        }
        return (int) (total % MOD);
    }

    private boolean coprime(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a == 1;
    }
}
