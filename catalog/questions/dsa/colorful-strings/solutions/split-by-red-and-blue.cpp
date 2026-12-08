#include <vector>
using namespace std;

class Solution {
public:
    long long countStrings(int n, int r, int b, int g) {
        vector<vector<long long>> c(n + 1, vector<long long>(n + 1, 0));
        for (int i = 0; i <= n; i++) {
            c[i][0] = 1;
            for (int j = 1; j <= i; j++) {
                c[i][j] = c[i - 1][j - 1] + c[i - 1][j];
            }
        }
        long long total = 0;
        for (int red = r; red <= n - b - g; red++) {
            for (int blue = b; blue <= n - red - g; blue++) {
                total += c[n][red] * c[n - red][blue];
            }
        }
        return total;
    }
};
