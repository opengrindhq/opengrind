class Solution {
    public int kSimilarity(String s1, String s2) {
        if (s1.equals(s2)) return 0;
        int n = s1.length();
        Map<String, Integer> swaps = new HashMap<>(); // every string reached, with the fewest swaps that make it
        swaps.put(s1, 0);
        Deque<String> queue = new ArrayDeque<>();
        queue.add(s1);
        while (!queue.isEmpty()) {
            String cur = queue.poll();
            char[] letters = cur.toCharArray();
            for (int i = 0; i < n; i++) {
                for (int j = i + 1; j < n; j++) {
                    if (letters[i] == letters[j]) continue;
                    char held = letters[i];
                    letters[i] = letters[j];
                    letters[j] = held;
                    String nxt = new String(letters);
                    letters[j] = letters[i];
                    letters[i] = held;
                    if (nxt.equals(s2)) return swaps.get(cur) + 1;
                    if (!swaps.containsKey(nxt)) {
                        swaps.put(nxt, swaps.get(cur) + 1);
                        queue.add(nxt);
                    }
                }
            }
        }
        return -1;
    }
}
