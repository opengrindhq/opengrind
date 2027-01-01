class Solution {
    public int[] longestCommonPrefix(String[] words, int k) {
        int[] answer = new int[words.length];
        for (int w = 0; w < words.length; w++) {
            Map<String, Integer> shared = new HashMap<>(); // each prefix, with how many of the remaining words start with it
            int longest = 0;
            for (int other = 0; other < words.length; other++) {
                if (other == w) continue;
                String word = words[other];
                for (int end = 1; end <= word.length(); end++) {
                    String prefix = word.substring(0, end);
                    shared.merge(prefix, 1, Integer::sum);
                    if (shared.get(prefix) >= k) longest = Math.max(longest, end);
                }
            }
            answer[w] = longest;
        }
        return answer;
    }
}
