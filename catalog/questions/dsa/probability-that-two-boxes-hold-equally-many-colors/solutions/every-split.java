class Solution {
    public double getProbability(int[] balls) {
        int k = balls.length;
        int total = 0;
        for (int count : balls) total += count;
        int n = total / 2;

        long[][] binom = new long[total + 1][total + 1];
        for (int a = 0; a <= total; a++) {
            binom[a][0] = 1;
            for (int b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
        }

        long same = 0;
        // choice[i]: how many balls of color i go into box one.
        int[] choice = new int[k];
        while (true) {
            int taken = 0;
            for (int c : choice) taken += c;
            if (taken == n) {
                long ways = 1;
                int d1 = 0, d2 = 0;
                for (int i = 0; i < k; i++) {
                    int c = choice[i], count = balls[i];
                    ways *= binom[count][c];
                    d1 += c > 0 ? 1 : 0;
                    d2 += count - c > 0 ? 1 : 0;
                }
                if (d1 == d2) same += ways;
            }
            // The next choice: the last color that can take one more does, and the colors after it go back to 0.
            int color = k - 1;
            while (color >= 0 && choice[color] == balls[color]) choice[color--] = 0;
            if (color < 0) break;
            choice[color]++;
        }
        return (double) same / (double) binom[total][n];
    }
}
