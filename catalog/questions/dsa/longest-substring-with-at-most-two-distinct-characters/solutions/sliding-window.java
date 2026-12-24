class Solution {
    public int longestTwoDistinct(String s) {
        Map<Character, Integer> counts = new HashMap<>();
        int left = 0;
        int best = 0;
        for (int right = 0; right < s.length(); right++) {
            char ch = s.charAt(right);
            counts.merge(ch, 1, Integer::sum);
            while (counts.size() > 2) {
                char out = s.charAt(left);
                counts.merge(out, -1, Integer::sum);
                if (counts.get(out) == 0) counts.remove(out);
                left++;
            }
            int length = right - left + 1;
            best = Math.max(best, length);
        }
        return best;
    }
}
