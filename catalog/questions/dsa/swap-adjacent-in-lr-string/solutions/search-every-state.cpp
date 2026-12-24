#include <queue>
#include <string>
#include <unordered_set>
#include <utility>
using namespace std;

class Solution {
public:
    bool canTransform(string start, string result) {
        unordered_set<string> seen{start};
        std::queue<string> queue;
        queue.push(start);
        while (!queue.empty()) {
            string current = queue.front();
            queue.pop();
            if (current == result) return true;
            for (size_t i = 0; i + 1 < current.size(); i++) {
                bool leftMove = current[i] == 'X' && current[i + 1] == 'L';
                bool rightMove = current[i] == 'R' && current[i + 1] == 'X';
                if (leftMove || rightMove) {
                    // Swap the two neighbours and remember the new string.
                    string nxt = current;
                    swap(nxt[i], nxt[i + 1]);
                    if (seen.insert(nxt).second) queue.push(nxt);
                }
            }
        }
        return false;
    }
};
