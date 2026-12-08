#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int sparseSearch(vector<string>& words, string target) {
        int lo = 0, hi = (int)words.size() - 1;
        while (lo <= hi) {
            int mid = lo + (hi - lo) / 2;
            int m = mid;
            while (m >= lo && words[m].empty()) m--;
            if (m < lo) {
                lo = mid + 1;
                continue;
            }
            if (words[m] == target) return m;
            if (words[m] < target) lo = mid + 1;
            else hi = m - 1;
        }
        return -1;
    }
};
