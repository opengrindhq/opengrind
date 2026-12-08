#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recurrenceValuesBelowThreshold(vector<int>& a, int b, int k, int m) {
        vector<int> out;
        long long s = 0;
        for (int x : a) {
            s = (x * s + b) % m;
            if (s <= k) out.push_back((int)s);
        }
        return out;
    }
};
