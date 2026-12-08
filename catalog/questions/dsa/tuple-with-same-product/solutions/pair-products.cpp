#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int tupleSameProduct(vector<int>& nums) {
        unordered_map<int, int> ways;
        int n = nums.size();
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++) ways[nums[i] * nums[j]]++;

        int total = 0;
        for (auto& entry : ways) total += 4 * entry.second * (entry.second - 1);
        return total;
    }
};
