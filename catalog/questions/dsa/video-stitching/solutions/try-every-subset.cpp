#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int videoStitching(vector<vector<int>>& clips, int time) {
        // Try every set of clips, smallest sets first, and return the first size that covers the event.
        for (int size = 1; size <= (int)clips.size(); size++) {
            vector<vector<int>> chosen;
            if (anySetCovers(clips, time, size, 0, chosen)) {
                return size;
            }
        }
        return -1;
    }

private:
    bool anySetCovers(vector<vector<int>>& clips, int time, int size, int next, vector<vector<int>>& chosen) {
        if ((int)chosen.size() == size) {
            int reach = coveredTo(chosen);
            return reach >= time;
        }
        // Stop early enough to leave as many clips as the set still needs.
        int needed = size - (int)chosen.size();
        for (int i = next; i + needed <= (int)clips.size(); i++) {
            chosen.push_back(clips[i]);
            if (anySetCovers(clips, time, size, i + 1, chosen)) {
                return true;
            }
            chosen.pop_back();
        }
        return false;
    }

    // How far these clips cover from 0 without a gap. Takes a copy, so sorting leaves the set as it was.
    int coveredTo(vector<vector<int>> chosen) {
        sort(chosen.begin(), chosen.end());
        int reach = 0;
        for (auto& clip : chosen) {
            if (clip[0] > reach) {
                break;
            }
            reach = max(reach, clip[1]);
        }
        return reach;
    }
};
