class Solution {
    // A string's count: how many copies of its smallest letter it has.
    private static int smallestFrequency(String s) {
        char smallest = s.charAt(0);
        for (int i = 1; i < s.length(); i++) {
            smallest = (char) Math.min(smallest, s.charAt(i));
        }
        int count = 0;
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == smallest) count++;
        }
        return count;
    }

    public int[] numSmallerByFrequency(String[] queries, String[] words) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int fQuery = smallestFrequency(queries[i]);
            int biggerWords = 0; // words whose count is strictly bigger than the query's
            for (String word : words) {
                int fWord = smallestFrequency(word);
                if (fWord > fQuery) {
                    biggerWords++;
                }
            }
            answer[i] = biggerWords;
        }
        return answer;
    }
}
