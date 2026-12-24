#include <initializer_list>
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
            int right = i + arr[i];
            int left = i - arr[i];
            if (arr[i] == 0) return true;
            for (int j : {right, left}) {
                if (j >= 0 && j < n && !seen[j]) {
                    seen[j] = true;
                    frontier.push_back(j);
                }
            }
        }
        return false;
    }
};
