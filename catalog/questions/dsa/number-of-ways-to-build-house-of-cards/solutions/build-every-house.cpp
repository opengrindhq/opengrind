#include <algorithm>
using namespace std;

class Solution {
public:
    long long countHouses(int n) {
        long long total = build(n, n + 1);  // nothing is under the bottom row, so its width is limited only by n
        return total;
    }

private:
    long long build(int left, int below) {
        // The next row must be narrower than the one below, and must not cost more than the cards left.
        int widest = min(below - 1, (left + 1) / 3);
        if (left == 0) return 1;
        long long houses = 0;
        for (int t = widest; t >= 1; t--) {
            int cost = 3 * t - 1;
            houses += build(left - cost, t);
        }
        return houses;
    }
};
