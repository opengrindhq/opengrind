class Solution {
    public int longestTwoDistinct(String s) {
        Map<Character, Integer> counts = new HashMap<>();
        int left = 0, best = 0;
        for (int right = 0; right < s.length(); right++) {
            counts.merge(s.charAt(right), 1, Integer::sum);
            while (counts.size() > 2) {
                char out = s.charAt(left);
                counts.merge(out, -1, Integer::sum);
                if (counts.get(out) == 0) counts.remove(out);
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
