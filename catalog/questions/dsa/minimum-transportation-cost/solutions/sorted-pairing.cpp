#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minTransportCost(vector<int>& weights, vector<int>& categories) {
        vector<int> zeros, ones;
        for (size_t i = 0; i < weights.size(); i++) {
            (categories[i] == 0 ? zeros : ones).push_back(weights[i]);
        }
        if (zeros.size() != ones.size()) return -1;
        sort(zeros.begin(), zeros.end());
        sort(ones.begin(), ones.end());
        long long total = 0;
        for (size_t i = 0; i < zeros.size(); i++) {
            total += max(zeros[i], ones[i]);
        }
        return total;
    }
};
