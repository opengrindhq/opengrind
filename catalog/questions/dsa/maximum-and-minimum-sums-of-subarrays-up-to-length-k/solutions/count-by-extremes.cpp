#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minMaxSubarraySum(vector<int>& nums, int k) {
        int n = nums.size();
        long long room = k - 1;  // a part may hold this many values besides the one we count for
        long long every = pairs(room);
        long long total = 0;
        for (string role : {"largest", "smallest"}) {
            auto [starts, ends] = reach(nums, role);
            for (int i = 0; i < n; i++) {
                long long value = nums[i], a = starts[i], b = ends[i];
                long long tooLeft = pairs(room - a);
                long long tooRight = pairs(room - b);
                long long both = pairs(room - a - b);  // taken away twice, so added back once
                long long count = every - tooLeft - tooRight + both;
                long long added = value * count;
                total += added;
            }
        }
        return total;
    }

private:
    // Ways to go x steps left and y steps right with x + y <= m.
    long long pairs(long long m) { return m >= 0 ? (m + 1) * (m + 2) / 2 : 0; }

    // For each position: how many starts and how many ends keep its value the largest (or smallest).
    // An equal value stops the reach on the left only, so each part belongs to its leftmost one.
    pair<vector<int>, vector<int>> reach(const vector<int>& nums, const string& role) {
        bool isMax = role == "largest";
        int n = nums.size();
        vector<int> starts(n), ends(n), stack;
        for (int i = 0; i < n; i++) {
            while (!stack.empty() && (isMax ? nums[stack.back()] < nums[i] : nums[stack.back()] > nums[i])) stack.pop_back();
            int before = stack.empty() ? -1 : stack.back();
            stack.push_back(i);
            int left = i - before;
            starts[i] = left;
        }
        stack.clear();
        for (int i = n - 1; i >= 0; i--) {
            while (!stack.empty() && (isMax ? nums[stack.back()] <= nums[i] : nums[stack.back()] >= nums[i])) stack.pop_back();
            int after = stack.empty() ? n : stack.back();
            stack.push_back(i);
            int right = after - i;
            ends[i] = right;
        }
        return {starts, ends};
    }
};
