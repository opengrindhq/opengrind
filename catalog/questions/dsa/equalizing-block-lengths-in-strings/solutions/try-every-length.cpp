#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int minAdditions(string s) {
        vector<int> lengths;
        size_t i = 0;
        while (i < s.size()) {
            size_t j = i;
            while (j < s.size() && s[j] == s[i]) j++;
            lengths.push_back((int)(j - i));
            i = j;
        }
        long long best = -1;
        for (int target = 1; target <= (int)s.size(); target++) {
            long long total = 0;
            bool fits = true;
            for (int length : lengths) {
                if (length > target) {
                    // A block can't shrink, so this length is out of reach.
                    fits = false;
                    break;
                }
                total += target - length;
            }
            if (fits && (best == -1 || total < best)) best = total;
        }
        return (int)best;
    }
};
