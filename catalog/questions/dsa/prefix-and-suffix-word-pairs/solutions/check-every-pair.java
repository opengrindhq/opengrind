class Solution {
    public long countPrefixSuffixPairs(String[] words) {
        long total = 0;
        for (int i = 0; i < words.length - 1; i++) {
            for (int j = i + 1; j < words.length; j++) {
                String earlier = words[i], later = words[j];
                // Where the earlier word would begin if it ended the later one. Below 0, it doesn't fit.
                int tail = later.length() - earlier.length();
                boolean starts = later.startsWith(earlier);
                boolean ends = later.endsWith(earlier);
                if (starts && ends) total++;
            }
        }
        return total;
    }
}
