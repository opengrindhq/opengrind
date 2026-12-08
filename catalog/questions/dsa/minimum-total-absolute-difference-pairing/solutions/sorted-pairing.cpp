#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minAbsorbedEnergy(vector<int>& first, vector<int>& second) {
        vector<int> a = first, b = second;
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        long long total = 0;
        for (size_t i = 0; i < a.size(); i++) {
            long long d = (long long)a[i] - b[i];
            total += d < 0 ? -d : d;
        }
        return total;
    }
};
