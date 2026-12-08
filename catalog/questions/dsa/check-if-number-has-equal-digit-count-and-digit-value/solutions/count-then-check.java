class Solution {
    public boolean digitCount(String num) {
        int[] counts = new int[10];
        for (char ch : num.toCharArray()) {
            counts[ch - '0']++;
        }
        for (int i = 0; i < num.length(); i++) {
            if (counts[i] != num.charAt(i) - '0') {
                return false;
            }
        }
        return true;
    }
}
