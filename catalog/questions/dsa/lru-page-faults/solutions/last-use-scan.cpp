#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int lruPageFaults(vector<int>& pages, int capacity) {
        unordered_map<int, int> lastUsed;  // page in memory -> position of its last request
        int faults = 0;
        for (int i = 0; i < (int)pages.size(); i++) {
            int page = pages[i];
            if (!lastUsed.count(page)) {
                faults++;
                if ((int)lastUsed.size() == capacity) {
                    int oldest = -1;
                    int oldestUse = i;
                    for (auto& [held, use] : lastUsed) {
                        if (use < oldestUse) {
                            oldest = held;
                            oldestUse = use;
                        }
                    }
                    lastUsed.erase(oldest);
                }
            }
            lastUsed[page] = i;
        }
        return faults;
    }
};
