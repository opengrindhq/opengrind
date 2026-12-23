class Solution {
    public boolean canConstruct(String ransomNote, String magazine) {
        StringBuilder available = new StringBuilder(magazine); // the letters nobody has used yet
        for (int i = 0; i < ransomNote.length(); i++) {
            String letter = ransomNote.substring(i, i + 1);
            int place = available.indexOf(letter);
            if (place == -1) {
                return false; // no copy of this letter is left
            }
            available.deleteCharAt(place); // used: it can't serve another letter
        }
        return true;
    }
}
