#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestObstacleCourseAtEachPosition(vector<int>& obstacles) {
        int n = obstacles.size();
        // length[i]: the longest course that ends at position i.
        vector<int> length(n, 0);
        for (int i = 0; i < n; i++) {
            int best = 0;
            for (int j = 0; j < i; j++) {
                // Only an obstacle that is no taller can come just before this one.
                if (obstacles[j] <= obstacles[i]) {
                    best = max(best, length[j]);
                }
            }
            length[i] = best + 1;
        }
        return length;
    }
};
