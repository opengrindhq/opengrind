class Solution {
    public int minSteps(String s, String t) {
        int n = t.length();
        boolean[] used = new boolean[n];
        int kept = 0; // letters of t that have a partner in s
        for (int i = 0; i < s.length(); i++) {
            char letter = s.charAt(i);
            for (int j = 0; j < n; j++) {
                if (!used[j] && t.charAt(j) == letter) {
                    used[j] = true;
                    kept++;
                    break;
                }
            }
        }
        return n - kept; // each letter without a partner takes one step
    }
}
