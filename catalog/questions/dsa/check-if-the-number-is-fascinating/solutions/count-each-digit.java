class Solution {
    public boolean isFascinating(int n) {
        String joined = "";
        for (int times = 1; times <= 3; times++) {
            int multiple = times * n;
            joined += multiple;
        }
        if (joined.length() != 9) {
            return false;
        }
        for (int digit = 1; digit <= 9; digit++) {
            int count = 0;
            for (char character : joined.toCharArray()) {
                if (character == '0' + digit) {
                    count++;
                }
            }
            if (count != 1) {
                return false;
            }
        }
        return true;
    }
}
