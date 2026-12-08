class Solution {
    public int shortestCover(String[] words, String[] required) {
        Set<String> need = new HashSet<>(Arrays.asList(required));
        Map<String, Integer> counts = new HashMap<>();
        int covered = 0, left = 0, best = -1;
        for (int right = 0; right < words.length; right++) {
            String w = words[right];
            if (need.contains(w)) {
                int c = counts.getOrDefault(w, 0) + 1;
                counts.put(w, c);
                if (c == 1) covered++;
            }
            while (covered == need.size()) {
                int length = right - left + 1;
                if (best == -1 || length < best) best = length;
                String out = words[left];
                if (need.contains(out)) {
                    int c = counts.get(out) - 1;
                    counts.put(out, c);
                    if (c == 0) covered--;
                }
                left++;
            }
        }
        return best;
    }
}
