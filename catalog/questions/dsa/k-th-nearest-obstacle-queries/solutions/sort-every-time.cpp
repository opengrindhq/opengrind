#include <algorithm>
#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<vector<int>>& queries, int k) {
        vector<int> seen;
        vector<int> out;
        for (auto& q : queries) {
            int distance = abs(q[0]) + abs(q[1]);
            seen.push_back(distance);
            vector<int> ordered = seen;
            sort(ordered.begin(), ordered.end());
            int answer = (int)ordered.size() >= k ? ordered[k - 1] : -1;
            out.push_back(answer);
        }
        return out;
    }
};
