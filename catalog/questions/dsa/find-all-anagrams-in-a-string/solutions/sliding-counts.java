class Solution {
    public int[] findAnagrams(String s, String p) {
        int n = s.length(), m = p.length();
        if (m > n) return new int[0];
        int[] need = new int[26];
        int[] have = new int[26];
        for (char c : p.toCharArray()) need[c - 'a']++;
        int[] found = new int[n];
        int count = 0;
        for (int i = 0; i < n; i++) {
            have[s.charAt(i) - 'a']++;
            if (i >= m) have[s.charAt(i - m) - 'a']--;
            if (i >= m - 1 && Arrays.equals(have, need)) {
                found[count++] = i - m + 1;
            }
        }
        return Arrays.copyOf(found, count);
    }
}
