#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMountainRemovals(vector<int>& nums) {
        int n = nums.size();
        vector<int> up = risingEndingAt(nums);
        vector<int> reversed(nums.rbegin(), nums.rend());
        vector<int> fromRight = risingEndingAt(reversed);
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            int down = fromRight[n - 1 - top];
            if (up[top] >= 2 && down >= 2) bestKept = max(bestKept, up[top] + down - 1);
        }
        return n - bestKept;
    }

private:
    // tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
    vector<int> risingEndingAt(const vector<int>& seq) {
        vector<int> tails, lengths;
        for (int x : seq) {
            auto it = lower_bound(tails.begin(), tails.end(), x);
            int pos = it - tails.begin();
            if (it == tails.end()) tails.push_back(x);
            else *it = x;
            lengths.push_back(pos + 1);
        }
        return lengths;
    }
};
