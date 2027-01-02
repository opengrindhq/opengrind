class Solution {
    public long shiftDistance(String s, String t, int[] nextCost, int[] previousCost) {
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            int a = s.charAt(i) - 'a';
            int b = t.charAt(i) - 'a';
            int ahead = (b - a + 26) % 26;  // shifts needed going forward
            int back = (a - b + 26) % 26;   // shifts needed going backward
            long forward = 0;
            for (int step = 0; step < ahead; step++) {
                int up = (a + step) % 26;  // the letter this shift leaves
                forward += nextCost[up];
            }
            long backward = 0;
            for (int step = 0; step < back; step++) {
                int down = (a - step + 26) % 26;
                backward += previousCost[down];
            }
            long cheaper = Math.min(forward, backward);
            total += cheaper;
        }
        return total;
    }
}
