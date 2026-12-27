class Solution {
    public int sparseSearch(String[] words, String target) {
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            if (word.equals(target)) return i;
        }
        return -1;
    }
}
