#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalSum(vector<int>& maximumHeight) {
        vector<int> caps = maximumHeight;
        sort(caps.rbegin(), caps.rend());
        long long total = 0;
        long long ceiling = LLONG_MAX;
        for (int cap : caps) {
            long long height = min<long long>(cap, ceiling - 1);
            if (height < 1) return -1;
            total += height;
            ceiling = height;
        }
        return total;
    }
};
