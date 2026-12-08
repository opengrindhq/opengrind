#include <algorithm>
#include <queue>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minTimeToPublishComics(int comics, vector<int>& printing, int binders, int minutes) {
        priority_queue<pair<int, int>, vector<pair<int, int>>, greater<pair<int, int>>> heap;
        for (int t : printing) heap.push({t, t});
        vector<int> finish(comics);
        for (int j = 0; j < comics; j++) {
            auto [ready, t] = heap.top();
            heap.pop();
            heap.push({ready + t, t});
            int freeAt = j >= binders ? finish[j - binders] : 0;
            finish[j] = max(ready, freeAt) + minutes;
        }
        return finish[comics - 1];
    }
};
