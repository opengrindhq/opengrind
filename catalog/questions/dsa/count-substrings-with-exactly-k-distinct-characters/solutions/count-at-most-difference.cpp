#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long atMost(string s, int k) {
        if (k <= 0) return 0;
        vector<int> counts(26, 0);
        int distinct = 0, left = 0;
        long long total = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            if (counts[s[right] - 'a']++ == 0) distinct++;
            while (distinct > k) {
                if (--counts[s[left] - 'a'] == 0) distinct--;
                left++;
            }
            total += right - left + 1;
        }
        return total;
    }

    long long countKDistinct(string s, int k) {
        return atMost(s, k) - atMost(s, k - 1);
    }
};
