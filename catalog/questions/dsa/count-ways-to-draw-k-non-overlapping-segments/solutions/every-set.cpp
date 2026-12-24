#include <vector>
#include <utility>
using namespace std;

class Solution {
    static const int MOD = 1000000007;
    int n, k;
    vector<pair<int, int>> segments;  // the segments drawn so far, left to right
    int count = 0;

    // free is the first point the next segment may start at.
    void draw(int free) {
        if ((int)segments.size() == k) {
            int number = count + 1;  // which set this is
            count = number % MOD;
            return;
        }
        for (int start = free; start < n - 1; start++) {
            for (int end = start + 1; end < n; end++) {
                segments.push_back({start, end});
                draw(end);  // the next one may touch this one at its end
                segments.pop_back();
            }
        }
    }

public:
    int countSegmentSets(int n, int k) {
        this->n = n;
        this->k = k;
        segments.clear();
        count = 0;
        draw(0);
        return count;
    }
};
