class Solution {
    public int countCharacters(String[] words, String chars) {
        int total = 0;
        for (String word : words) {
            StringBuilder pool = new StringBuilder(chars); // every word starts with all the letters again
            boolean spelled = true;
            for (int i = 0; i < word.length(); i++) {
                String letter = word.substring(i, i + 1);
                int place = pool.indexOf(letter);
                if (place != -1) {
                    pool.deleteCharAt(place); // used: it can't serve this word twice
                } else {
                    spelled = false; // no copy of this letter is left
                    break;
                }
            }
            if (spelled) total += word.length();
        }
        return total;
    }
}
