#include <algorithm>
#include <cstdio>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string minRoundingError(vector<string>& prices, int target) {
        // Count in thousandths, so every error is a whole number.
        long long floorSum = 0;
        vector<long long> fracs;
        for (const string& p : prices) {
            size_t dot = p.find('.');
            long long units = stoll(p.substr(0, dot)) * 1000 + stoll(p.substr(dot + 1));
            long long floor = units / 1000;
            long long frac = units % 1000;
            floorSum += floor;
            if (frac != 0) fracs.push_back(frac);
        }
        // Each price that goes up instead of down adds 1 to the sum, so exactly k must go up.
        long long k = (long long)target - floorSum;
        if (k < 0 || k > (long long)fracs.size()) return "-1";
        sort(fracs.begin(), fracs.end(), greater<long long>());
        long long total = 0;
        for (long long frac : fracs) total += frac;
        for (long long i = 0; i < k; i++) {
            long long down = fracs[i];
            long long up = 1000 - down;
            // Going up swaps the error of going down for the error of going up.
            total += up - down;
        }
        char buf[64];
        snprintf(buf, sizeof buf, "%lld.%03lld", total / 1000, total % 1000);
        return string(buf);
    }
};
