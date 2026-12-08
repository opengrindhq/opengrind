class Solution {
    public boolean queryString(String s, int n) {
        int longest = 0;
        while ((1L << longest) <= n) longest++;
        Set<Long> found = new HashSet<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) != '1') continue;
            long value = 0;
            for (int j = i; j < s.length() && j - i < longest; j++) {
                value = value * 2 + (s.charAt(j) - '0');
                if (value > n) break;
                found.add(value);
            }
        }
        return found.size() == n;
    }
}
