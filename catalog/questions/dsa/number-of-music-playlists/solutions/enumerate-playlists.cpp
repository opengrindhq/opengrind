#include <set>
#include <vector>
using namespace std;

class Solution {
    int n, goal, k;
    long long count = 0;

    void extend(const vector<int>& history) {
        if ((int)history.size() == goal) {
            int used = set<int>(history.begin(), history.end()).size();
            if (used == n) count++;
            return;
        }
        for (int song = 1; song <= n; song++) {
            int last = (int)history.size() - 1;
            while (last >= 0 && history[last] != song) last--;
            if (last >= 0) {
                int others = set<int>(history.begin() + last + 1, history.end()).size();
                if (others < k) continue;
            }
            vector<int> longer = history;
            longer.push_back(song);
            extend(longer);
        }
    }

public:
    int numMusicPlaylists(int n, int goal, int k) {
        this->n = n;
        this->goal = goal;
        this->k = k;
        extend({});
        return (int)(count % 1000000007LL);
    }
};
