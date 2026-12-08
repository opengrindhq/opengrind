#include <vector>
using namespace std;

class Solution {
public:
    int minDeletion(vector<int>& nums) {
        int kept = 0;
        int deleted = 0;
        int opener = 0;
        for (int x : nums) {
            if (kept % 2 == 0) {
                opener = x;
                kept++;
            } else if (x != opener) {
                kept++;
            } else {
                deleted++;
            }
        }
        if (kept % 2 == 1) deleted++;
        return deleted;
    }
};
