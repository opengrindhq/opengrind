#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int maxConsecutiveOnes(string s, int k) {
        int n = s.size();
        int best = 0;
        for (int start = 0; start + k <= n; start++) {
            string edited = s;
            for (int i = start; i < start + k; i++) edited[i] = '1';
            int longest = 0, ones = 0;
            for (char c : edited) {
                ones = c == '1' ? ones + 1 : 0;
                longest = max(longest, ones);
            }
            best = max(best, longest);
        }
        return best;
    }
};
