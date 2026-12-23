#include <queue>
#include <utility>
#include <vector>
using namespace std;

class ZigzagIterator {
    vector<vector<int>> lists;
    queue<pair<int, int>> line;  // (which list, position of its next value)

public:
    ZigzagIterator(vector<int>& v1, vector<int>& v2) {
        lists = {v1, v2};
        for (int which = 0; which < 2; which++) {
            if (!lists[which].empty()) line.push({which, 0});
        }
    }

    bool hasNext() {
        return !line.empty();
    }

    int next() {
        auto [which, pos] = line.front();
        line.pop();
        int value = lists[which][pos];
        // Back in line only if the list still has a value to give.
        if (pos + 1 < (int)lists[which].size()) line.push({which, pos + 1});
        return value;
    }
};
