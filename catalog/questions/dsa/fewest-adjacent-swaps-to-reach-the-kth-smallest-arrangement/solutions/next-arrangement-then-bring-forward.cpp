#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int getMinSwaps(string num, int k) {
        string target = num;
        for (int step = 0; step < k; step++) {
            next_permutation(target.begin(), target.end());
        }
        string cur = num;
        int swaps = 0;
        int n = (int)cur.size();
        for (int i = 0; i < n; i++) {
            // The nearest copy of the digit the target needs at position i.
            int j = i;
            while (cur[j] != target[i]) j++;
            for (; j > i; j--) {
                swap(cur[j], cur[j - 1]);
                swaps++;
            }
        }
        return swaps;
    }
};
