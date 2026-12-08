#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> ternaryTree(string expression) {
        int n = expression.size();
        vector<char> value;
        vector<int> left, right;
        vector<int> pending;
        for (int i = n - 1; i >= 0; i--) {
            char c = expression[i];
            if (c == '?' || c == ':') continue;
            int id = value.size();
            value.push_back(c);
            left.push_back(-1);
            right.push_back(-1);
            if (i + 1 < n && expression[i + 1] == '?') {
                left[id] = pending.back();
                pending.pop_back();
                right[id] = pending.back();
                pending.pop_back();
            }
            pending.push_back(id);
        }
        vector<string> out;
        vector<int> order = {pending.back()};
        for (size_t head = 0; head < order.size(); head++) {
            int id = order[head];
            if (id < 0) {
                out.push_back("#");
                continue;
            }
            out.push_back(string(1, value[id]));
            order.push_back(left[id]);
            order.push_back(right[id]);
        }
        while (!out.empty() && out.back() == "#") out.pop_back();
        return out;
    }
};
