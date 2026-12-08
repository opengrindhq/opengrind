class Solution {
    public int[] findWordsContaining(String[] words, char x) {
        List<Integer> found = new ArrayList<>();
        for (int i = 0; i < words.length; i++) {
            if (words[i].indexOf(x) >= 0) found.add(i);
        }
        return found.stream().mapToInt(Integer::intValue).toArray();
    }
}
