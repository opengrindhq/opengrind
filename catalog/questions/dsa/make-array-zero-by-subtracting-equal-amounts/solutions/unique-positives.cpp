#include <vector>
#include <unordered_set>

using namespace std;

class Solution {
public:
    int minimumOperations(vector<int>& nums) {
        unordered_set<int> distinctPositives;
        for (int num : nums) {
            if (num > 0) {
                distinctPositives.insert(num);
            }
        }
        return distinctPositives.size();
    }
};
