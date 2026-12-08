class Solution {
    public String removeTrailingZeros(String num) {
        int end = num.length();
        while (end > 1 && num.charAt(end - 1) == '0') end--;
        return num.substring(0, end);
    }
}
