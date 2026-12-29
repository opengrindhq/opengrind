#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minRadius(vector<int>& positions, int k) {
        vector<long long> pts(positions.begin(), positions.end());
        sort(pts.begin(), pts.end());
        int n = pts.size();
        long long r = 0;
        while (true) {
            int count = 0;
            int i = 0;
            while (i < n) {
                long long first = pts[i];    // the leftmost enemy still standing
                long long bomb = first + r;  // as far right as a bomb can go and still hit it
                count++;
                long long reach = bomb + r;
                while (i < n && pts[i] <= reach) i++;
            }
            if (count <= k) return (int)r;
            r++;
        }
    }
};
