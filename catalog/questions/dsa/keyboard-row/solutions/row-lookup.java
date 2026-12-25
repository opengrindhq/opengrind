class Solution {
    public List<String> findWords(String[] words) {
        String[] rows = {"qwertyuiop", "asdfghjkl", "zxcvbnm"};
        int[] rowOf = new int[26];
        for (int number = 0; number < 3; number++) {
            for (char letter : rows[number].toCharArray()) rowOf[letter - 'a'] = number;
        }

        List<String> result = new ArrayList<>();
        for (String word : words) {
            String lower = word.toLowerCase(Locale.ROOT);
            int first = rowOf[lower.charAt(0) - 'a'];
            boolean same = true;
            for (int i = 0; i < lower.length(); i++) {
                if (rowOf[lower.charAt(i) - 'a'] != first) {
                    same = false;
                    break;
                }
            }
            if (same) result.add(word);
        }
        return result;
    }
}
