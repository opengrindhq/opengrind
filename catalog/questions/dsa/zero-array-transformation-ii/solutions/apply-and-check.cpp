#include <vector>
using namespace std;

class Solution {
public:
    int minZeroArray(vector<int>& nums, vector<vector<int>>& queries) {
        int n = nums.size();
        bool allZero = true;
        for (int x : nums) {
            if (x != 0) allZero = false;
        }
        if (allZero) return 0;

        // cover[i] is the most that index i can lose with the queries applied so far.
        vector<long long> cover(n, 0);
        for (int k = 1; k <= (int)queries.size(); k++) {
            int l = queries[k - 1][0], r = queries[k - 1][1], val = queries[k - 1][2];
            for (int i = l; i <= r; i++) cover[i] += val;
            // The first index that can't reach zero yet, or -1 when every index can.
            int firstShort = -1;
            for (int i = 0; i < n; i++) {
                if (cover[i] < nums[i]) {
                    firstShort = i;
                    break;
                }
            }
            if (firstShort == -1) return k;
        }
        return -1;
    }
};
