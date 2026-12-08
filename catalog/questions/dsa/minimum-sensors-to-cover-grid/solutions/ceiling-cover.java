class Solution {
    public long minSensors(int n, int m, int k) {
        long side = 2L * k + 1;
        long across = (n + side - 1) / side;
        long down = (m + side - 1) / side;
        return across * down;
    }
}
