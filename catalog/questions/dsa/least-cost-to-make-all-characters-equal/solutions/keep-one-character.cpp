#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimumCost(string s) {
        int n = s.size();
        long long least = (long long)n * n;  // more than any choice can cost
        for (int keep = 0; keep < n; keep++) {
            vector<int> paid;
            for (int i = 0; i + 1 < n; i++) {
                if (s[i] == s[i + 1]) paid.push_back(0);
                else if (i < keep) paid.push_back(i + 1);  // flip 0..i
                else paid.push_back(n - i - 1);            // flip i+1..n-1
            }
            long long cost = 0;
            for (int price : paid) cost += price;
            least = min(least, cost);
        }
        return least;
    }
};
