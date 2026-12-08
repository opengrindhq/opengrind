class Solution {
    public long countKDistinct(String s, int k) {
        return atMost(s, k) - atMost(s, k - 1);
    }

    private long atMost(String s, int k) {
        if (k <= 0) return 0;
        int[] counts = new int[128];
        int distinct = 0;
        int left = 0;
        long total = 0;
        for (int right = 0; right < s.length(); right++) {
            char c = s.charAt(right);
            if (counts[c]++ == 0) distinct++;
            while (distinct > k) {
                char out = s.charAt(left);
                if (--counts[out] == 0) distinct--;
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }
}
