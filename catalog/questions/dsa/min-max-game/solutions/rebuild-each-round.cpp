#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minMaxGame(vector<int>& nums) {
        vector<int> current = nums;
        while (current.size() > 1) {
            vector<int> next(current.size() / 2);
            for (size_t i = 0; i < next.size(); i++) {
                int a = current[2 * i], b = current[2 * i + 1];
                next[i] = i % 2 == 0 ? min(a, b) : max(a, b);
            }
            current = next;
        }
        return current[0];
    }
};
