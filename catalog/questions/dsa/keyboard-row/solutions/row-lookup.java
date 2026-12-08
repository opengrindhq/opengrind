class Solution {
    public List<String> findWords(String[] words) {
        String[] rows = {"qwertyuiop", "asdfghjkl", "zxcvbnm"};
        int[] rowOf = new int[26];
        for (int r = 0; r < 3; r++) {
            for (char c : rows[r].toCharArray()) rowOf[c - 'a'] = r;
        }
        List<String> result = new ArrayList<>();
        for (String word : words) {
            String lower = word.toLowerCase();
            int first = rowOf[lower.charAt(0) - 'a'];
            boolean same = true;
            for (char c : lower.toCharArray()) {
                if (rowOf[c - 'a'] != first) {
                    same = false;
                    break;
                }
            }
            if (same) result.add(word);
        }
        return result;
    }
}
