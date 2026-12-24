class Solution {
    public int[] addToArrayForm(int[] num, int k) {
        ArrayList<Integer> written = new ArrayList<>(); // digits of the answer, ones first
        int carry = k;
        for (int i = num.length - 1; i >= 0; i--) {
            int digit = num[i];
            int total = carry + digit;
            written.add(total % 10);
            carry = total / 10;
        }
        while (carry > 0) {
            int total = carry; // num has no digit here
            written.add(total % 10);
            carry = total / 10;
        }
        int[] result = new int[written.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = written.get(result.length - 1 - i);
        }
        return result;
    }
}
