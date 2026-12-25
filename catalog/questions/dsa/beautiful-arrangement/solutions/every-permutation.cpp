#include <algorithm>
#include <numeric>
#include <vector>
using namespace std;

class Solution {
public:
    int countArrangement(int n) {
        vector<int> perm(n);
        iota(perm.begin(), perm.end(), 1);
        int count = 0;
        do {
            bool beautiful = true;
            for (int pos = 1; pos <= n; pos++) {
                int v = perm[pos - 1];
                if (v % pos != 0 && pos % v != 0) {  // one bad position is enough
                    beautiful = false;
                    break;
                }
            }
            if (beautiful) count++;
        } while (next_permutation(perm.begin(), perm.end()));
        return count;
    }
};
