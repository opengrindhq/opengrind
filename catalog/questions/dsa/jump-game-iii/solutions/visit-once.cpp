#include <vector>
using namespace std;

class Solution {
public:
    bool canReach(vector<int>& arr, int start) {
        int n = (int)arr.size();
        vector<bool> seen(n, false);
        vector<int> frontier = {start};
        seen[start] = true;
        while (!frontier.empty()) {
            int i = frontier.back();
            frontier.pop_back();
            if (arr[i] == 0) return true;
            int jumps[2] = {i + arr[i], i - arr[i]};
            for (int j : jumps) {
                if (j >= 0 && j < n && !seen[j]) {
                    seen[j] = true;
                    frontier.push_back(j);
                }
            }
        }
        return false;
    }
};
