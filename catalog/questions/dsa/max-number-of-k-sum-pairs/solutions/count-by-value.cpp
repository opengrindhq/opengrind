#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxOperations(vector<int>& nums, int k) {
        unordered_map<int, int> counts;
        for (int x : nums) {
            counts[x]++;
        }
        int operations = 0;
        for (auto& entry : counts) {
            int x = entry.first;
            int countX = entry.second;
            int partner = k - x;
            if (x == partner) {
                operations += countX / 2;
            } else if (x < partner && counts.count(partner)) {
                operations += min(countX, counts[partner]);
            }
        }
        return operations;
    }
};
