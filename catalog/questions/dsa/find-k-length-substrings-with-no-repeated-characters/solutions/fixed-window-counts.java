class Solution {
    public int countDistinctKSubstrings(String s, int k) {
        Map<Character, Integer> counts = new HashMap<>();
        int total = 0;
        for (int right = 0; right < s.length(); right++) {
            char ch = s.charAt(right);
            counts.merge(ch, 1, Integer::sum);
            if (right >= k) {
                char out = s.charAt(right - k);
                if (counts.merge(out, -1, Integer::sum) == 0) counts.remove(out);
            }
            if (right >= k - 1 && counts.size() == k) total++;
        }
        return total;
    }
}
