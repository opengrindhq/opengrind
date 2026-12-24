import java.util.*;

class Solution {
    public int numSimilarGroups(String[] strs) {
        // From each unvisited word, walk to every word one swap away that is in the list, and mark them all.
        Set<String> words = new HashSet<>(Arrays.asList(strs));
        Set<String> seen = new HashSet<>();
        int groups = 0;
        for (String start : strs) {
            if (seen.contains(start)) continue;
            groups++;
            seen.add(start);
            Deque<String> stack = new ArrayDeque<>();
            stack.push(start);
            while (!stack.isEmpty()) {
                String word = stack.pop();
                List<String> found = new ArrayList<>();  // the new friends this word leads to
                char[] letters = word.toCharArray();
                for (int i = 0; i < letters.length; i++) {
                    for (int j = i + 1; j < letters.length; j++) {
                        swap(letters, i, j);
                        String other = new String(letters);
                        if (words.contains(other) && seen.add(other)) {
                            found.add(other);
                        }
                        swap(letters, i, j);
                    }
                }
                for (String other : found) stack.push(other);
            }
        }
        return groups;
    }

    private static void swap(char[] letters, int i, int j) {
        char kept = letters[i];
        letters[i] = letters[j];
        letters[j] = kept;
    }
}
