class Solution {
    public List<String> braceExpansion(String s) {
        List<String> words = new ArrayList<>();
        words.add("");
        int i = 0;
        while (i < s.length()) {
            if (s.charAt(i) == '{') {
                int end = s.indexOf('}', i);
                // Every word so far is extended by each option of the group.
                String[] options = s.substring(i + 1, end).split(",");
                List<String> next = new ArrayList<>();
                for (String word : words) {
                    for (String option : options) {
                        next.add(word + option);
                    }
                }
                words = next;
                i = end + 1;
            } else {
                List<String> next = new ArrayList<>();
                for (String word : words) {
                    next.add(word + s.charAt(i));
                }
                words = next;
                i++;
            }
        }
        Collections.sort(words);
        return words;
    }
}
