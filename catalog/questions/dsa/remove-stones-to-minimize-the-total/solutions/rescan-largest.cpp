#include <vector>
using namespace std;

class Solution {
public:
    int minStoneSum(vector<int>& piles, int k) {
        vector<int> sizes = piles;
        for (int op = 0; op < k; op++) {
            int i = 0;
            for (int j = 1; j < (int)sizes.size(); j++) {
                if (sizes[j] > sizes[i]) i = j;  // the largest pile now, the first one on a tie
            }
            int size = sizes[i];
            int removed = size / 2;
            int kept = size - removed;  // an odd pile keeps the larger part
            sizes[i] = kept;
        }
        int total = 0;
        for (int size : sizes) total += size;
        return total;
    }
};
