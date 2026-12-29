#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minTowers(vector<int>& arr) {
        // tops[i] is the top cube of tower i. The tops never go down from left to right.
        vector<int> tops;
        for (int cube : arr) {
            // Binary search for the first top that is larger than the cube.
            int lo = upper_bound(tops.begin(), tops.end(), cube) - tops.begin();
            if (lo == (int)tops.size()) {
                tops.push_back(cube);
            } else {
                tops[lo] = cube;
            }
        }
        return (int)tops.size();
    }
};
