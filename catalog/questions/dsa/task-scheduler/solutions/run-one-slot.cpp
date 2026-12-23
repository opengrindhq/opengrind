#include <vector>
using namespace std;

class Solution {
public:
    int leastInterval(vector<char>& tasks, int n) {
        vector<int> jobsLeft(26, 0);
        for (char t : tasks) {
            jobsLeft[t - 'A']++;
        }
        // The first interval at which each letter may run again.
        vector<int> freeAt(26, 1);
        int remaining = tasks.size();
        int slot = 0;
        while (remaining > 0) {
            slot++;
            int pick = -1;
            for (int i = 0; i < 26; i++) {
                if (jobsLeft[i] > 0 && freeAt[i] <= slot && (pick < 0 || jobsLeft[i] > jobsLeft[pick])) {
                    pick = i;
                }
            }
            if (pick >= 0) {
                jobsLeft[pick]--;
                freeAt[pick] = slot + n + 1;
                remaining--;
            }
        }
        return slot;
    }
};
