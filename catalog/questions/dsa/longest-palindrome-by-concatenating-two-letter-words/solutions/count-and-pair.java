class Solution {
    public int longestPalindrome(String[] words) {
        Map<String, Integer> counts = new HashMap<>();
        for (String w : words) {
            counts.merge(w, 1, Integer::sum);
        }
        int total = 0;
        boolean hasMiddle = false;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String w = entry.getKey();
            int c = entry.getValue();
            String r = new StringBuilder(w).reverse().toString();
            if (w.equals(r)) {
                total += (c / 2) * 4;
                if (c % 2 == 1) {
                    hasMiddle = true;
                }
            } else if (w.compareTo(r) < 0) {
                total += Math.min(c, counts.getOrDefault(r, 0)) * 4;
            }
        }
        return total + (hasMiddle ? 2 : 0);
    }
}
