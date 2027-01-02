import java.util.*;

class Solution {
    public String findLexSmallestString(String s, int a, int b) {
        int n = s.length();
        List<String> found = new ArrayList<>();
        Set<String> seen = new HashSet<>();
        found.add(s);
        seen.add(s);
        String best = s;
        int front = 0;
        while (front < found.size()) {
            String cur = found.get(front);
            front++;
            if (cur.compareTo(best) < 0) best = cur;
            char[] digits = cur.toCharArray();
            for (int i = 1; i < n; i += 2) {
                digits[i] = (char) ('0' + (digits[i] - '0' + a) % 10);
            }
            String added = new String(digits);
            String turned = cur.substring(n - b) + cur.substring(0, n - b);
            for (String made : new String[] {added, turned}) {
                if (seen.add(made)) found.add(made);
            }
        }
        return best;
    }
}
