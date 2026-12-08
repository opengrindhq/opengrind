#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPoints(vector<int>& xs, vector<int>& ys, int perimeter) {
        int half = perimeter / 2;
        int n = xs.size();
        vector<int> order(n);
        for (int i = 0; i < n; i++) order[i] = i;
        sort(order.begin(), order.end(), [&](int a, int b) { return ys[a] < ys[b]; });
        vector<int> columns(xs);
        sort(columns.begin(), columns.end());
        columns.erase(unique(columns.begin(), columns.end()), columns.end());
        int best = 0;
        for (size_t i = 0; i < columns.size(); i++) {
            for (size_t j = i; j < columns.size(); j++) {
                int room = half - (columns[j] - columns[i]);
                if (room < 0) break;
                vector<int> band;
                for (int k : order)
                    if (xs[k] >= columns[i] && xs[k] <= columns[j]) band.push_back(ys[k]);
                size_t low = 0;
                for (size_t high = 0; high < band.size(); high++) {
                    while (band[high] - band[low] > room) low++;
                    best = max(best, (int)(high - low + 1));
                }
            }
        }
        return best;
    }
};
