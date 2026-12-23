class Solution {
    public int[] sumPrefixScores(String[] words) {
        int[] answer = new int[words.length];
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            int total = 0;
            for (int length = 1; length <= word.length(); length++) {
                String prefix = word.substring(0, length);
                List<Integer> matches = new ArrayList<>();
                for (int i = 0; i < words.length; i++) {
                    if (words[i].startsWith(prefix)) {
                        matches.add(i);
                    }
                }
                int score = matches.size();
                total += score;
            }
            answer[w] = total;
        }
        return answer;
    }
}
