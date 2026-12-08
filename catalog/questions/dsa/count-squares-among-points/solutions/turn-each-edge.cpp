#include <set>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int countSquares(vector<int>& xs, vector<int>& ys) {
        set<pair<int, int>> pts;
        for (size_t i = 0; i < xs.size(); i++) pts.insert({xs[i], ys[i]});
        int count = 0;
        for (size_t i = 0; i < xs.size(); i++) {
            for (size_t j = 0; j < xs.size(); j++) {
                if (i == j) continue;
                int dx = xs[j] - xs[i], dy = ys[j] - ys[i];
                if (pts.count({xs[i] - dy, ys[i] + dx}) && pts.count({xs[j] - dy, ys[j] + dx})) count++;
            }
        }
        return count / 4;
    }
};
