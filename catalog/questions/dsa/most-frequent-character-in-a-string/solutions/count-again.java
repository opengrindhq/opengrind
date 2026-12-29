class Solution {
    public char mostFrequentChar(String s) {
        int n = s.length();
        char best = s.charAt(0);
        int bestCount = 0;
        for (int i = 0; i < n; i++) {
            char letter = s.charAt(i);
            int count = 0;
            for (int j = 0; j < n; j++) {
                if (s.charAt(j) == letter) count++;
            }
            if (count > bestCount) { // a tie keeps the earlier character
                best = letter;
                bestCount = count;
            }
        }
        return best;
    }
}
