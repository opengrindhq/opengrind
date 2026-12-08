class Solution {
    public int longestStrChain(String[] words) {
        String[] ordered = words.clone();
        Arrays.sort(ordered, Comparator.comparingInt(String::length));
        Map<String, Integer> best = new HashMap<>();
        int answer = 0;
        for (String word : ordered) {
            int top = 1;
            for (int i = 0; i < word.length(); i++) {
                Integer shorter = best.get(word.substring(0, i) + word.substring(i + 1));
                if (shorter != null) {
                    top = Math.max(top, shorter + 1);
                }
            }
            int value = Math.max(best.getOrDefault(word, 0), top);
            best.put(word, value);
            answer = Math.max(answer, value);
        }
        return answer;
    }
}
