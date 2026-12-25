#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumMountainRemovals(vector<int>& nums) {
        int n = nums.size();
        vector<int> up = risingEndingAt(nums);
        // Read backwards, a fall is a climb.
        vector<int> reversedNums(nums.rbegin(), nums.rend());
        vector<int> down = risingEndingAt(reversedNums);
        reverse(down.begin(), down.end());
        int bestKept = 0;
        for (int top = 1; top < n - 1; top++) {
            if (up[top] >= 2 && down[top] >= 2) bestKept = max(bestKept, up[top] + down[top] - 1);
        }
        return n - bestKept;
    }

private:
    // tails[k] is the smallest value that ends a strictly rising run of length k + 1 so far.
    vector<int> risingEndingAt(const vector<int>& seq) {
        vector<int> tails, lengths;
        for (int x : seq) {
            // Binary search for the first tail that isn't smaller than x.
            int lo = 0, hi = tails.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                if (tails[mid] < x) lo = mid + 1;
                else hi = mid;
            }
            if (lo == (int)tails.size()) tails.push_back(x);
            else tails[lo] = x;
            lengths.push_back(lo + 1);
        }
        return lengths;
    }
};
