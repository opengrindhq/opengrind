class Solution {
    public int minFlips(int a, int b, int c) {
        int width = Integer.toBinaryString(Math.max(a, Math.max(b, c))).length();
        String aDigits = padded(a, width);
        String bDigits = padded(b, width);
        String cDigits = padded(c, width);

        int flips = 0;
        for (int i = 0; i < width; i++) {
            int x = aDigits.charAt(i) - '0';
            int y = bDigits.charAt(i) - '0';
            int z = cDigits.charAt(i) - '0';
            int ones = x + y;
            int cost = 0; // A 1 is already there.
            if (z == 0) {
                cost = ones; // Both digits must end as 0, so every 1 is flipped.
            } else if (ones == 0) {
                cost = 1; // A 1 is needed and neither digit is one.
            }
            flips += cost;
        }
        return flips;
    }

    // Zeros in front give all three texts the same length, so their columns line up.
    private String padded(int n, int width) {
        String digits = Integer.toBinaryString(n);
        return "0".repeat(width - digits.length()) + digits;
    }
}
