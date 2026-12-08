#include <vector>
using namespace std;

class Solution {
public:
    vector<int> removeDuplicates(vector<int>& nums) {
        vector<int> kept;
        for (int x : nums) {
            size_t n = kept.size();
            // In a sorted list, a value is extra only when the two kept values before it are already equal to it.
            if (n < 2 || kept[n - 2] != x) {
                kept.push_back(x);
            }
        }
        return kept;
    }
};
