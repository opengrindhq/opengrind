class Solution {
    public boolean canConstruct(String ransomNote, String magazine) {
        int[] available = new int[26]; // how many of each letter are left, a to z
        for (int i = 0; i < magazine.length(); i++) {
            char letter = magazine.charAt(i);
            available[letter - 'a']++;
        }
        for (int i = 0; i < ransomNote.length(); i++) {
            char letter = ransomNote.charAt(i);
            if (available[letter - 'a'] == 0) {
                return false; // every copy is used, or there never was one
            }
            available[letter - 'a']--;
        }
        return true;
    }
}
