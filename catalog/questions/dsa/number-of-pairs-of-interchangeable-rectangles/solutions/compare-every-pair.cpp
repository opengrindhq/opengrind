#include <vector>
using namespace std;

class Solution {
public:
    long long interchangeableRectangles(vector<vector<int>>& rectangles) {
        int n = rectangles.size();
        long long total = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                long long w1 = rectangles[i][0], h1 = rectangles[i][1];
                long long w2 = rectangles[j][0], h2 = rectangles[j][1];
                // w1 / h1 == w2 / h2, with both sides multiplied by h1 * h2.
                long long p = w1 * h2;
                long long q = w2 * h1;
                if (p == q) {
                    total += 1;
                }
            }
        }
        return total;
    }
};
