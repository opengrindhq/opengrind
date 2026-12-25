#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int tupleSameProduct(vector<int>& nums) {
        unordered_map<int, int> ways; // product -> how many pairs multiply to it
        int n = nums.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int product = nums[i] * nums[j];
                ways[product]++;
            }
        }
        int total = 0;
        for (auto& entry : ways) {
            int k = entry.second;
            int added = 4 * k * (k - 1); // k first pairs, k - 1 second pairs, two orders inside each
            total += added;
        }
        return total;
    }
};
