class Solution {
    public int maxCandies(int[] status, int[] candies, int[][] keys, int[][] containedBoxes, int[] initialBoxes) {
        int n = status.length;
        boolean[] hasBox = new boolean[n];
        boolean[] hasKey = new boolean[n];
        boolean[] queued = new boolean[n];
        int[] queue = new int[n];
        int tail = 0;
        for (int box : initialBoxes) {
            hasBox[box] = true;
            if (status[box] == 1 && !queued[box]) {
                queued[box] = true;
                queue[tail++] = box;
            }
        }
        int total = 0;
        for (int head = 0; head < tail; head++) {
            int box = queue[head];
            total += candies[box];
            for (int key : keys[box]) {
                hasKey[key] = true;
                if (hasBox[key] && !queued[key]) {
                    queued[key] = true;
                    queue[tail++] = key;
                }
            }
            for (int inner : containedBoxes[box]) {
                hasBox[inner] = true;
                if ((status[inner] == 1 || hasKey[inner]) && !queued[inner]) {
                    queued[inner] = true;
                    queue[tail++] = inner;
                }
            }
        }
        return total;
    }
}
