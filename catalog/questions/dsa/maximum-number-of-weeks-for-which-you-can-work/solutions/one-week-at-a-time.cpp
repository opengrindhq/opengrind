#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfWeeks(vector<int>& milestones) {
        vector<int> left = milestones;
        int last = -1;
        long long weeks = 0;
        while (true) {
            // Among the projects not worked on last week, pick the one with the most milestones left.
            int pick = -1;
            for (int i = 0; i < (int)left.size(); i++) {
                if (i != last && left[i] > 0 && (pick < 0 || left[i] > left[pick])) pick = i;
            }
            if (pick < 0) break;
            left[pick]--;
            last = pick;
            weeks++;
        }
        return weeks;
    }
};
