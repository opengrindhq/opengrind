class Solution {
    public String similarRgb(String color) {
        StringBuilder out = new StringBuilder("#");
        for (int i = 1; i < 7; i += 2) {
            String pair = color.substring(i, i + 2);
            int v = Integer.parseInt(pair, 16);
            int[] gaps = new int[16];
            int best = 0;
            for (int d = 0; d < 16; d++) {
                int gap = Math.abs(v - d * 17);
                gaps[d] = gap;
                if (gap < gaps[best]) best = d;
            }
            String tidy = String.format("%02X", best * 17);
            out.append(tidy);
        }
        return out.toString();
    }
}
