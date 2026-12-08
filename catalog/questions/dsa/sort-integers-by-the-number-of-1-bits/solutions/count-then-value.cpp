#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortByBits(vector<int>& arr) {
        vector<int> result = arr;
        sort(result.begin(), result.end(), [](int a, int b) {
            int ca = __builtin_popcount(a), cb = __builtin_popcount(b);
            if (ca != cb) return ca < cb;
            return a < b;
        });
        return result;
    }
};
