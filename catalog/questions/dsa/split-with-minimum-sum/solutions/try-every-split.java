class Solution {
    public int splitNum(int num) {
        // Smallest digit first, so each group of digits reads as the smallest number it can make.
        char[] digits = String.valueOf(num).toCharArray();
        Arrays.sort(digits);
        // The smallest sum is never more than num itself.
        int best = num;
        // Bit i of mask says whether digit i goes to first. The last digit always goes to second.
        for (int mask = 1; mask < 1 << (digits.length - 1); mask++) {
            StringBuilder first = new StringBuilder();
            StringBuilder second = new StringBuilder();
            for (int i = 0; i < digits.length; i++) {
                if (((mask >> i) & 1) == 1) {
                    first.append(digits[i]);
                } else {
                    second.append(digits[i]);
                }
            }
            int total = Integer.parseInt(first.toString()) + Integer.parseInt(second.toString());
            best = Math.min(best, total);
        }
        return best;
    }
}
