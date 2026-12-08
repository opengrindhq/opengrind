class Solution {
    public int countPoints(String rings) {
        int[] seen = new int[10];
        for (int i = 0; i < rings.length(); i += 2) {
            char color = rings.charAt(i);
            int bit = color == 'R' ? 1 : (color == 'G' ? 2 : 4);
            seen[rings.charAt(i + 1) - '0'] |= bit;
        }
        // A rod with all three colors has all three bits set: 1 | 2 | 4 = 7.
        int full = 0;
        for (int mask : seen) {
            if (mask == 7) full++;
        }
        return full;
    }
}
