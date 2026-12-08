#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfUnique(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            counts[value]++;
        }
        int total = 0;
        for (const auto& entry : counts) {
            if (entry.second == 1) {
                total += entry.first;
            }
        }
        return total;
    }
};
