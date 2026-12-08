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
                long long key = ((long long)(x ^ a) << 20) | (y ^ (k - a));
                auto it = counts.find(key);
                if (it != counts.end()) total += it->second;
            }
            counts[((long long)x << 20) | y]++;
        }
        return (int)total;
    }
};
