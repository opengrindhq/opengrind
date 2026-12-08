#include <algorithm>
#include <cstdio>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minRoundingError(vector<string>& prices, int target) {
        long long floorSum = 0;
        vector<long long> fracs;
        for (const string& p : prices) {
            size_t dot = p.find('.');
            long long units = stoll(p.substr(0, dot)) * 1000 + stoll(p.substr(dot + 1));
            floorSum += units / 1000;
            if (units % 1000 != 0) fracs.push_back(units % 1000);
        }
        long long k = (long long)target - floorSum;
        if (k < 0 || k > (long long)fracs.size()) return "-1";
        sort(fracs.rbegin(), fracs.rend());
        long long total = 0;
        for (long long f : fracs) total += f;
        for (long long i = 0; i < k; i++) total += 1000 - 2 * fracs[i];
        char buf[64];
        snprintf(buf, sizeof buf, "%lld.%03lld", total / 1000, total % 1000);
        return string(buf);
    }
};
