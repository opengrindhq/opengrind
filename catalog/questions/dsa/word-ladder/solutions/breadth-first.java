class Solution {
    public int ladderLength(String beginWord, String endWord, String[] wordList) {
        Set<String> unvisited = new HashSet<>(Arrays.asList(wordList));
        if (!unvisited.contains(endWord)) return 0;
        unvisited.remove(beginWord);
        Deque<String> words = new ArrayDeque<>();
        Deque<Integer> counts = new ArrayDeque<>();
        words.add(beginWord);
        counts.add(1);
        while (!words.isEmpty()) {
            String word = words.poll();
            int steps = counts.poll();
            if (word.equals(endWord)) return steps;
            char[] letters = word.toCharArray();
            for (int i = 0; i < letters.length; i++) {
                char original = letters[i];
                for (char letter = 'a'; letter <= 'z'; letter++) {
                    letters[i] = letter;
                    String candidate = new String(letters);
                    if (unvisited.remove(candidate)) {
                        words.add(candidate);
                        counts.add(steps + 1);
                    }
                }
                letters[i] = original;
            }
        }
        return 0;
    }
}
