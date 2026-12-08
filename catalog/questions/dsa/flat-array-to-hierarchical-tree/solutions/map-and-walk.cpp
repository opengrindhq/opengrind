#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string nestFlat(vector<int>& ids, vector<int>& parentIds) {
        unordered_map<int, vector<int>> children;
        for (size_t i = 0; i < ids.size(); i++)
            children[parentIds[i]].push_back(ids[i]);
        const int COMMA = -1, CLOSE = -2;
        string out;
        vector<int> stack = {children[0][0]};
        while (!stack.empty()) {
            int item = stack.back();
            stack.pop_back();
            if (item == COMMA) { out += ','; continue; }
            if (item == CLOSE) { out += ']'; continue; }
            out += to_string(item);
            auto it = children.find(item);
            if (it == children.end()) continue;
            const vector<int>& kids = it->second;
            out += '[';
            stack.push_back(CLOSE);
            for (int j = (int)kids.size() - 1; j >= 0; j--) {
                if (j < (int)kids.size() - 1) stack.push_back(COMMA);
                stack.push_back(kids[j]);
            }
        }
        return out;
    }
};
