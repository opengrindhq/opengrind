#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(int n, vector<int>& cuts) {
        vector<int> order(cuts);
        sort(order.begin(), order.end());
        int best = INT_MAX;
        do {
            vector<pair<int, int>> pieces = {{0, n}};
            int total = 0;
            for (int cut : order) {
                for (int index = 0; index < (int)pieces.size(); index++) {
                    int start = pieces[index].first, end = pieces[index].second;
                    if (start < cut && cut < end) {
                        int length = end - start;
                        total += length;
                        pieces[index] = {start, cut};
                        pieces.push_back({cut, end});
                        break;
                    }
                }
            }
            best = min(best, total);
        } while (next_permutation(order.begin(), order.end()));
        return best;
    }
};
