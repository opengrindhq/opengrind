class Solution {
    public boolean validUtf8(int[] data) {
        int owed = 0;
        for (int b : data) {
            if (owed == 0) {
                if ((b >> 7) == 0) {
                    continue;
                } else if ((b >> 5) == 0b110) {
                    owed = 1;
                } else if ((b >> 4) == 0b1110) {
                    owed = 2;
                } else if ((b >> 3) == 0b11110) {
                    owed = 3;
                } else {
                    return false;
                }
            } else {
                if ((b >> 6) != 0b10) {
                    return false;
                }
                owed--;
            }
        }
        return owed == 0;
    }
}
