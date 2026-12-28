#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumDeletions(vector<int>& nums) {
        int n = nums.size();
        int low = *min_element(nums.begin(), nums.end());
        int high = *max_element(nums.begin(), nums.end());
        int best = n;
        for (int front = 0; front <= n; front++) {
            vector<int> works;  // with this front cut, the back cuts that clear both values
            for (int back = 0; back <= n - front; back++) {
                vector<int> removed(nums.begin(), nums.begin() + front);
                removed.insert(removed.end(), nums.end() - back, nums.end());
                bool lowGone = find(removed.begin(), removed.end(), low) != removed.end();
                bool highGone = find(removed.begin(), removed.end(), high) != removed.end();
                if (lowGone && highGone) {
                    works.push_back(back);
                    best = min(best, front + back);
                }
            }
        }
        return best;
    }
};
