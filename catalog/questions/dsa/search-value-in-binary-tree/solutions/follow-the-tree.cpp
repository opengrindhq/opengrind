#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    bool containsValue(vector<int>& tree, int x) {
        std::queue<int> queue;
        queue.push(0);
        int nextEntry = 1;
        while (!queue.empty()) {
            int i = queue.front();
            queue.pop();
            int value = tree[i];
            if (value == x) return true;
            int left = nextEntry;
            int right = nextEntry + 1;
            nextEntry += 2;
            for (int child : {left, right}) {
                if (child < (int)tree.size() && tree[child] != -1) queue.push(child);
            }
        }
        return false;
    }
};
