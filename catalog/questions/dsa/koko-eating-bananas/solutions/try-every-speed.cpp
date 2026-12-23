#include <vector>
using namespace std;

class Solution {
public:
    int minEatingSpeed(vector<int>& piles, int h) {
        long long speed = 1;
        while (true) {
            // Each heap takes its bananas divided by the speed, rounded up: a short last hour is still an hour.
            long long hours = 0;
            for (int pile : piles) {
                hours += (pile + speed - 1) / speed;
            }
            if (hours <= h) {
                return (int)speed;
            }
            speed++;
        }
    }
};
