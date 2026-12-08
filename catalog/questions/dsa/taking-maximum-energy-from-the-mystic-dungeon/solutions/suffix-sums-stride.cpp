#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumEnergy(vector<int>& energy, int k) {
        int n = energy.size();
        vector<int> totals(energy);
        for (int i = n - k - 1; i >= 0; --i) {
            totals[i] += totals[i + k];
        }
        return *max_element(totals.begin(), totals.end());
    }
};
