#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    int minHeightShelves(vector<vector<int>>& books, int shelfWidth) {
        int n = books.size();
        vector<int> best(n + 1, 1e9);  // best[i]: the lowest total height for the first i books
        best[0] = 0;

        for (int i = 1; i <= n; ++i) {
            int width = 0;
            int tallest = 0;
            // The last shelf ends with book i - 1. Move its first book back one at a time.
            for (int start = i - 1; start >= 0; --start) {
                width += books[start][0];
                if (width > shelfWidth) break;  // an earlier first book only makes the shelf wider
                tallest = max(tallest, books[start][1]);
                int before = best[start];
                int total = before + tallest;
                best[i] = min(best[i], total);
            }
        }

        return best[n];
    }
};
