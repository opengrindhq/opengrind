#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findLonely(vector<int>& nums) {
        vector<int> lonely;
        for (int x : nums) {
            int below = x - 1;
            int above = x + 1;
            int copies = 0;
            int touching = 0;
            for (int other : nums) {
                if (other == x) {
                    copies++;
                } else if (other == below || other == above) {
                    touching++;
                }
            }
            if (copies == 1 && touching == 0) {
                lonely.push_back(x);
            }
        }
        return lonely;
    }
};
