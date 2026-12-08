#include <vector>
using namespace std;

class Solution {
public:
    int minIncrements(int modulus, vector<int>& values) {
        auto feasible = [&](int k) {
            int prev = 0;
            for (int a : values) {
                if (((prev - a) % modulus + modulus) % modulus <= k) continue;
                if (a > prev) prev = a;
                else return false;
            }
            return true;
        };
        int lo = 0, hi = modulus - 1;
        while (lo < hi) {
            int mid = lo + (hi - lo) / 2;
            if (feasible(mid)) hi = mid;
            else lo = mid + 1;
        }
        return lo;
    }
};
