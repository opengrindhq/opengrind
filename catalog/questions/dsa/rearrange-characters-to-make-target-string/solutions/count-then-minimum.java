class Solution {
    public int rearrangeCharacters(String s, String target) {
        int[] supply = new int[26];
        int[] need = new int[26];
        for (char ch : s.toCharArray()) supply[ch - 'a']++;
        for (char ch : target.toCharArray()) need[ch - 'a']++;
        int best = s.length();
        for (int i = 0; i < 26; i++) {
            if (need[i] > 0) best = Math.min(best, supply[i] / need[i]);
        }
        return best;
    }
}
