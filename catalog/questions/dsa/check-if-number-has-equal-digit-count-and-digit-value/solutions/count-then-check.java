class Solution {
    public boolean digitCount(String num) {
        int[] counts = new int[10];
        for (int j = 0; j < num.length(); j++) {
            int digit = num.charAt(j) - '0';
            counts[digit]++;
        }
        for (int i = 0; i < num.length(); i++) {
            int need = num.charAt(i) - '0';
            int count = counts[i];
            if (count != need) {
                return false;
            }
        }
        return true;
    }
}
