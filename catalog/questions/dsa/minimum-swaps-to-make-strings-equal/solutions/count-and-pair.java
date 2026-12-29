class Solution {
    public int minimumSwap(String s1, String s2) {
        int xOverY = 0;
        int yOverX = 0;
        for (int i = 0; i < s1.length(); i++) {
            char top = s1.charAt(i);
            char bottom = s2.charAt(i);
            if (top == 'x' && bottom == 'y') {
                xOverY++;
            } else if (top == 'y' && bottom == 'x') {
                yOverX++;
            }
        }

        int total = xOverY + yOverX;
        if (total % 2 != 0) {
            return -1;
        }
        int pairSwaps = xOverY / 2 + yOverX / 2;
        int leftoverSwaps = 2 * (xOverY % 2);
        return pairSwaps + leftoverSwaps;
    }
}
