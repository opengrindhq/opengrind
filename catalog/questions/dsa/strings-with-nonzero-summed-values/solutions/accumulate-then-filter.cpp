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
        vector<string> kept;
        for (auto& [name, total] : totals) {
            if (total != 0) kept.push_back(name);
        }
        sort(kept.begin(), kept.end());
        return kept;
    }
};
