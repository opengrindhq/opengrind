#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> countFrequencies(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) counts[x]++;
        vector<int> keys;
        for (auto& entry : counts) keys.push_back(entry.first);
        sort(keys.begin(), keys.end());
        vector<string> out;
        for (int k : keys) out.push_back(to_string(k) + "->" + to_string(counts[k]));
        return out;
    }
};
