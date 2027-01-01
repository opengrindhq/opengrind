class Solution {
    public int countExactlyTwoZeroBits(int low, int high) {
        int count = 0;
        int longest = Integer.toBinaryString(high).length();
        for (int length = 3; length <= longest; length++) {
            long full = (1L << length) - 1;
            for (int i = 0; i < length - 1; i++) {
                for (int j = i + 1; j < length - 1; j++) {
                    long first = 1L << i;
                    long second = 1L << j;
                    long value = full - first - second;
                    if (value >= low && value <= high) {
                        count++;
                    }
                }
            }
        }
        return count;
    }
}
