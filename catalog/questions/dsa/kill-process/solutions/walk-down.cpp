#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> killProcess(vector<int>& pid, vector<int>& ppid, int kill) {
        unordered_map<int, vector<int>> children;
        for (size_t i = 0; i < pid.size(); i++) {
            children[ppid[i]].push_back(pid[i]);
        }
        vector<int> killed;
        vector<int> pile = {kill};
        while (!pile.empty()) {
            int node = pile.back();
            pile.pop_back();
            killed.push_back(node);
            for (int c : children[node]) pile.push_back(c);
        }
        sort(killed.begin(), killed.end());
        return killed;
    }
};
