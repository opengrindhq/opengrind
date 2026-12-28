class Solution {
    public int minimizeConcatenatedLength(String[] words) {
        List<String> strings = new ArrayList<>();
        strings.add(words[0]);
        for (int i = 1; i < words.length; i++) {
            String word = words[i];
            List<String> grown = new ArrayList<>();
            for (String s : strings) {
                grown.add(join(s, word)); // the word goes on the right
                grown.add(join(word, s)); // the word goes on the left
            }
            strings = grown;
        }
        int shortest = Integer.MAX_VALUE;
        for (String s : strings) shortest = Math.min(shortest, s.length());
        return shortest;
    }

    // The two touching letters become one when they match.
    private String join(String x, String y) {
        return x.charAt(x.length() - 1) == y.charAt(0) ? x + y.substring(1) : x + y;
    }
}
