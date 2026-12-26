#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    bool divideArray(vector<int>& nums) {
        unordered_set<int> odd; // the values waiting for a partner
        for (int x : nums) {
            if (odd.count(x)) {
                odd.erase(x);
            } else {
                odd.insert(x);
            }
        }
        return odd.empty();
    }
};
