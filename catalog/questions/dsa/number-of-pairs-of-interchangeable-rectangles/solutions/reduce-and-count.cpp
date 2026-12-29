#include <map>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long interchangeableRectangles(vector<vector<int>>& rectangles) {
        map<pair<int, int>, long long> seen;
        long long total = 0;
        for (auto& r : rectangles) {
            int width = r[0], height = r[1];
            int a = width, b = height;
            while (b != 0) {
                int t = a % b;
                a = b;
                b = t;
            }
            int side = a;  // the largest whole number that divides both
            int across = width / side;
            int down = height / side;
            pair<int, int> key = {across, down};
            long long before = seen[key];
            total += before;
            seen[key] = before + 1;
        }
        return total;
    }
};
