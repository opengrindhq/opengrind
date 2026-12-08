#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        unordered_map<int, int> count;
        for (int x : nums) count[x]++;
        int total = 0;
        for (auto& entry : count) {
            int c = entry.second;
            if (c == 1) return -1;
            total += (c + 2) / 3;
        }
        return total;
    }
};
