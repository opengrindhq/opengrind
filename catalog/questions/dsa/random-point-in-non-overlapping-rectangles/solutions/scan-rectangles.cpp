#include <random>
#include <vector>
using namespace std;

class Solution {
public:
    Solution(vector<vector<int>>& rects) : rects(rects), rng(random_device{}()) {
        for (auto& rect : rects) {
            total += (long long)(rect[2] - rect[0] + 1) * (rect[3] - rect[1] + 1);
        }
    }

    vector<int> pick() {
        uniform_int_distribution<long long> draw(0, total - 1);
        long long r = draw(rng);
        long long offset = r;  // how far past the start of this rectangle's numbers r is
        for (auto& rect : rects) {
            long long width = rect[2] - rect[0] + 1, height = rect[3] - rect[1] + 1;
            long long size = width * height;
            if (offset < size) {
                int across = offset % width;
                int up = offset / width;
                return {rect[0] + across, rect[1] + up};
            }
            offset -= size;
        }
        return {};  // never reached: r is below the total
    }

private:
    vector<vector<int>> rects;
    long long total = 0;
    mt19937 rng;
};
