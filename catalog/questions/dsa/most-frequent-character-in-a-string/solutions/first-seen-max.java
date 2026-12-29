class Solution {
    public char mostFrequentChar(String s) {
        int[] counts = new int[128];
        for (int i = 0; i < s.length(); i++) counts[s.charAt(i)]++;
        char best = s.charAt(0);
        for (int i = 0; i < s.length(); i++) {
            char c = s.charAt(i);
            if (counts[c] > counts[best]) best = c;
        }
        return best;
    }
}
