#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long atMost(string s, int limit) {
        if (limit <= 0) return 0;
        vector<int> counts(26, 0);
        int distinct = 0, left = 0;
        long long total = 0;
        for (int right = 0; right < (int)s.size(); right++) {
            if (counts[s[right] - 'a']++ == 0) distinct++;
            while (distinct > limit) {
                if (--counts[s[left] - 'a'] == 0) distinct--;
                left++;
            }
            int width = right - left + 1;  // every start from left to right fits
            total += width;
        }
        return total;
    }

    long long countKDistinct(string s, int k) {
        long long atMostK = atMost(s, k);
        long long fewer = atMost(s, k - 1);
        return atMostK - fewer;
    }
};
