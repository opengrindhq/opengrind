#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int minHealth(vector<int>& damage, int armor) {
        long long total = accumulate(damage.begin(), damage.end(), 0LL);
        int biggest = *max_element(damage.begin(), damage.end());
        return (int)(total - min(armor, biggest) + 1);
    }
};
