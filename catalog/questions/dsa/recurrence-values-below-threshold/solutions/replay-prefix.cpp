#include <vector>
using namespace std;

class Solution {
public:
    vector<int> recurrenceValuesBelowThreshold(vector<int>& a, int b, int k, int m) {
        vector<int> out;
        for (int i = 0; i < (int)a.size(); i++) {
            long long running = 0;  // start over for every position
            for (int j = 0; j <= i; j++) {
                long long total = a[j] * running + b;
                running = total % m;
            }
            if (running <= k) out.push_back((int)running);
        }
        return out;
    }
};
