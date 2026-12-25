#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> replaceElements(vector<int>& arr) {
        vector<int> result(arr.size());
        int best = -1;
        for (int i = (int)arr.size() - 1; i >= 0; --i) {
            result[i] = best;
            int value = arr[i];
            best = max(best, value);
        }
        return result;
    }
};
