#include <algorithm>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    long long minPrefixDistinctSum(vector<int>& nums) {
        map<int, int> freq;
        for (int x : nums) freq[x]++;
        vector<int> counts;
        for (auto& p : freq) counts.push_back(p.second);
        sort(counts.rbegin(), counts.rend());
        long long n = nums.size(), total = 0, placed = 0;
        for (int c : counts) {
            long long counted = n - placed;
            total += counted;
            placed += c;
        }
        return total;
    }
};
