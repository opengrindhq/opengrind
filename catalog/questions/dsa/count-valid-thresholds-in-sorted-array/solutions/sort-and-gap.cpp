#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countValidThresholds(vector<int>& complexities, int a, int b) {
        vector<int> values(complexities);
        sort(values.begin(), values.end());
        return values[b] - values[b - 1];
    }
};
