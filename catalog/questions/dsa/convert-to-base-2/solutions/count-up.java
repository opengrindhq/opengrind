class Solution {
    public String baseNeg2(int n) {
        long tried = 0;
        while (true) {
            String text = Long.toBinaryString(tried);
            long value = 0;
            long place = 1;
            for (int i = text.length() - 1; i >= 0; i--) {
                if (text.charAt(i) == '1') value += place;
                place *= -2;
            }
            if (value == n) return text;
            tried++;
        }
    }
}
