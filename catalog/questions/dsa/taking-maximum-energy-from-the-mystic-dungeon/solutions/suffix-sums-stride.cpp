#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumEnergy(vector<int>& energy, int k) {
        int n = energy.size();
        vector<int> totals(energy);
        for (int i = n - k - 1; i >= 0; --i) {
            int gain = energy[i];
            int ahead = i + k;
            int rest = totals[ahead];
            totals[i] = gain + rest;
        }
        return *max_element(totals.begin(), totals.end());
    }
};
