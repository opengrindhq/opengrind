class Solution {
    public boolean canConstruct(String ransomNote, String magazine) {
        int[] available = new int[26];
        for (char c : magazine.toCharArray()) available[c - 'a']++;
        for (char c : ransomNote.toCharArray()) {
            if (--available[c - 'a'] < 0) return false;
        }
        return true;
    }
}
