class Solution {
    public boolean isAlienSorted(String[] words, String order) {
        int[] position = new int[26];
        for (int i = 0; i < 26; i++) {
            position[order.charAt(i) - 'a'] = i;
        }
        for (int w = 0; w + 1 < words.length; w++) {
            String a = words[w], b = words[w + 1];
            boolean decided = false;
            for (int k = 0; k < Math.min(a.length(), b.length()); k++) {
                int x = position[a.charAt(k) - 'a'], y = position[b.charAt(k) - 'a'];
                if (x != y) {
                    if (x > y) return false;
                    decided = true;
                    break;
                }
            }
            // No difference inside the shorter word: the longer one must not come first.
            if (!decided && a.length() > b.length()) return false;
        }
        return true;
    }
}
