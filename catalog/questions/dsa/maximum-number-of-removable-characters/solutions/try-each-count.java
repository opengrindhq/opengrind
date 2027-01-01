class Solution {
    public int maximumRemovals(String s, String p, int[] removable) {
        for (int k = removable.length; k >= 0; k--) {
            boolean[] gone = new boolean[s.length()];
            for (int i = 0; i < k; i++) gone[removable[i]] = true;
            int j = 0;
            for (int idx = 0; idx < s.length() && j < p.length(); idx++) {
                if (!gone[idx] && s.charAt(idx) == p.charAt(j)) j++;
            }
            if (j == p.length()) return k;
        }
        return 0;
    }
}
