#include <stdexcept>
#include <vector>
using namespace std;

class Solution {
public:
    bool at(const vector<int>& values, int i, int& out) {
        try {
            out = values.at(i);
            return true;
        } catch (const out_of_range&) {
            return false;
        }
    }

    int containsValue(vector<int>& values, int k) {
        int first = 0;
        at(values, 0, first);
        if (first == k) return 1;
        if (first > k) return 0;
        int lo = 0, hi = 1, value = 0;
        while (at(values, hi, value) && value < k) {
            lo = hi;
            hi *= 2;
        }
        while (hi - lo > 1) {
            int mid = (lo + hi) / 2;
            if (at(values, mid, value) && value < k) lo = mid;
            else hi = mid;
        }
        return (at(values, hi, value) && value == k) ? 1 : 0;
    }
};
