#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        int size = ordered.size();
        int total = 0;
        int start = 0;
        for (int end = 1; end <= size; end++) {
            if (end == size || ordered[end] != ordered[start]) {
                int count = end - start;
                if (count == 1) return -1;
                int moves = (count + 2) / 3;
                total += moves;
                start = end;
            }
        }
        return total;
    }
};
