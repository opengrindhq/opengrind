#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long maximumTotalDamage(vector<int>& power) {
        map<int, long long> groupTotal;  // equal damages never clash, so they are cast together
        for (int p : power) groupTotal[p] += p;
        vector<int> values;
        for (auto& entry : groupTotal) values.push_back(entry.first);
        int d = values.size();
        long long best = 0;
        vector<bool> cast(d, false);  // the set being tried: which damages it casts
        while (true) {
            vector<int> chosen;
            for (int i = 0; i < d; i++) {
                if (cast[i]) chosen.push_back(values[i]);
            }
            long long total = 0;
            for (int v : chosen) total += groupTotal[v];
            // Two chosen damages one or two apart clash.
            bool clash = false;
            for (size_t i = 1; i < chosen.size(); i++) {
                if (chosen[i] - chosen[i - 1] < 3) clash = true;
            }
            if (!clash) best = max(best, total);
            // Move to the next set, the way a binary number counts up by one.
            int i = 0;
            while (i < d && cast[i]) cast[i++] = false;
            if (i == d) return best;
            cast[i] = true;
        }
    }
};
