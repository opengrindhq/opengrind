#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int numIdenticalPairs(vector<int>& nums) {
        unordered_map<int, int> seen;
        int pairs = 0;
        for (int value : nums) {
            int before = seen[value]; // 0 when the value is new
            pairs += before;
            seen[value] = before + 1;
        }
        return pairs;
    }
};
