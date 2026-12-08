class Solution {
    public int minMaxDifference(int num) {
        String digits = Integer.toString(num);
        char growing = 0;
        for (int i = 0; i < digits.length(); i++) {
            if (digits.charAt(i) != '9') {
                growing = digits.charAt(i);
                break;
            }
        }
        int largest = num;
        if (growing != 0) {
            largest = Integer.parseInt(digits.replace(growing, '9'));
        }
        int smallest = Integer.parseInt(digits.replace(digits.charAt(0), '0'));
        return largest - smallest;
    }
}
