class Solution {
    public int longestExactDistinct(String s, int k) {
        Map<Character, Integer> counts = new HashMap<>();
        int left = 0, best = 0;
        for (int right = 0; right < s.length(); right++) {
            char ch = s.charAt(right);
            counts.merge(ch, 1, Integer::sum);
            while (counts.size() > k) {
                char out = s.charAt(left);
                if (counts.merge(out, -1, Integer::sum) == 0) counts.remove(out);
                left++;
            }
            int length = right - left + 1;
            if (counts.size() == k) best = Math.max(best, length);
        }
        return best;
    }
}
