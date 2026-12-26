class Solution {
    public int minOperations(int n) {
        int[] boxes = new int[n];
        for (int i = 0; i < n; i++) boxes[i] = 2 * i + 1;
        int moves = 0;
        while (true) {
            int top = 0, bottom = 0;
            for (int i = 1; i < n; i++) {
                if (boxes[i] > boxes[top]) top = i;
                if (boxes[i] < boxes[bottom]) bottom = i;
            }
            if (boxes[top] == boxes[bottom]) return moves;
            boxes[top] -= 1;
            boxes[bottom] += 1;
            moves += 1;
        }
    }
}
