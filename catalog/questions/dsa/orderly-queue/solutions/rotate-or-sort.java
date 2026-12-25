class Solution {
    public String orderlyQueue(String s, int k) {
        if (k >= 2) {
            // Every order of the letters can be reached, so take the smallest order.
            char[] letters = s.toCharArray();
            Arrays.sort(letters);
            return new String(letters);
        }
        String best = s;
        for (int i = 0; i < s.length(); i++) {
            // i moves send the first i letters to the back.
            String front = s.substring(0, i), rest = s.substring(i);
            String rotated = rest + front;
            if (rotated.compareTo(best) < 0) best = rotated;
        }
        return best;
    }
}
