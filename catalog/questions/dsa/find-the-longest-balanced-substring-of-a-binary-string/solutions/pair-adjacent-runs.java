class Solution {
    public int findTheLongestBalancedSubstring(String s) {
        List<Character> chars = new ArrayList<>();
        List<Integer> lengths = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            int last = chars.size() - 1;
            if (last >= 0 && chars.get(last) == ch) {
                lengths.set(last, lengths.get(last) + 1);
            } else {
                chars.add(ch);
                lengths.add(1);
            }
        }
        int best = 0;
        for (int i = 0; i + 1 < chars.size(); i++) {
            if (chars.get(i) == '0' && chars.get(i + 1) == '1') {
                best = Math.max(best, 2 * Math.min(lengths.get(i), lengths.get(i + 1)));
            }
        }
        return best;
    }
}
