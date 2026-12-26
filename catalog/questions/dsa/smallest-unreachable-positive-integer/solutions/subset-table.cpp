#include <vector>
using namespace std;

class Solution {
public:
    int smallestUnreachable(vector<int>& arr) {
        int total = 0;
        for (int a : arr) total += a;
        vector<bool> can(total + 1, false);
        can[0] = true;
        for (int a : arr) {
            // Go down from the total so each element is used at most once.
            for (int s = total; s >= a; s--) {
                if (can[s - a]) can[s] = true;
            }
        }
        int s = 1;
        while (s <= total && can[s]) s++;
        return s;
    }
};
