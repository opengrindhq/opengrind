class Solution {
    public char mostFrequentChar(String s) {
        int[] counts = new int[128];
        for (char c : s.toCharArray()) counts[c]++;
        char best = s.charAt(0);
        for (char c : s.toCharArray()) {
            if (counts[c] > counts[best]) best = c;
        }
        return best;
    }
}
