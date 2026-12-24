import java.util.Arrays;

class Solution {
    public boolean isAlienSorted(String[] words, String order) {
        int[] position = new int[26];
        for (int i = 0; i < 26; i++) {
            position[order.charAt(i) - 'a'] = i;
        }
        int[][] keys = new int[words.length][];
        for (int i = 0; i < words.length; i++) {
            keys[i] = new int[words[i].length()];
            for (int k = 0; k < words[i].length(); k++) {
                keys[i][k] = position[words[i].charAt(k) - 'a'];
            }
        }
        for (int i = 0; i < keys.length; i++) {
            for (int j = i + 1; j < keys.length; j++) {
                // Arrays.compare goes place by place, and a shorter prefix comes first.
                if (Arrays.compare(keys[i], keys[j]) > 0) return false;
            }
        }
        return true;
    }
}
