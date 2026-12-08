#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConsecutiveOnes(string s, int k) {
        int n = s.size();
        vector<int> zeros{-1};
        for (int i = 0; i < n; i++) {
            if (s[i] == '0') zeros.push_back(i);
        }
        zeros.push_back(n);
        if (zeros.size() == 2) return n;
        int best = 0, left = 1;
        for (int right = 1; right + 1 < (int)zeros.size(); right++) {
            while (zeros[right] - zeros[left] + 1 > k) left++;
            best = max(best, zeros[right + 1] - zeros[left - 1] - 1);
        }
        return best;
    }
};
