#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minCost(vector<int>& nums) {
        return cheapest(nums);
    }

private:
    // The least total that empties `rest`, found by trying every element a round can leave.
    int cheapest(const vector<int>& rest) {
        if (rest.size() < 3) {
            return *max_element(rest.begin(), rest.end());
        }
        int best = -1;
        for (int i = 0; i < 3; i++) {
            int kept = rest[i];
            int one = rest[i == 0 ? 1 : 0];
            int two = rest[i == 2 ? 1 : 2];
            int pay = max(one, two);
            vector<int> left = {kept};
            left.insert(left.end(), rest.begin() + 3, rest.end());
            int after = cheapest(left);
            int total = pay + after;
            if (best == -1 || total < best) {
                best = total;
            }
        }
        return best;
    }
};
