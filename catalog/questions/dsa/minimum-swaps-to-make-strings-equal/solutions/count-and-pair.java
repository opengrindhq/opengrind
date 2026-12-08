class Solution {
    public int minimumSwap(String s1, String s2) {
        int xOverY = 0;
        int yOverX = 0;
        for (int i = 0; i < s1.length(); i++) {
            char a = s1.charAt(i);
            char b = s2.charAt(i);
            if (a == 'x' && b == 'y') {
                xOverY++;
            } else if (a == 'y' && b == 'x') {
                yOverX++;
            }
        }
        if ((xOverY + yOverX) % 2 != 0) {
            return -1;
        }
        return xOverY / 2 + yOverX / 2 + 2 * (xOverY % 2);
    }
}
