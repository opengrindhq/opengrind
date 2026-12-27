#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string nestFlat(vector<int>& ids, vector<int>& parentIds) {
        unordered_map<int, vector<int>> children;
        for (size_t i = 0; i < ids.size(); i++) {
            int node = ids[i], parent = parentIds[i];
            vector<int>& siblings = children[parent];
            siblings.push_back(node);
        }
        int root = children[0][0];
        const int COMMA = -1, CLOSE = -2;  // ids are never negative
        string written;
        vector<int> stack = {root};  // what is still to write, next piece last
        while (!stack.empty()) {
            int item = stack.back();
            stack.pop_back();
            if (item == COMMA) { written += ','; continue; }
            if (item == CLOSE) { written += ']'; continue; }
            written += to_string(item);
            auto found = children.find(item);
            if (found == children.end()) continue;
            const vector<int>& kids = found->second;
            written += '[';
            stack.push_back(CLOSE);
            // Last child first, so the first child ends on top.
            for (int j = (int)kids.size() - 1; j >= 0; j--) {
                if (j < (int)kids.size() - 1) stack.push_back(COMMA);
                stack.push_back(kids[j]);
            }
        }
        return written;
    }
};
