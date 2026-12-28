import java.util.HashSet;
import java.util.Set;

class Solution {
    public int countGoodSubsequences(String binary) {
        final long MOD = 1_000_000_007L;
        Set<String> seen = new HashSet<>(); // different good strings that start with 1
        int loneZero = 0; // becomes 1 once a 0 is read: the single string 0 is good too
        for (int i = 0; i < binary.length(); i++) {
            char ch = binary.charAt(i);
            if (ch == '0') loneZero = 1;
            Set<String> made = new HashSet<>();
            for (String s : seen) made.add(s + ch);
            if (ch == '1') made.add(String.valueOf(ch)); // only a 1 can start a new string
            seen.addAll(made); // a set keeps one copy of a string made twice
        }
        return (int) (((long) seen.size() + loneZero) % MOD);
    }
}
