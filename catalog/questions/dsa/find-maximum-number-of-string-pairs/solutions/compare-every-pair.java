class Solution {
    public int maximumNumberOfStringPairs(String[] words) {
        int pairs = 0;
        for (int i = 0; i < words.length - 1; i++) {
            for (int j = i + 1; j < words.length; j++) {
                String reverse = new StringBuilder(words[j]).reverse().toString();
                if (words[i].equals(reverse)) {
                    pairs++;
                }
            }
        }
        return pairs;
    }
}
