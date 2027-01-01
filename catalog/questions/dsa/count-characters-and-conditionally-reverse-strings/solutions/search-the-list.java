class Solution {
    public String[] reverseOddCounts(String[] words, char[] chars) {
        String[] result = new String[words.length];
        for (int w = 0; w < words.length; w++) {
            String word = words[w];
            int count = 0;
            for (char letter : word.toCharArray()) {
                boolean found = false;
                for (int i = 0; i < chars.length; i++) {
                    if (chars[i] == letter) {
                        found = true;
                        break;
                    }
                }
                if (found) count++;
            }
            result[w] = count % 2 == 1 ? new StringBuilder(word).reverse().toString() : word;
        }
        return result;
    }
}
