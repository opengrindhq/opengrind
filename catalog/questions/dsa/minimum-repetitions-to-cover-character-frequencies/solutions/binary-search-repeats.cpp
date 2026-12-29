#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minRepeats(string s, int n) {
        vector<int> freq(26, 0);
        for (char ch : s) freq[ch - 'a']++;
        vector<int> counts;
        int hi = 1;
        for (int c : freq) {
            if (c > 0) {
                counts.push_back(c);
                hi = max(hi, c);
            }
        }
        int lo = 1;
        while (lo < hi) {
            int mid = (lo + hi) / 2;
            // With mid equal copies, one copy needs each letter's count divided by mid, rounded up.
            long long length = 0;
            for (int c : counts) {
                int share = (c + mid - 1) / mid;
                length += share;
            }
            if (length <= n) hi = mid; else lo = mid + 1;
        }
        return lo;
    }
};
