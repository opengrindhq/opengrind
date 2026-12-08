class Solution {
    public String[] removeAnagrams(String[] words) {
        List<String> result = new ArrayList<>();
        String lastKey = null;
        for (String word : words) {
            char[] letters = word.toCharArray();
            Arrays.sort(letters);
            String key = new String(letters);
            if (!key.equals(lastKey)) {
                result.add(word);
                lastKey = key;
            }
        }
        return result.toArray(new String[0]);
    }
}
