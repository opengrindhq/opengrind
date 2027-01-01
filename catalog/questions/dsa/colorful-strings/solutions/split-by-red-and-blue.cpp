#include <vector>
using namespace std;

class Solution {
public:
    long long countStrings(int n, int r, int b, int g) {
        // c[i][j]: ways to choose j places out of i.
        vector<vector<long long>> c(n + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i <= n; i++) {
            c[i][0] = 1;
            for (int j = 1; j <= i; j++) {
                c[i][j] = c[i - 1][j - 1] + c[i - 1][j];
            }
        }
        long long total = 0;
        for (int red = r; red <= n - b - g; red++) {
            long long placeRed = c[n][red]; // ways to choose the places for R
            for (int blue = b; blue <= n - red - g; blue++) {
                int green = n - red - blue; // G takes every place still open
                long long placeBlue = c[blue + green][blue]; // ways to choose B's places from those left
                long long orders = placeRed * placeBlue;
                total += orders;
            }
        }
        return total;
    }
};
