#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> distinctSums(int a, int b, int k) {
        vector<int> totals;
        pick(k, 0, a, b, totals);
        set<int> distinct(totals.begin(), totals.end());
        return vector<int>(distinct.begin(), distinct.end());
    }

private:
    void pick(int left, int soFar, int a, int b, vector<int>& totals) {
        if (left == 0) {
            int total = soFar;
            totals.push_back(total);
            return;
        }
        for (int worth : {a, b}) {
            pick(left - 1, soFar + worth, a, b, totals);
        }
    }
};
