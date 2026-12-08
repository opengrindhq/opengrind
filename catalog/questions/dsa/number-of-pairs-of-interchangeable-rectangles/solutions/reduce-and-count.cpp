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
            pair<int, int> key = {width / a, height / a};
            total += seen[key];
            seen[key]++;
        }
        return total;
    }
};
