class Solution {
    public int[] minMax(int a, int b) {
        int diff = a - b;
        int mask = diff >> 31;
        int low = b + (diff & mask);
        int high = a - (diff & mask);
        return new int[]{low, high};
    }
}
