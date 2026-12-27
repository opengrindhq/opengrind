class Solution {
    public int[] findNumOfValidWords(String[] words, String[] puzzles) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (String word : words) {
            int mask = letterMask(word);
            int copies = counts.getOrDefault(mask, 0) + 1;
            counts.put(mask, copies);
        }
        int[] answer = new int[puzzles.length];
        for (int p = 0; p < puzzles.length; p++) {
            String puzzle = puzzles[p];
            int first = 1 << (puzzle.charAt(0) - 'a');
            int rest = letterMask(puzzle.substring(1));
            int total = 0;
            int sub = rest;
            while (true) {
                int candidate = sub | first;
                if (counts.containsKey(candidate)) {
                    int found = counts.get(candidate);
                    total += found;
                }
                if (sub == 0) break;
                sub = (sub - 1) & rest;
            }
            answer[p] = total;
        }
        return answer;
    }

    private int letterMask(String text) {
        int mask = 0;
        for (char ch : text.toCharArray()) {
            mask |= 1 << (ch - 'a');
        }
        return mask;
    }
}
