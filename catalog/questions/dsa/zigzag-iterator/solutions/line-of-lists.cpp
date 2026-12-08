#include <queue>
#include <utility>
#include <vector>
using namespace std;

class ZigzagIterator {
public:
    ZigzagIterator(vector<int>& v1, vector<int>& v2) {
        src = {v1, v2};
        for (size_t w = 0; w < 2; w++) {
            if (!src[w].empty()) line.push({w, 0});
        }
    }

    bool hasNext() {
        return !line.empty();
    }

    int next() {
        pair<size_t, size_t> cur = line.front();
        line.pop();
        if (cur.second + 1 < src[cur.first].size()) {
            line.push({cur.first, cur.second + 1});
        }
        return src[cur.first][cur.second];
    }

private:
    vector<vector<int>> src;
    queue<pair<size_t, size_t>> line;
};
