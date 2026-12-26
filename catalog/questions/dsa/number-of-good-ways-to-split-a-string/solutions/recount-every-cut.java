import java.util.HashSet;
import java.util.Set;

class Solution {
    public int numSplits(String s) {
        int n = s.length();
        int good = 0;
        for (int i = 1; i < n; i++) {
            // The cut before position i leaves s[0..i-1] on the left and s[i..n-1] on the right.
            Set<Character> left = new HashSet<>();
            Set<Character> right = new HashSet<>();
            for (int j = 0; j < i; j++) left.add(s.charAt(j));
            for (int j = i; j < n; j++) right.add(s.charAt(j));
            if (left.size() == right.size()) good++;
        }
        return good;
    }
}
