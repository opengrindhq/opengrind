#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> getStrongest(vector<int>& arr, int k) {
        vector<int> ordered = arr;
        sort(ordered.begin(), ordered.end());
        int middle = ((int)ordered.size() - 1) / 2;
        int centre = ordered[middle];
        int left = 0, right = (int)ordered.size() - 1;
        vector<int> picked;
        while ((int)picked.size() < k) {
            int low = ordered[left], high = ordered[right];
            int lowGap = abs(low - centre);
            int highGap = abs(high - centre);
            // On a distance tie the right end holds the bigger value, so it is the stronger one.
            if (highGap >= lowGap) {
                picked.push_back(high);
                right--;
            } else {
                picked.push_back(low);
                left++;
            }
        }
        return picked;
    }
};
