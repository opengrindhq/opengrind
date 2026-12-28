#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int earliestFullBloom(vector<int>& plantTime, vector<int>& growTime) {
        int n = plantTime.size();
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int x, int y) { return growTime[x] > growTime[y]; });
        int day = 0, best = 0;
        for (int i : order) {
            day += plantTime[i];
            int bloom = day + growTime[i];
            best = max(best, bloom);
        }
        return best;
    }
};
