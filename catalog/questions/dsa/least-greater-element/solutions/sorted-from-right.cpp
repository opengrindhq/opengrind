#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leastGreaterElement(vector<int>& arr) {
        set<int> seen;
        vector<int> result(arr.size(), -1);
        for (int i = (int)arr.size() - 1; i >= 0; i--) {
            auto it = seen.upper_bound(arr[i]);
            if (it != seen.end()) result[i] = *it;
            seen.insert(arr[i]);
        }
        return result;
    }
};
