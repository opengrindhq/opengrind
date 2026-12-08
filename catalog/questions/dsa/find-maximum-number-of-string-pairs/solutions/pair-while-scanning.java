class Solution {
    public int maximumNumberOfStringPairs(String[] words) {
        Set<String> waiting = new HashSet<>();
        int pairs = 0;
        for (String word : words) {
            String reverse = new StringBuilder(word).reverse().toString();
            if (waiting.remove(reverse)) {
                pairs++;
            } else {
                waiting.add(word);
            }
        }
        return pairs;
    }
}
