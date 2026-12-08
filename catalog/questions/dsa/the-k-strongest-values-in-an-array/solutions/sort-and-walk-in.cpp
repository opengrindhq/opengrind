#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getStrongest(vector<int>& arr, int k) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        int centre = ordered[(ordered.size() - 1) / 2];
        int left = 0, right = (int)ordered.size() - 1;
        vector<int> picked;
        while ((int)picked.size() < k) {
            // On a distance tie the right end holds the bigger value, so it is the stronger one.
            if (abs(ordered[right] - centre) >= abs(ordered[left] - centre)) {
                picked.push_back(ordered[right--]);
            } else {
                picked.push_back(ordered[left++]);
            }
        }
        return picked;
    }
};
