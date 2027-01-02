#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums1, vector<int>& nums2) {
        int sum1 = 0, sum2 = 0;
        for (int x : nums1) sum1 += x;
        for (int x : nums2) sum2 += x;
        if (sum1 > sum2) {
            swap(nums1, nums2);
            swap(sum1, sum2);
        }
        // nums1 now has the smaller sum and will grow; nums2 will shrink.
        int gap = sum2 - sum1;
        // rooms[i] is the most of the gap that changing value i can close.
        vector<int> rooms;
        for (int x : nums1) rooms.push_back(6 - x);
        for (int x : nums2) rooms.push_back(x - 1);
        int ops = 0;
        while (gap > 0) {
            int pick = 0;
            for (int i = 0; i < (int)rooms.size(); i++) {
                if (rooms[i] > rooms[pick]) pick = i;
            }
            int room = rooms[pick];
            if (room == 0) return -1;
            rooms[pick] = 0;
            int move = min(room, gap);
            gap -= move;
            ops++;
        }
        return ops;
    }
};
