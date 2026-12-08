#include <algorithm>
#include <bitset>
#include <vector>
using namespace std;

class Solution {
public:
    int maxTotalReward(vector<int>& rewardValues) {
        const int SIZE = 100001;  // every reachable total is below 2 * 50,000
        vector<int> values = rewardValues;
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        bitset<SIZE> reach;
        reach[0] = 1;
        bitset<SIZE> all;
        all.set();
        for (int v : values) {
            bitset<SIZE> below = ~(all << v);  // the totals below v
            reach |= (reach & below) << v;
        }
        for (int s = SIZE - 1; s >= 0; --s) {
            if (reach[s]) return s;
        }
        return 0;
    }
};
