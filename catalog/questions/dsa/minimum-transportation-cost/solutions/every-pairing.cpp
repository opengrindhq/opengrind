#include <algorithm>
#include <numeric>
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
        int n = zeros.size();
        vector<int> perm(n);  // which item of ones each item of zeros takes
        iota(perm.begin(), perm.end(), 0);
        vector<int> partners(n), costs(n);
        long long best = -1;  // no pairing added up yet
        do {
            long long total = 0;
            for (int i = 0; i < n; i++) {
                partners[i] = ones[perm[i]];
                costs[i] = max(zeros[i], partners[i]);
                total += costs[i];
            }
            if (best < 0 || total < best) best = total;
        } while (next_permutation(perm.begin(), perm.end()));
        return best;
    }
};
