#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int subarrayBitwiseOrs(vector<int>& arr) {
        unordered_set<int> everything;
        int n = static_cast<int>(arr.size());
        for (int start = 0; start < n; start++) {
            int acc = 0;
            for (int end = start; end < n; end++) {
                acc |= arr[end];  // the OR of the run from start to end
                everything.insert(acc);
            }
        }
        return static_cast<int>(everything.size());
    }
};
