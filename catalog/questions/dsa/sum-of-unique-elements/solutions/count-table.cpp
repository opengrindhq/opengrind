#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfUnique(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            int count = counts[value] + 1;
            counts[value] = count;
        }
        int total = 0;
        for (const auto& entry : counts) {
            int value = entry.first;
            int count = entry.second;
            if (count == 1) {
                total += value;
            }
        }
        return total;
    }
};
