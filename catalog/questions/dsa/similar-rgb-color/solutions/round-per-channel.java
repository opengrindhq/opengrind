class Solution {
    public String similarRgb(String color) {
        StringBuilder out = new StringBuilder("#");
        for (int i = 1; i < 7; i += 2) {
            int v = Integer.parseInt(color.substring(i, i + 2), 16);
            int k = (v + 8) / 17;
            out.append(String.format("%02X", k * 17));
        }
        return out.toString();
    }
}
