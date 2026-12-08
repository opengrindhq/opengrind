#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countCopies(vector<int>& original, vector<vector<int>>& bounds) {
        long long low = bounds[0][0];
        long long high = bounds[0][1];
        for (size_t i = 1; i < original.size(); i++) {
            long long shift = (long long)original[i] - original[0];
            low = max(low, (long long)bounds[i][0] - shift);
            high = min(high, (long long)bounds[i][1] - shift);
        }
        return (int)max(0LL, high - low + 1);
    }
};
