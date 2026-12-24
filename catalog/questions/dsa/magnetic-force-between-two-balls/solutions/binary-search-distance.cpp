#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxDistance(vector<int>& position, int m) {
        vector<int> spots = position;
        sort(spots.begin(), spots.end());
        int low = 1, high = spots.back() - spots.front();
        while (low < high) {
            int mid = low + (high - low + 1) / 2;  // round up, so moving low onto mid always shrinks the range
            vector<int> balls = {spots.front()};
            for (size_t i = 1; i < spots.size() && (int)balls.size() < m; i++) {
                int apart = spots[i] - balls.back();
                if (apart >= mid) balls.push_back(spots[i]);
            }
            if ((int)balls.size() == m) low = mid;  // mid fits, so every narrower gap does too
            else high = mid - 1;                    // mid is too wide, so every wider gap is too
        }
        return low;
    }
};
