class Solution {
    // How many copies of the smallest letter the string has.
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
        // tally[k] is how many words have exactly k copies of their smallest letter. Strings are at most 10 long.
        int[] tally = new int[12];
        int[] bigger = new int[12];
        for (String w : words) {
            tally[smallestFrequency(w)]++;
        }
        // bigger[k] is how many words have a count greater than k.
        for (int k = 10; k >= 0; k--) {
            bigger[k] = bigger[k + 1] + tally[k + 1];
        }
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            answer[i] = bigger[smallestFrequency(queries[i])];
        }
        return answer;
    }
}
