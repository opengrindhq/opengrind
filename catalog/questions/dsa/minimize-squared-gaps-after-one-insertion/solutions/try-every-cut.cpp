#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimizeSquaredGapsAfterOneInsertion(vector<int>& nums) {
        long long total = 0, most = 0;
        for (size_t i = 1; i < nums.size(); i++) {
            long long left = nums[i - 1], right = nums[i];
            long long gap = llabs(right - left);
            long long square = gap * gap;
            total += square;
            // A number put inside this gap cuts it into two pieces: try every size of the first one.
            vector<long long> cuts;
            for (long long piece = 0; piece <= gap; piece++) {
                cuts.push_back(piece * piece + (gap - piece) * (gap - piece));
            }
            long long cheapest = *min_element(cuts.begin(), cuts.end());
            long long saved = square - cheapest;
            most = max(most, saved);
        }
        return total - most;
    }
};
