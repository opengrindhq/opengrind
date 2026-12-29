class Solution {
    public boolean validWordSquare(String[] words) {
        int n = words.length;
        for (int k = 0; k < n; k++) {
            String row = words[k];
            StringBuilder column = new StringBuilder();
            for (String word : words) {
                if (k < word.length()) column.append(word.charAt(k));
            }
            if (!column.toString().equals(row)) return false;
        }
        return true;
    }
}
