#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGame(vector<int>& nums) {
        vector<int> kept = nums;
        while (kept.size() > 1) {
            vector<int> current = kept;
            kept.clear();
            int pairs = current.size() / 2;
            for (int i = 0; i < pairs; i++) {
                int left = current[2 * i], right = current[2 * i + 1];
                int parity = i % 2;
                kept.push_back(parity == 0 ? min(left, right) : max(left, right));
            }
        }
        return kept[0];
    }
};
