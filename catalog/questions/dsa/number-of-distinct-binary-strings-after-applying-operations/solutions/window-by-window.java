import java.util.*;

class Solution {
    private String flip(String text, int start, int k) {
        char[] letters = text.toCharArray();
        for (int j = start; j < start + k; j++) letters[j] = letters[j] == '0' ? '1' : '0';
        return new String(letters);
    }

    public int countReachable(String s, int k) {
        final int MOD = 1_000_000_007;
        int windows = s.length() - k + 1;
        List<String> reached = new ArrayList<>();
        reached.add(s);
        for (int start = 0; start < windows; start++) {
            // No flipped string is in the list already, so none needs a check.
            List<String> flipped = new ArrayList<>();
            for (String text : reached) flipped.add(flip(text, start, k));
            reached.addAll(flipped);
        }
        return reached.size() % MOD;
    }
}
