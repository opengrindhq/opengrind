class Solution {
    public long calculateScore(String s) {
        boolean[] marked = new boolean[s.length()];
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            int letter = s.charAt(i) - 'a';
            int mirror = 25 - letter;
            int j = i - 1;
            while (j >= 0 && (marked[j] || s.charAt(j) - 'a' != mirror)) {
                j--;
            }
            if (j >= 0) {
                int distance = i - j;
                marked[i] = true;
                marked[j] = true;
                total += distance;
            }
        }
        return total;
    }
}
