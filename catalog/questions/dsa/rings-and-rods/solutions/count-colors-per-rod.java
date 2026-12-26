class Solution {
    public int countPoints(String rings) {
        int[] seen = new int[10];
        for (int i = 0; i < rings.length(); i += 2) {
            char color = rings.charAt(i);
            int rod = rings.charAt(i + 1) - '0';
            int bit = color == 'R' ? 1 : (color == 'G' ? 2 : 4);
            seen[rod] |= bit;
        }
        // A record of 7 is 1 + 2 + 4: the rod has all three colors.
        int full = 0;
        for (int record : seen) {
            if (record == 7) full++;
        }
        return full;
    }
}
