#include <vector>
using namespace std;

class Solution {
public:
    int countBeautifulPairs(vector<int>& nums) {
        vector<int> leadingCounts(10, 0);
        int total = 0;
        for (int x : nums) {
            int last = x % 10;
            int added = 0;
            for (int lead = 1; lead <= 9; lead++) {
                if (leadingCounts[lead] > 0 && gcdOf(lead, last) == 1) added += leadingCounts[lead];
            }
            total += added;
            int leading = x;
            while (leading >= 10) leading /= 10;
            leadingCounts[leading]++;
        }
        return total;
    }

    int gcdOf(int a, int b) {
        while (b != 0) {
            int t = a % b;
            a = b;
            b = t;
        }
        return a;
    }
};
