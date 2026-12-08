#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    long long maxPrefixMexSum(vector<int>& arr) {
        unordered_set<int> present(arr.begin(), arr.end());
        long long k = 0;
        while (present.count((int)k)) k++;
        long long n = arr.size();
        return k * (k + 1) / 2 + (n - k) * k;
    }
};
