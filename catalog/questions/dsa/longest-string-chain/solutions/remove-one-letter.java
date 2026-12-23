class Solution {
    public int longestStrChain(String[] words) {
        String[] ordered = words.clone();
        Arrays.sort(ordered, Comparator.comparingInt(String::length));
        Map<String, Integer> best = new HashMap<>(); // word -> the longest chain that ends at it
        int answer = 0;
        for (String word : ordered) {
            List<String> shorter = new ArrayList<>();
            for (int i = 0; i < word.length(); i++) {
                shorter.add(word.substring(0, i) + word.substring(i + 1));
            }
            int top = 1; // the word alone
            for (String parent : shorter) {
                if (best.containsKey(parent)) {
                    top = Math.max(top, best.get(parent) + 1);
                }
            }
            int value = Math.max(best.getOrDefault(word, 0), top);
            best.put(word, value);
            answer = Math.max(answer, value);
        }
        return answer;
    }
}
