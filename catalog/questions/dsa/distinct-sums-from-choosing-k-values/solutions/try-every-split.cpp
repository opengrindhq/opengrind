#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctSums(int a, int b, int k) {
        set<int> sums;
        for (int i = 0; i <= k; i++) {
            sums.insert(i * a + (k - i) * b);
        }
        return vector<int>(sums.begin(), sums.end());
    }
};
