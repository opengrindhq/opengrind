class Solution {
    public int maximumSwap(int num) {
        char[] digits = Integer.toString(num).toCharArray();
        int[] last = new int[10];
        Arrays.fill(last, -1);
        for (int i = 0; i < digits.length; i++) {
            last[digits[i] - '0'] = i;
        }
        for (int i = 0; i < digits.length; i++) {
            int d = digits[i] - '0';
            for (int bigger = 9; bigger > d; bigger--) {
                if (last[bigger] > i) {
                    char tmp = digits[i];
                    digits[i] = digits[last[bigger]];
                    digits[last[bigger]] = tmp;
                    return Integer.parseInt(new String(digits));
                }
            }
        }
        return num;
    }
}
