class Solution {
    public int countEqualFreqSubstrings(String s) {
        HashSet<String> seen = new HashSet<>();
        int n = s.length();
        for (int start = 0; start < n; start++) {
            int[] counts = new int[10];
            for (int end = start; end < n; end++) {
                int digit = s.charAt(end) - '0';
                counts[digit]++;
                int common = 0;  // the count of the first digit present
                boolean balanced = true;
                for (int c : counts) {
                    if (c == 0) continue;  // digits not in the substring don't matter
                    if (common == 0) common = c;
                    else if (c != common) { balanced = false; break; }
                }
                if (balanced) {
                    String substring = s.substring(start, end + 1);
                    seen.add(substring);
                }
            }
        }
        return seen.size();
    }
}
