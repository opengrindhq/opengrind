class Solution {
    public boolean canFirstPlayerWin(int[] room1, int[] room2) {
        long a = 0, b = 0;
        for (int x : room1) a += x;
        for (int x : room2) b += x;
        return a != b;
    }
}
