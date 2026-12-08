class Solution {
    public int minOperations(String s) {
        int first = s.indexOf('1');
        if (first < 0) return 0;
        int ones = 0;
        for (char c : s.toCharArray()) {
            if (c == '1') ones++;
        }
        return ones + s.length() - first - 1;
    }
}
