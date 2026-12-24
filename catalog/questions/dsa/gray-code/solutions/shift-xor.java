class Solution {
    public int[] grayCode(int n) {
        int[] seq = new int[1 << n];
        for (int i = 0; i < seq.length; i++) {
            int half = i >> 1;
            int value = i ^ half;
            seq[i] = value;
        }
        return seq;
    }
}
