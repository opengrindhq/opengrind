class Solution {
    private static final long MOD = 1000000007L;

    public int possibleStringCount(String word, int k) {
        // Each run may have been typed with 1 letter, 2 letters, and so on up to all it shows.
        List<String> texts = new ArrayList<>();
        texts.add("");
        for (int i = 0; i < word.length();) {
            int j = i;
            while (j < word.length() && word.charAt(j) == word.charAt(i)) j++;
            int length = j - i;
            String letter = String.valueOf(word.charAt(i));
            List<String> longer = new ArrayList<>();
            for (String start : texts) {
                for (int kept = 1; kept <= length; kept++) longer.add(start + letter.repeat(kept));
            }
            texts = longer;
            i = j;
        }
        long count = 0;
        for (String text : texts) {
            int letters = text.length();
            if (letters >= k) count++;
        }
        return (int) (count % MOD);
    }
}
