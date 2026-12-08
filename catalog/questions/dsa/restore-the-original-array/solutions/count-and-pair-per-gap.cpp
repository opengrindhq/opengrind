#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recoverArray(vector<int>& nums) {
        vector<int> values = nums;
        sort(values.begin(), values.end());
        int lowest = values[0];
        for (int high : values) {
            long long gap = (long long)high - lowest;
            if (gap <= 0 || gap % 2 != 0) continue;
            int k = (int)(gap / 2);
            map<int, int> counts;
            for (int v : values) counts[v]++;
            vector<int> keys;
            for (auto& kv : counts) keys.push_back(kv.first);
            vector<int> arr;
            bool ok = true;
            for (int v : keys) {
                int c = counts[v];
                if (c == 0) continue;
                auto up = counts.find(v + 2 * k);
                if (up == counts.end() || up->second < c) {
                    ok = false;
                    break;
                }
                up->second -= c;
                counts[v] = 0;
                for (int t = 0; t < c; t++) arr.push_back(v + k);
            }
            if (ok) return arr;
        }
        return vector<int>();
    }
};
