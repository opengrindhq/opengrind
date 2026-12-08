#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxUpgrades(vector<int>& count, vector<int>& upgrade, vector<int>& sell, vector<int>& money) {
        vector<int> result;
        for (size_t i = 0; i < count.size(); i++) {
            long long c = count[i], u = upgrade[i], s = sell[i], m = money[i];
            // Upgrading x servers and selling the other c - x needs x * (u + s) <= m + c * s.
            result.push_back((int)min(c, (m + c * s) / (u + s)));
        }
        return result;
    }
};
