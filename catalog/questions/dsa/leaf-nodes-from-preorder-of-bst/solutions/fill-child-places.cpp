#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leafNodes(vector<int>& preorder) {
        vector<int> leaves;
        vector<int> waiting;  // nodes with a free child place, newest last
        vector<int> lefts;    // the left entry of each waiting node, once it is read
        for (int entry : preorder) {
            if (!waiting.empty()) {
                int parent = waiting.back();
                if (lefts.size() < waiting.size()) {
                    lefts.push_back(entry);  // the newest node's left place was free
                } else {
                    int left = lefts.back();  // entry fills the right place, so parent is done
                    lefts.pop_back();
                    waiting.pop_back();
                    if (left == -1 && entry == -1) {
                        leaves.push_back(parent);
                    }
                }
            }
            if (entry != -1) {
                waiting.push_back(entry);  // a node waits for its own two children
            }
        }
        return leaves;
    }
};
