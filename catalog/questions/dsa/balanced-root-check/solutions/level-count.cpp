#include <vector>
using namespace std;

class Solution {
public:
    bool equalSideHeights(vector<int>& values) {
        if (values[0] == -1) return true;
        int n = values.size();
        vector<int> left(n, -1);
        vector<int> right(n, -1);
        vector<int> order = {0};
        size_t head = 0;
        int nxt = 1;
        while (head < order.size()) {
            int node = order[head++];
            if (values[nxt] != -1) { left[node] = nxt; order.push_back(nxt); }
            nxt++;
            if (values[nxt] != -1) { right[node] = nxt; order.push_back(nxt); }
            nxt++;
        }
        return levels(left, right, left[0]) == levels(left, right, right[0]);
    }

private:
    int levels(const vector<int>& left, const vector<int>& right, int start) {
        if (start == -1) return 0;
        int count = 0;
        vector<int> frontier = {start};
        while (!frontier.empty()) {
            count++;
            vector<int> next;
            for (int x : frontier) {
                if (left[x] != -1) next.push_back(left[x]);
                if (right[x] != -1) next.push_back(right[x]);
            }
            frontier = next;
        }
        return count;
    }
};
