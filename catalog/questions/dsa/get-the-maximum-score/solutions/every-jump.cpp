#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
    unordered_map<int, int> place[3];

    // The best a path can still collect, reading nums1 (row 1) or nums2 (row 2) from place start.
    long long follow(const vector<int>& nums1, const vector<int>& nums2, int row, int start) {
        const vector<int>& nums = row == 1 ? nums1 : nums2;
        int other = 3 - row;
        long long total = 0;
        long long rest = 0;
        for (int at = start; at < (int)nums.size(); at++) {
            int value = nums[at];
            total += value;
            auto found = place[other].find(value);
            if (found != place[other].end()) {
                long long stay = follow(nums1, nums2, row, at + 1);
                long long jump = follow(nums1, nums2, other, found->second + 1);
                rest = max(stay, jump);
                break;
            }
        }
        long long path = total + rest;
        return path;
    }

public:
    int maxSum(vector<int>& nums1, vector<int>& nums2) {
        const long long MOD = 1000000007LL;
        place[1].clear();
        place[2].clear();
        for (int at = 0; at < (int)nums1.size(); at++) place[1][nums1[at]] = at;
        for (int at = 0; at < (int)nums2.size(); at++) place[2][nums2[at]] = at;
        long long first = follow(nums1, nums2, 1, 0);
        long long second = follow(nums1, nums2, 2, 0);
        return (int)(max(first, second) % MOD);
    }
};
