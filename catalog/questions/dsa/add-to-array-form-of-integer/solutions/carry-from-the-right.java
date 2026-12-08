class Solution {
    public int[] addToArrayForm(int[] num, int k) {
        ArrayList<Integer> digits = new ArrayList<>();
        int carry = k;
        for (int i = num.length - 1; i >= 0; i--) {
            carry += num[i];
            digits.add(carry % 10);
            carry /= 10;
        }
        while (carry > 0) {
            digits.add(carry % 10);
            carry /= 10;
        }
        int[] result = new int[digits.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = digits.get(result.length - 1 - i);
        }
        return result;
    }
}
