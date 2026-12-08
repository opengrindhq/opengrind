#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int maxPrefixSum(vector<int>& a, int k) {
        vector<int> b(a);
        sort(b.begin(), b.end(), greater<int>());
        int total = 0;
        for (int i = 0; i < k; i++) total += b[i];
        return total;
    }
};
