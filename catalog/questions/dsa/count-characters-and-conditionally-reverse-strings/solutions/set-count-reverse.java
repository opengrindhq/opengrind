class Solution {
    public String[] reverseOddCounts(String[] words, char[] chars) {
        Set<Character> wanted = new HashSet<>();
        for (char c : chars) wanted.add(c);
        String[] result = new String[words.length];
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            int count = 0;
            for (char letter : word.toCharArray()) {
                boolean found = wanted.contains(letter);
                if (found) count++;
            }
            result[i] = count % 2 == 1 ? new StringBuilder(word).reverse().toString() : word;
        }
        return result;
    }
}
