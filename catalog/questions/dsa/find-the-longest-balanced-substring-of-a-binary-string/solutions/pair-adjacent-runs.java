class Solution {
    public int findTheLongestBalancedSubstring(String s) {
        // The blocks of equal characters: each one's character, and its length.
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
            char leftCh = chars.get(i);
            char rightCh = chars.get(i + 1);
            if (leftCh == '0' && rightCh == '1') {
                int shorter = Math.min(lengths.get(i), lengths.get(i + 1));
                best = Math.max(best, 2 * shorter);
            }
        }
        return best;
    }
}
