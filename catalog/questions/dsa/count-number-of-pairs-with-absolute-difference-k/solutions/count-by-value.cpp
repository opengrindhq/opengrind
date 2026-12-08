#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countKDifference(vector<int>& nums, int k) {
        unordered_map<int, int> freq;
        for (int x : nums) freq[x]++;
        long long total = 0;
        for (const auto& [value, count] : freq) {
            auto partner = freq.find(value + k);
            if (partner != freq.end()) total += (long long)count * partner->second;
        }
        return (int)total;
    }
};
