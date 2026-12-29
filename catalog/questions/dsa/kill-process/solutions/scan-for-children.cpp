#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> killProcess(vector<int>& pid, vector<int>& ppid, int kill) {
        vector<int> killed;
        vector<int> pile = {kill};
        while (!pile.empty()) {
            int node = pile.back();
            pile.pop_back();
            killed.push_back(node);
            // Read the whole list again to find the processes this one started.
            vector<int> started;
            for (size_t i = 0; i < pid.size(); i++) {
                if (ppid[i] == node) started.push_back(pid[i]);
            }
            for (int child : started) pile.push_back(child);
        }
        sort(killed.begin(), killed.end());
        return killed;
    }
};
