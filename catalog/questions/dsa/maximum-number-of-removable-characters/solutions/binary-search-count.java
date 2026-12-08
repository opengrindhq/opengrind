class Solution {
    public int maximumRemovals(String s, String p, int[] removable) {
        int low = 0, high = removable.length;
        while (low < high) {
            int mid = (low + high + 1) / 2;
            boolean[] gone = new boolean[s.length()];
            for (int i = 0; i < mid; i++) gone[removable[i]] = true;
            int j = 0;
            for (int idx = 0; idx < s.length() && j < p.length(); idx++) {
                if (!gone[idx] && s.charAt(idx) == p.charAt(j)) j++;
            }
            if (j == p.length()) low = mid;
            else high = mid - 1;
        }
        return low;
    }
}
