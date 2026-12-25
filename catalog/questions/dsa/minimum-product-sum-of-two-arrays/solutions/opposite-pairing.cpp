#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    long long minProductSum(vector<int>& a, vector<int>& b) {
        // Only which values meet matters, so work on sorted copies and leave b as given.
        vector<int> smallFirst(a.begin(), a.end());
        vector<int> largeFirst(b.begin(), b.end());
        sort(smallFirst.begin(), smallFirst.end());
        sort(largeFirst.begin(), largeFirst.end(), greater<int>());
        long long total = 0;
        for (size_t i = 0; i < smallFirst.size(); i++) {
            long long product = (long long)smallFirst[i] * largeFirst[i];
            total += product;
        }
        return total;
    }
};
