class Solution {
    public int nextGreaterElement(int n) {
        char[] digits = Integer.toString(n).toCharArray();
        int i = digits.length - 2;
        while (i >= 0 && digits[i] >= digits[i + 1]) i--;
        if (i < 0) return -1;
        int j = digits.length - 1;
        while (digits[j] <= digits[i]) j--;
        char swap = digits[i];
        digits[i] = digits[j];
        digits[j] = swap;
        for (int a = i + 1, b = digits.length - 1; a < b; a++, b--) {
            char tmp = digits[a];
            digits[a] = digits[b];
            digits[b] = tmp;
        }
        long result = Long.parseLong(new String(digits));
        return result > Integer.MAX_VALUE ? -1 : (int) result;
    }
}
