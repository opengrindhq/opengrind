#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int minJumps(vector<int>& arr) {
        int last = (int)arr.size() - 1;
        unordered_map<int, vector<int>> byValue;
        for (int at = 0; at < (int)arr.size(); at++) byValue[arr[at]].push_back(at);
        vector<bool> seen(arr.size(), false);
        seen[0] = true;
        vector<int> level = {0};
        int steps = 0;
        while (!level.empty()) {
            vector<int> following;
            for (int i : level) {
                if (i == last) return steps;
                for (int j : {i - 1, i + 1}) {
                    if (j >= 0 && j <= last && !seen[j]) {
                        seen[j] = true;
                        following.push_back(j);
                    }
                }
                // Taking the group out means each value is expanded once, by the first index that reaches it.
                auto it = byValue.find(arr[i]);
                if (it != byValue.end()) {
                    for (int j : it->second) {
                        if (!seen[j]) {
                            seen[j] = true;
                            following.push_back(j);
                        }
                    }
                    byValue.erase(it);
                }
            }
            level = following;
            steps++;
        }
        return -1;
    }
};
