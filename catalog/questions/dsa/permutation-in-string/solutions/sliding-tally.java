class Solution {
    public boolean checkInclusion(String s1, String s2) {
        int size = s1.length(), n = s2.length();
        if (size > n) return false;
        int[] need = new int[26];
        int[] have = new int[26];
        for (int i = 0; i < size; i++) need[s1.charAt(i) - 'a']++;
        for (int i = 0; i < n; i++) {
            have[s2.charAt(i) - 'a']++;
            if (i >= size) have[s2.charAt(i - size) - 'a']--;
            if (i >= size - 1 && Arrays.equals(have, need)) return true;
        }
        return false;
    }
}
