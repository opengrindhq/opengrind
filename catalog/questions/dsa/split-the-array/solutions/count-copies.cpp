#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    bool isPossibleToSplit(vector<int>& nums) {
        unordered_map<int, int> counts;
        for (int value : nums) {
            if (++counts[value] > 2) {
                return false;
            }
        }
        return true;
    }
};
