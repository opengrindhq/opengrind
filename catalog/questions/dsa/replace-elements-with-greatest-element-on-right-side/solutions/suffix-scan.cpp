#include <vector>
using namespace std;

class Solution {
public:
    vector<int> replaceElements(vector<int>& arr) {
        int n = (int)arr.size();
        vector<int> result;
        for (int i = 0; i < n; ++i) {
            int best = -1;
            for (int j = i + 1; j < n; ++j) {
                if (arr[j] > best) {
                    best = arr[j];
                }
            }
            result.push_back(best);
        }
        return result;
    }
};
