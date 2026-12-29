class Solution {
    public int minOperations(String s) {
        int first = s.indexOf('1');  // the digits before it are leading zeros
        if (first == -1) return 0;
        int ones = 0;
        int halvings = 0;
        for (int i = first; i < s.length(); i++) {
            char digit = s.charAt(i);
            if (digit == '1') ones++;  // cleared by one subtraction
            halvings = i - first;  // every digit after the first 1 is halved away
        }
        return ones + halvings;
    }
}
