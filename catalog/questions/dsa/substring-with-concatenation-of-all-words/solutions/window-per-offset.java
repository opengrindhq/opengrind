class Solution {
    public List<Integer> findSubstring(String s, String[] words) {
        int k = words[0].length();
        int m = words.length;
        int n = s.length();
        Map<String, Integer> want = new HashMap<>();
        for (String w : words) want.merge(w, 1, Integer::sum);
        List<Integer> result = new ArrayList<>();
        for (int offset = 0; offset < k; offset++) {
            Map<String, Integer> seen = new HashMap<>();
            int left = offset, count = 0;
            for (int right = offset; right + k <= n; right += k) {
                String piece = s.substring(right, right + k);
                if (!want.containsKey(piece)) {
                    seen.clear();
                    count = 0;
                    left = right + k;
                    continue;
                }
                seen.merge(piece, 1, Integer::sum);
                count++;
                while (seen.get(piece) > want.get(piece)) {
                    seen.merge(s.substring(left, left + k), -1, Integer::sum);
                    count--;
                    left += k;
                }
                if (count == m) {
                    result.add(left);
                    seen.merge(s.substring(left, left + k), -1, Integer::sum);
                    count--;
                    left += k;
                }
            }
        }
        return result;
    }
}
