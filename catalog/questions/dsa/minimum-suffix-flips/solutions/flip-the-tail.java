import java.util.Arrays;

class Solution {
    public int minFlips(String target) {
        int n = target.length();
        char[] s = new char[n];
        Arrays.fill(s, '0');
        int flips = 0;
        for (int i = 0; i < n; i++) {
            if (s[i] != target.charAt(i)) {
                // Bits before i are right already, so only a flip starting at i can fix this one.
                for (int j = i; j < n; j++) {
                    s[j] = s[j] == '0' ? '1' : '0';
                }
                flips++;
            }
        }
        return flips;
    }
}
