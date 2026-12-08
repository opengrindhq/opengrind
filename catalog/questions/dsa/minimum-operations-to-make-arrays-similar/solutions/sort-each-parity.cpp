#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long makeSimilar(vector<int>& nums, vector<int>& target) {
        long long total = 0;
        for (int parity = 0; parity < 2; parity++) {
            vector<int> a, b;
            for (int x : nums) {
                if (x % 2 == parity) a.push_back(x);
            }
            for (int y : target) {
                if (y % 2 == parity) b.push_back(y);
            }
            sort(a.begin(), a.end());
            sort(b.begin(), b.end());
            for (size_t k = 0; k < a.size(); k++) {
                total += abs(a[k] - b[k]);
            }
        }
        return total / 4;
    }
};
