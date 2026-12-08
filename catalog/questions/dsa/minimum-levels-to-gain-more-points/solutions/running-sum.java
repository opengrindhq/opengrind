class Solution {
    public int minimumLevels(int[] possible) {
        int n = possible.length;
        int[] points = new int[n];
        int total = 0;
        for (int i = 0; i < n; i++) {
            points[i] = possible[i] == 1 ? 1 : -1;
            total += points[i];
        }
        // Bob's score is total - alice, so Alice is ahead when 2 * alice > total.
        int alice = 0;
        for (int played = 1; played < n; played++) {
            alice += points[played - 1];
            if (2 * alice > total) return played;
        }
        return -1;
    }
}
