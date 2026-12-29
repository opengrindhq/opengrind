class Solution {
    public String similarRgb(String color) {
        StringBuilder out = new StringBuilder("#");
        for (int i = 1; i < 7; i += 2) {
            String pair = color.substring(i, i + 2);
            int v = Integer.parseInt(pair, 16);
            int raised = v + 8;
            int k = raised / 17;
            int near = k * 17;
            String tidy = String.format("%02X", near);
            out.append(tidy);
        }
        return out.toString();
    }
}
