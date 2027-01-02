#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int maxConsecutiveOnes(string s, int k) {
        int n = s.size();
        // Zero positions, with -1 and n standing in for the two edges of the string.
        vector<int> zeros{-1};
        for (int i = 0; i < n; i++) {
            if (s[i] == '0') zeros.push_back(i);
        }
        zeros.push_back(n);
        if (zeros.size() == 2) return n;
        int best = 0, left = 1;
        for (int right = 1; right + 1 < (int)zeros.size(); right++) {
            int first = zeros[left];
            int last = zeros[right];
            // One stretch must reach from the first zero of the group to the last.
            while (last - first + 1 > k) {
                left++;
                first = zeros[left];
            }
            int before = zeros[left - 1];
            int after = zeros[right + 1];
            int length = after - before - 1; // the boxes strictly between the two zeros left alone
            best = max(best, length);
        }
        return best;
    }
};
