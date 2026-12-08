class Solution {
    public String firstLongestEvenWord(String text) {
        String best = "00";
        int bestLen = 0;
        for (String word : text.trim().split(" +")) {
            int n = word.length();
            if (n > 0 && n % 2 == 0 && n > bestLen) {
                best = word;
                bestLen = n;
            }
        }
        return best;
    }
}
