#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctSums(int a, int b, int k) {
        set<int> sums;
        pick(k, 0, a, b, sums);
        return vector<int>(sums.begin(), sums.end());
    }

private:
    void pick(int left, int soFar, int a, int b, set<int>& sums) {
        if (left == 0) {
            int total = soFar;
            sums.insert(total);
            return;
        }
        for (int worth : {a, b}) {
            pick(left - 1, soFar + worth, a, b, sums);
        }
    }
};
