#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    long long minimumCost(string s) {
        int n = s.size();
        long long total = 0;
        for (int i = 0; i + 1 < n; i++) {
            int leftCost = i + 1;       // flip 0..i
            int rightFrom = i + 1;
            int rightCost = n - rightFrom;  // flip rightFrom..n-1
            int paid = s[i] != s[rightFrom] ? min(leftCost, rightCost) : 0;
            total += paid;
        }
        return total;
    }
};
