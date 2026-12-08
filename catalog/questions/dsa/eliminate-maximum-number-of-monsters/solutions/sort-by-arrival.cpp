#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int eliminateMaximum(vector<int>& dist, vector<int>& speed) {
        int n = dist.size();
        // The first whole minute at or after which each monster has reached the city.
        vector<int> arrivals(n);
        for (int i = 0; i < n; i++) {
            arrivals[i] = (dist[i] + speed[i] - 1) / speed[i];
        }
        sort(arrivals.begin(), arrivals.end());
        for (int shot = 0; shot < n; shot++) {
            // The shot number `shot` lands at minute `shot`, and it must land before this monster arrives.
            if (arrivals[shot] <= shot) {
                return shot;
            }
        }
        return n;
    }
};
