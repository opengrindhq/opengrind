class Solution {
    public int countCharacters(String[] words, String chars) {
        int[] available = new int[26];
        for (char c : chars.toCharArray()) available[c - 'a']++;
        int total = 0;
        for (String word : words) {
            int[] needed = new int[26];
            for (char c : word.toCharArray()) needed[c - 'a']++;
            boolean spelled = true;
            for (int k = 0; k < 26; k++) {
                if (needed[k] > available[k]) {
                    spelled = false;
                    break;
                }
            }
            if (spelled) total += word.length();
        }
        return total;
    }
}
