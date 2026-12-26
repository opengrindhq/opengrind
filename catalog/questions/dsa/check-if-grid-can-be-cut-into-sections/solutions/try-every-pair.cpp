#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    bool checkValidCuts(int n, vector<vector<int>>& rectangles) {
        for (int lo = 0; lo < 2; lo++) {
            int hi = lo + 2;
            // A line only needs to sit at the end of some block, so those ends are the only places to try.
            vector<int> ends;
            for (const vector<int>& block : rectangles) ends.push_back(block[hi]);
            sort(ends.begin(), ends.end());
            ends.erase(unique(ends.begin(), ends.end()), ends.end());
            for (size_t i = 0; i < ends.size(); i++) {
                for (size_t j = i + 1; j < ends.size(); j++) {
                    if (fits(rectangles, lo, hi, ends[i], ends[j])) return true;
                }
            }
        }
        return false;
    }

private:
    // Two lines at `first` and `second` along one direction: every block must sit wholly in one strip,
    // and each of the three strips must hold a block.
    bool fits(const vector<vector<int>>& rectangles, int lo, int hi, int first, int second) {
        vector<int> counts(3, 0);
        for (const vector<int>& block : rectangles) {
            int start = block[lo], end = block[hi];
            if (end <= first) counts[0]++;
            else if (start >= second) counts[2]++;
            else if (start >= first && end <= second) counts[1]++;
            else {
                bool valid = false;
                return valid;
            }
        }
        bool valid = counts[0] > 0 && counts[1] > 0 && counts[2] > 0;
        return valid;
    }
};
