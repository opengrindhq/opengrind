import java.util.HashSet;
import java.util.Set;

class Solution {
    public int distinctSubsequences(String s) {
        final long MOD = 1_000_000_007L;
        Set<String> seen = new HashSet<>();
        seen.add(""); // start with the empty string, so a letter alone has something to be added to
        for (int i = 0; i < s.length(); i++) {
            char ch = s.charAt(i);
            Set<String> made = new HashSet<>();
            for (String t : seen) made.add(t + ch);
            seen.addAll(made); // a set keeps one copy of a string made twice
        }
        return (int) ((seen.size() - 1) % MOD);
    }
}
