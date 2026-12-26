class Solution {
    public int countPrefixSuffixPairs(String[] words) {
        int count = 0;
        for (int i = 0; i < words.length; i++) {
            for (int j = i + 1; j < words.length; j++) {
                String earlier = words[i];
                String later = words[j];
                boolean starts = later.startsWith(earlier);
                boolean ends = later.endsWith(earlier);
                if (starts && ends) count++;
            }
        }
        return count;
    }
}
