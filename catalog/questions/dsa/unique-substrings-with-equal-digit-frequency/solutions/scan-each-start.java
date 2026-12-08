class Solution {
    public int countEqualFreqSubstrings(String s) {
        HashSet<String> seen = new HashSet<>();
        int n = s.length();
        for (int i = 0; i < n; i++) {
            int[] counts = new int[10];
            for (int j = i; j < n; j++) {
                counts[s.charAt(j) - '0']++;
                int common = 0;
                boolean balanced = true;
                for (int c : counts) {
                    if (c == 0) continue;
                    if (common == 0) common = c;
                    else if (c != common) { balanced = false; break; }
                }
                if (balanced) seen.add(s.substring(i, j + 1));
            }
        }
        return seen.size();
    }
}
