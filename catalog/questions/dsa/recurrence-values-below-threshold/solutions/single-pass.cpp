#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recurrenceValuesBelowThreshold(vector<int>& a, int b, int k, int m) {
        vector<int> out;
        long long running = 0;
        for (int x : a) {
            long long total = x * running + b;  // can pass 10 billion, so 64 bits
            running = total % m;
            if (running <= k) out.push_back((int)running);
        }
        return out;
    }
};
