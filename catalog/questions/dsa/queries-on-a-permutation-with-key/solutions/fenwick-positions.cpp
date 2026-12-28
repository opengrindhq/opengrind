#include <vector>
using namespace std;

class Solution {
public:
    vector<int> processQueries(vector<int>& queries, int m) {
        int q = (int)queries.size();
        int size = m + q;
        vector<int> tree(size + 1, 0);
        auto add = [&](int index, int delta) {
            for (int i = index + 1; i <= size; i += i & -i) tree[i] += delta;
        };
        auto countBefore = [&](int index) {
            int total = 0;
            for (int i = index; i > 0; i -= i & -i) total += tree[i];
            return total;
        };
        vector<int> slot(m + 1, 0);
        for (int v = 1; v <= m; v++) {
            slot[v] = q + v - 1;
            add(slot[v], 1);
        }
        int front = q - 1;
        vector<int> answers;
        for (int v : queries) {
            int s = slot[v];
            int position = countBefore(s);
            answers.push_back(position);
            add(s, -1);
            add(front, 1);
            slot[v] = front;
            front--;
        }
        return answers;
    }
};
