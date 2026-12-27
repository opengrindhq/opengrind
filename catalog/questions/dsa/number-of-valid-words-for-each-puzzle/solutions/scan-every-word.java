class Solution {
    public int[] findNumOfValidWords(String[] words, String[] puzzles) {
        int[] answer = new int[puzzles.length];
        for (int p = 0; p < puzzles.length; p++) {
            char first = puzzles[p].charAt(0);
            Set<Character> allowed = lettersOf(puzzles[p]);
            int count = 0;
            for (String word : words) {
                Set<Character> letters = lettersOf(word);
                Set<Character> extra = new HashSet<>(letters);
                extra.removeAll(allowed);
                boolean hasFirst = letters.contains(first);
                if (hasFirst && extra.isEmpty()) count++;
            }
            answer[p] = count;
        }
        return answer;
    }

    private Set<Character> lettersOf(String text) {
        Set<Character> letters = new HashSet<>();
        for (char ch : text.toCharArray()) letters.add(ch);
        return letters;
    }
}
