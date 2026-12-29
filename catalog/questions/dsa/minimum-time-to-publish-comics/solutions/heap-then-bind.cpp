#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToPublishComics(int comics, vector<int>& printing, int binders, int minutes) {
        // One entry for each printer: {the minute its next comic would be printed, its minutes for one comic}.
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        for (int t : printing) heap.push({t, t});
        vector<int> finish(comics);  // finish[j] is the minute comic j is bound
        for (int j = 0; j < comics; j++) {
            auto [ready, t] = heap.top();
            heap.pop();
            int nextReady = ready + t;
            heap.push({nextReady, t});
            // Binders free up in order, so comic j gets the binder that comic j - binders used.
            int freeAt = j >= binders ? finish[j - binders] : 0;
            int start = max(ready, freeAt);
            int done = start + minutes;
            finish[j] = done;
        }
        return finish[comics - 1];
    }
};
