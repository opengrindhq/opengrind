#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countBits(int n) {
        vector<int> ans;
        for (int i = 0; i <= n; i++) {
            int count = 0;
            int x = i;
            while (x) {
                count += x & 1;  // add the lowest bit
                x >>= 1;         // then drop it
            }
            ans.push_back(count);
        }
        return ans;
    }
};
