class Solution {
    public String removeKdigits(String num, int k) {
        for (int round = 0; round < k; round++) {
            int i = 0;
            while (i + 1 < num.length() && num.charAt(i) <= num.charAt(i + 1)) i++;
            num = num.substring(0, i) + num.substring(i + 1);
        }
        int start = 0;
        while (start < num.length() && num.charAt(start) == '0') start++;
        return start == num.length() ? "0" : num.substring(start);
    }
}
