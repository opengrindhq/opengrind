class Solution {
    public int countSplits(int a, int b, int c) {
        long total = (long) b + c - a;
        long low = total < 0 ? 0 : total / 2 + 1;
        return (int) Math.max(0, c - low + 1);
    }
}
