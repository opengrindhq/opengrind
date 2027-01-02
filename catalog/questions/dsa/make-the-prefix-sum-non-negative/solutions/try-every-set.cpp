#include <algorithm>
#include <vector>
using namespace std;

class Solution {
    // moved holds indices in rising order. Is every running total 0 or more once they are at the end?
    bool works(const vector<int>& nums, const vector<int>& moved) {
        vector<int> kept, sent;
        size_t m = 0;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (m < moved.size() && moved[m] == i) {
                sent.push_back(nums[i]);
                m++;
            } else {
                kept.push_back(nums[i]);
            }
        }
        vector<long long> totals;
        long long total = 0;
        for (int x : kept) totals.push_back(total += x);
        for (int x : sent) totals.push_back(total += x);
        return *min_element(totals.begin(), totals.end()) >= 0;
    }

    // Does any set work that adds `left` more numbers to moved, all from negatives[from] on?
    bool anyWorks(int left, int from, vector<int>& moved, const vector<int>& nums, const vector<int>& negatives) {
        if (left == 0) return works(nums, moved);
        for (int k = from; k + left <= (int)negatives.size(); k++) {
            moved.push_back(negatives[k]);
            bool found = anyWorks(left - 1, k + 1, moved, nums, negatives);
            moved.pop_back();
            if (found) return true;
        }
        return false;
    }

public:
    int minOperations(vector<int>& nums) {
        // Try every set of negative numbers to move, smallest sets first. moved holds their indices.
        vector<int> negatives;
        for (int i = 0; i < (int)nums.size(); i++) {
            if (nums[i] < 0) negatives.push_back(i);
        }
        for (int size = 0; size <= (int)negatives.size(); size++) {
            vector<int> moved;
            if (anyWorks(size, 0, moved, nums, negatives)) return size;
        }
        return negatives.size();
    }
};
