class Solution {
    public int longestPalindrome(String[] words) {
        Map<String, Integer> counts = new HashMap<>();
        for (String w : words) {
            counts.merge(w, 1, Integer::sum);
        }
        int total = 0;
        boolean hasMiddle = false;
        for (Map.Entry<String, Integer> entry : counts.entrySet()) {
            String word = entry.getKey();
            int copies = entry.getValue();
            String reverse = new StringBuilder(word).reverse().toString();
            int reverseCopies = counts.getOrDefault(reverse, 0);
            int pairs = 0;
            int spare = 0; // 1 when a copy is left that could stand in the middle
            if (word.equals(reverse)) {
                pairs = copies / 2;
                spare = copies % 2;
            } else if (word.compareTo(reverse) < 0) { // count each pair at one of its two words only
                pairs = Math.min(copies, reverseCopies);
            }
            total += pairs * 4;
            if (spare == 1) {
                hasMiddle = true;
            }
        }
        return total + (hasMiddle ? 2 : 0);
    }
}
