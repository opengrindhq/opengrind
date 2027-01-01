class Solution {
    public int minOperations(String s, char[] letters, int k) {
        int n = s.length(), total = 0;
        for (int r = 0; r < k; r++) {
            StringBuilder group = new StringBuilder();
            for (int i = r; i < n; i += k) group.append(s.charAt(i));
            int best = group.length();
            for (char c : letters) {
                int changes = 0;
                for (int j = 0; j < group.length(); j++)
                    if (group.charAt(j) != c) changes++;
                best = Math.min(best, changes);
            }
            total += best;
        }
        return total;
    }
}
