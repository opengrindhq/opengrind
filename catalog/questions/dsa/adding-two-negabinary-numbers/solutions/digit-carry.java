class Solution {
    public int[] addNegabinary(int[] arr1, int[] arr2) {
        int i = arr1.length - 1, j = arr2.length - 1, carry = 0;
        List<Integer> digits = new ArrayList<>();
        while (i >= 0 || j >= 0 || carry != 0) {
            int total = carry;
            if (i >= 0) total += arr1[i--];
            if (j >= 0) total += arr2[j--];
            int digit = ((total % 2) + 2) % 2;
            digits.add(digit);
            carry = -((total - digit) / 2);
        }
        while (digits.size() > 1 && digits.get(digits.size() - 1) == 0) {
            digits.remove(digits.size() - 1);
        }
        int[] out = new int[digits.size()];
        for (int t = 0; t < out.length; t++) {
            out[t] = digits.get(out.length - 1 - t);
        }
        return out;
    }
}
