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
        // The heaviest item left always sets a cost, so give it the heaviest partner left.
        for (int i = (int)zeros.size() - 1; i >= 0; i--) {
            int a = zeros[i], b = ones[i];
            int cost = max(a, b);
            total += cost;
        }
        return total;
    }
};
