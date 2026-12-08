#include <algorithm>
#include <functional>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long topThreeSum(vector<string>& names, vector<int>& scores) {
        vector<int> ordered = scores;
        sort(ordered.begin(), ordered.end(), greater<int>());
        long long total = 0;
        for (size_t i = 0; i < ordered.size() && i < 3; i++) {
            total += ordered[i];
        }
        return total;
    }
};
