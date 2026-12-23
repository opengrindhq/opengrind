class Solution {
    public boolean checkInclusion(String s1, String s2) {
        int size = s1.length(), n = s2.length();
        if (size > n) return false;
        int[] need = new int[26]; // how many of each letter s1 has
        int[] have = new int[26]; // how many of each letter the block has
        for (char ch : s1.toCharArray()) need[ch - 'a']++;
        for (int end = 0; end < n; end++) {
            int start = Math.max(0, end - size + 1);
            int length = end - start + 1; // shorter than size until the first block is full
            int entering = s2.charAt(end) - 'a';
            have[entering]++;
            if (end >= size) {
                int leaving = s2.charAt(end - size) - 'a';
                have[leaving]--;
            }
            if (length == size && Arrays.equals(have, need)) return true;
        }
        return false;
    }
}
