class Solution {
    public String orderlyQueue(String s, int k) {
        if (k >= 2) {
            char[] letters = s.toCharArray();
            Arrays.sort(letters);
            return new String(letters);
        }
        String best = s;
        for (int i = 1; i < s.length(); i++) {
            String rotated = s.substring(i) + s.substring(0, i);
            if (rotated.compareTo(best) < 0) best = rotated;
        }
        return best;
    }
}
