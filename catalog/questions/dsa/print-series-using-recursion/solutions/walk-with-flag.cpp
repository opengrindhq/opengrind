#include <vector>
using namespace std;

class Solution {
public:
    void walk(int x, bool falling, int n, int k, vector<int>& out) {
        if (falling) {
            out.push_back(x);
            if (x <= 0) {
                walk(x + k, false, n, k, out);
            } else {
                walk(x - k, true, n, k, out);
            }
        } else {
            if (x > n) {
                return;
            }
            out.push_back(x);
            walk(x + k, false, n, k, out);
        }
    }

    vector<int> printSeries(int n, int k) {
        vector<int> out;
        walk(n, true, n, k, out);
        return out;
    }
};
