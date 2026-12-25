#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctCounts(vector<int>& arr, int k) {
        vector<int> result;
        for (int start = 0; start < (int)arr.size() - k + 1; start++) {
            vector<int> seen;  // one copy of each value in this window
            for (int i = start; i < start + k; i++) {
                int value = arr[i];
                if (find(seen.begin(), seen.end(), value) == seen.end()) seen.push_back(value);
            }
            result.push_back((int)seen.size());
        }
        return result;
    }
};
