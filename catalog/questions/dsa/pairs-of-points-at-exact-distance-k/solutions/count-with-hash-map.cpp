#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int countPairs(vector<vector<int>>& coordinates, int k) {
        unordered_map<long long, int> counts;
        long long total = 0;
        for (const vector<int>& point : coordinates) {
            int x = point[0], y = point[1];
            for (int a = 0; a <= k; a++) {
                // The x part of the distance is a, so the y part is b. Only one spot is that far away.
                int b = k - a;
                int partnerX = x ^ a;
                int partnerY = y ^ b;
                auto found = counts.find(((long long)partnerX << 20) | partnerY);
                if (found != counts.end()) total += found->second;
            }
            // Every coordinate fits in 20 bits, so x and y pack into one key. Record the point after its lookups.
            counts[((long long)x << 20) | y]++;
        }
        return (int)total;
    }
};
