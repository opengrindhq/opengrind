#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int singleNumber(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        for (auto& [x, c] : counts) {
            if (c == 1) return x;
        }
        return 0;  // never reached: one value appears once
    }
};
