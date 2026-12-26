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
        // tally[k] is how many words have count k. Strings are at most 10 long; slot 11 stays 0.
        int[] tally = new int[12];
        for (String word : words) {
            int fWord = smallestFrequency(word);
            tally[fWord]++;
        }
        // bigger[k] is how many words have a count greater than k.
        int[] bigger = new int[12];
        for (int k = 10; k >= 0; k--) {
            int above = k + 1;
            bigger[k] = bigger[above] + tally[above];
        }
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int fQuery = smallestFrequency(queries[i]);
            answer[i] = bigger[fQuery];
        }
        return answer;
    }
}
