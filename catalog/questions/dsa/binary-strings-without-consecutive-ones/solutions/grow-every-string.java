import java.util.ArrayList;
import java.util.List;

class Solution {
    public int countBinaryStrings(int n) {
        final int MOD = 1_000_000_007;
        List<String> strings = List.of("0", "1");
        for (int length = 2; length <= n; length++) {
            List<String> withZero = new ArrayList<>();
            List<String> withOne = new ArrayList<>();
            for (String s : strings) {
                withZero.add(s + "0");
                if (s.endsWith("0")) withOne.add(s + "1");
            }
            strings = new ArrayList<>(withZero);
            strings.addAll(withOne);
        }
        return strings.size() % MOD;
    }
}
