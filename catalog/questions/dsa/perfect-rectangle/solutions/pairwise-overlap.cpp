#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    bool isRectangleCover(vector<vector<int>>& rectangles) {
        long long area = 0;
        int left = INT_MAX, bottom = INT_MAX, right = INT_MIN, top = INT_MIN;
        for (const vector<int>& r : rectangles) {
            area += (long long)(r[2] - r[0]) * (r[3] - r[1]);
            left = min(left, r[0]);
            bottom = min(bottom, r[1]);
            right = max(right, r[2]);
            top = max(top, r[3]);
        }
        long long boxArea = (long long)(right - left) * (top - bottom);
        if (area != boxArea) return false;
        int n = rectangles.size();
        for (int i = 0; i < n - 1; i++) {
            const vector<int>& a = rectangles[i];
            int ax1 = a[0], ay1 = a[1], ax2 = a[2], ay2 = a[3];
            for (int j = i + 1; j < n; j++) {
                const vector<int>& b = rectangles[j];
                int bx1 = b[0], by1 = b[1], bx2 = b[2], by2 = b[3];
                if (ax1 < bx2 && bx1 < ax2 && ay1 < by2 && by1 < ay2) return false;
            }
        }
        return true;
    }
};
