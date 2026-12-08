#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxWeight(vector<int>& weights) {
        int n = weights.size();
        vector<int> best(weights);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < i; j++)
                if (weights[j] < weights[i])
                    best[i] = max(best[i], best[j] + weights[i]);
        return *max_element(best.begin(), best.end());
    }
};
