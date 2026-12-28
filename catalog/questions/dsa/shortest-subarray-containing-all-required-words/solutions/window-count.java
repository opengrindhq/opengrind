class Solution {
    public int shortestCover(String[] words, String[] required) {
        Map<String, Integer> counts = new HashMap<>();
        int covered = 0, left = 0, best = -1;
        Set<String> need = new HashSet<>(Arrays.asList(required));
        for (int right = 0; right < words.length; right++) {
            String word = words[right];
            if (need.contains(word)) {
                int count = counts.getOrDefault(word, 0) + 1;
                counts.put(word, count);
                if (count == 1) covered++;
            }
            int length = right - left + 1;
            while (covered == need.size()) {
                if (best == -1 || length < best) best = length;
                String out = words[left];
                if (need.contains(out)) {
                    int count = counts.get(out) - 1;
                    counts.put(out, count);
                    if (count == 0) covered--;
                }
                left++;
                length--;
            }
        }
        return best;
    }
}
