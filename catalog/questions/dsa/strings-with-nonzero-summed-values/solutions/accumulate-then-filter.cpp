#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> nonzeroSums(vector<string>& keys, vector<int>& values) {
        unordered_map<string, long long> totals;
        for (size_t i = 0; i < keys.size(); i++) {
            totals[keys[i]] += values[i];
        }
        vector<string> out;
        for (auto& entry : totals) {
            if (entry.second != 0) out.push_back(entry.first);
        }
        sort(out.begin(), out.end());
        return out;
    }
};
