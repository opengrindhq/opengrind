#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRectanglesToCoverPoints(vector<vector<int>>& points, int w) {
        vector<int> xs;
        for (auto& p : points) xs.push_back(p[0]);
        sort(xs.begin(), xs.end());
        int count = 0;
        long long reach = -1;
        for (int x : xs) {
            if (x > reach) {
                count++;
                reach = (long long)x + w;
            }
        }
        return count;
    }
};
