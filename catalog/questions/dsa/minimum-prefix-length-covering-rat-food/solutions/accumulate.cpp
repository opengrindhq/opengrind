#include <vector>
using namespace std;

class Solution {
public:
    int minPrefixLength(int r, int unit, vector<int>& arr) {
        if (arr.empty()) return -1;
        long long target = (long long)r * unit;
        long long total = 0;
        for (int i = 0; i < (int)arr.size(); i++) {
            total += arr[i];
            if (total >= target) return i + 1;
        }
        return 0;
    }
};
