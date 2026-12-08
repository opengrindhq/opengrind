#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minConnectCost(vector<int>& servers) {
        int lo = *min_element(servers.begin(), servers.end());
        int hi = *max_element(servers.begin(), servers.end());
        return hi - lo;
    }
};
