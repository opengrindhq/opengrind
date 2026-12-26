class Solution {
    public long countKDistinct(String s, int k) {
        long atMostK = atMost(s, k);
        long fewer = atMost(s, k - 1);
        return atMostK - fewer;
    }

    private long atMost(String s, int limit) {
        if (limit <= 0) return 0;
        int[] counts = new int[128];
        int distinct = 0;
        int left = 0;
        long total = 0;
        for (int right = 0; right < s.length(); right++) {
            char c = s.charAt(right);
            if (counts[c]++ == 0) distinct++;
            while (distinct > limit) {
                char out = s.charAt(left);
                if (--counts[out] == 0) distinct--;
                left++;
            }
            int width = right - left + 1;  // every start from left to right fits
            total += width;
        }
        return total;
    }
}
