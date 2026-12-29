#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> killProcess(vector<int>& pid, vector<int>& ppid, int kill) {
        unordered_map<int, vector<int>> children;
        for (size_t i = 0; i < pid.size(); i++) {
            int child = pid[i];
            int parent = ppid[i];
            vector<int>& siblings = children[parent];
            siblings.push_back(child);
        }
        vector<int> killed;
        vector<int> pile = {kill};
        while (!pile.empty()) {
            int node = pile.back();
            pile.pop_back();
            killed.push_back(node);
            const vector<int>& started = children[node];
            for (int child : started) pile.push_back(child);
        }
        sort(killed.begin(), killed.end());
        return killed;
    }
};
