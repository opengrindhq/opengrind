#include <vector>
using namespace std;

class Solution {
public:
    double getProbability(vector<int>& balls) {
        int k = balls.size();
        int total = 0;
        for (int count : balls) total += count;
        int n = total / 2;

        vector<vector<long long>> binom(total + 1, vector<long long>(total + 1, 0));
        for (int a = 0; a <= total; a++) {
            binom[a][0] = 1;
            for (int b = 1; b <= a; b++) binom[a][b] = binom[a - 1][b - 1] + binom[a - 1][b];
        }

        long long same = 0;
        // choice[i]: how many balls of color i go into box one.
        vector<int> choice(k, 0);
        while (true) {
            int taken = 0;
            for (int c : choice) taken += c;
            if (taken == n) {
                long long ways = 1;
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
        return (double)same / (double)binom[total][n];
    }
};
