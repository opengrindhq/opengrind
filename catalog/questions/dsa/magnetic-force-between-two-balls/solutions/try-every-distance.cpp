#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& position, int m) {
        vector<int> spots = position;
        sort(spots.begin(), spots.end());
        int best = 1;
        for (int gap = 1; gap <= spots.back() - spots.front(); gap++) {
            vector<int> balls = {spots.front()};
            for (size_t i = 1; i < spots.size(); i++) {
                int apart = spots[i] - balls.back();
                if (apart >= gap) balls.push_back(spots[i]);
            }
            if ((int)balls.size() >= m) best = gap;  // wider than every gap that fit before it
        }
        return best;
    }
};
