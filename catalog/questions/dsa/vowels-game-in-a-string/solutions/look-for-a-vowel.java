class Solution {
    public boolean doesAliceWin(String s) {
        for (char letter : s.toCharArray()) {
            if ("aeiou".indexOf(letter) >= 0) return true;
        }
        return false;
    }
}
