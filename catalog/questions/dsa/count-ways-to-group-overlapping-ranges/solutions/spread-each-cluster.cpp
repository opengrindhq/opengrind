#include <vector>
using namespace std;

class Solution {
public:
    int countWays(vector<vector<int>>& ranges) {
        const long long MOD = 1000000007LL;
        int n = ranges.size();
        vector<int> clusterOf(n, 0);  // 0 means no cluster yet
        int clusters = 0;
        long long ways = 1;
        for (int first = 0; first < n; first++) {
            if (clusterOf[first] != 0) continue;
            clusters++;
            ways = ways * 2 % MOD;
            clusterOf[first] = clusters;
            vector<int> members = {first};
            for (size_t k = 0; k < members.size(); k++) {  // members grows while we walk it
                int i = members[k];
                int start = ranges[i][0], end = ranges[i][1];
                vector<int> found;
                for (int j = 0; j < n; j++) {
                    if (clusterOf[j] == 0 && ranges[j][0] <= end && start <= ranges[j][1]) {
                        clusterOf[j] = clusters;
                        found.push_back(j);
                    }
                }
                members.insert(members.end(), found.begin(), found.end());
            }
        }
        return (int)ways;
    }
};
