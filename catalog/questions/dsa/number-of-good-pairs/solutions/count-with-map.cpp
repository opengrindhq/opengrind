#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numIdenticalPairs(vector<int>& nums) {
        unordered_map<int, int> seen;
        int pairs = 0;
        for (int value : nums) {
            pairs += seen[value];
            seen[value] += 1;
        }
        return pairs;
    }
};
