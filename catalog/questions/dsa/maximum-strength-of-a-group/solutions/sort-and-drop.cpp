#include <algorithm>
#include <vector>

using namespace std;

class Solution {
public:
    long long maxStrength(vector<int>& nums) {
        vector<int> positives;
        vector<int> negatives;
        bool hasZero = false;
        for (int x : nums) {
            if (x > 0) {
                positives.push_back(x);
            } else if (x < 0) {
                negatives.push_back(x);
            } else {
                hasZero = true;
            }
        }
        sort(negatives.begin(), negatives.end());  // most negative first
        // Leave out the negative closest to zero: it costs the least size.
        if (negatives.size() % 2 == 1) negatives.pop_back();
        long long product = 1;
        bool chosenAny = false;
        for (int x : positives) {
            product *= x;
            chosenAny = true;
        }
        for (int x : negatives) {
            product *= x;
            chosenAny = true;
        }
        if (!chosenAny) {
            // Nothing positive and no pair of negatives: a zero beats any negative value.
            if (hasZero) return 0;
            return *max_element(nums.begin(), nums.end());
        }
        return product;
    }
};
