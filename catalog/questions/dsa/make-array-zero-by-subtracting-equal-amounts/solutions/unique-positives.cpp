#include <vector>
#include <unordered_set>

using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        unordered_set<int> uniquePositives;
        for (int x : nums) {
            if (x > 0) {
                uniquePositives.insert(x);
            }
        }
        return uniquePositives.size();
    }
};
