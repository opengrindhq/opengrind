#include <algorithm>
#include <functional>
#include <vector>
using namespace std;

class Solution {
public:
    int numRescueBoats(vector<int>& people, int limit) {
        vector<int> left = people;
        sort(left.begin(), left.end(), greater<int>());
        int boats = 0;
        while (!left.empty()) {
            int heaviest = left[0];
            left.erase(left.begin());
            int partner = -1;
            for (int k = 0; k < (int)left.size(); k++) {
                int together = heaviest + left[k];
                if (together <= limit) {
                    partner = k;
                    break;
                }
            }
            if (partner >= 0) left.erase(left.begin() + partner);
            boats++;
        }
        return boats;
    }
};
