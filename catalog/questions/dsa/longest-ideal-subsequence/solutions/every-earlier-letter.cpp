#include <algorithm>
#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int longestIdealString(string s, int k) {
        int n = s.size();
        // best[i] is the longest ideal string that ends at position i. Alone, a letter is a string of 1.
        vector<int> best(n, 1);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < i; j++) {
                if (abs(s[i] - s[j]) <= k) best[i] = max(best[i], best[j] + 1);
            }
        }
        return *max_element(best.begin(), best.end());
    }
};
